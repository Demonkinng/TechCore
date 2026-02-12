using hardwareStore.Datos;
using hardwareStore.Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace hardwareStore.Presentacion
{
    public partial class frmAlmacenes : Form
    {
        string strComm = null;
        OracleConnection conn = null;
        OracleCommand comm = null;
        private int idAlmacenSeleccionado = -1; //almacena el id del almacen seleccionado

        public frmAlmacenes()
        {
            InitializeComponent();
        }

        private void frmAlmacenes_Load(object sender, EventArgs e)
        {
            // Establecer cabecera del DataGridView
            grdAlmacenes.ColumnCount = 4;
            grdAlmacenes.Columns[0].HeaderText = "ID";
            grdAlmacenes.Columns[1].HeaderText = "Nombre";
            grdAlmacenes.Columns[2].HeaderText = "Dirección";
            grdAlmacenes.Columns[3].HeaderText = "País";

            using (conn = Conexion.Conectar())
            {
                // Consulta para obtener los datos de los fragmentos de almacenes
                strComm = @"
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_usa
                    UNION ALL
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_uk
                    UNION ALL
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_jp";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdAlmacenes.Rows.Clear();
                        while (reader.Read())
                        {
                            // Llenar el DataGridView con los datos de todos los fragmentos de almacenes
                            mostrarAlmacenes(reader);
                        }
                    }
                }
            }

            // Desactivar la selección por defecto de la primera celda
            grdAlmacenes.CurrentCell = null;
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (camposEstanLlenos())
            {
                E_Almacenes nuevoAlmacen = new E_Almacenes
                {
                    nombre_almacen = txtNombre.Text,
                    direccion = txtDireccion.Text,
                    pais = txtPais.Text
                };

                // Determinar el fragmento basado en algún criterio, por ejemplo, el país
                string fragmento;
                try
                {
                    fragmento = determinarFragmento(nuevoAlmacen.pais);
                } catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Crear la conexión a la base de datos
                using (conn = Conexion.Conectar())
                {
                    // Consulta para insertar datos en el fragmento correcto
                    string strComm = $"INSERT INTO {fragmento} (nombre_almacen, direccion, pais) ";
                    strComm += $"VALUES (:nombre_almacen, :direccion, :pais)";

                    using (comm = new OracleCommand(strComm, conn))
                    {
                        // Agregar los parámetros
                        comm.Parameters.Add(new OracleParameter("nombre_almacen", nuevoAlmacen.nombre_almacen));
                        comm.Parameters.Add(new OracleParameter("direccion", nuevoAlmacen.direccion));
                        comm.Parameters.Add(new OracleParameter("pais", nuevoAlmacen.pais));

                        int rowsAffected = comm.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Mostrar mensaje de inserción exitosa
                            MessageBox.Show("Almacén registrado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Actualizar el DataGridView
                            btnRefresh.PerformClick();
                            //Limpiar TextBoxes
                            btnLimpiar.PerformClick();
                        }
                        else
                        {
                            // Mostrar mensaje si no se insertaron filas
                            MessageBox.Show("No se pudo registrar el almacén.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, llena todos los campos antes de insertar datos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            // Verificar si se ha seleccionado un almacén y si los campos están llenos
            if (idAlmacenSeleccionado != -1 && camposEstanLlenos())
            {
                string nombreAlmacen = txtNombre.Text;
                string direccion = txtDireccion.Text;
                string pais = txtPais.Text;

                // Determinar el fragmento basado en algún criterio, por ejemplo, el país
                string fragmento;
                try
                {
                    fragmento = determinarFragmento(pais);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    // Crear la conexión a la base de datos
                    using (OracleConnection conn = Conexion.Conectar())
                    {

                        // Consulta para actualizar los datos del almacén en el fragmento adecuado
                        string strComm = $@"
                            UPDATE {fragmento} 
                            SET nombre_almacen = '{nombreAlmacen}', direccion = '{direccion}', pais = '{pais}'
                            WHERE id_almacen = {idAlmacenSeleccionado}";

                        using (OracleCommand comm = new OracleCommand(strComm, conn))
                        {
                            int rowsAffected = comm.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                // Mostrar mensaje de actualización exitosa
                                MessageBox.Show("Almacén actualizado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                // Actualizar el DataGridView
                                btnRefresh.PerformClick();
                                // Limpiar TextBoxes
                                btnLimpiar.PerformClick();
                            }
                            else
                            {
                                // Mostrar mensaje si no se actualizaron filas
                                MessageBox.Show("No se pudo actualizar el almacén.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Mostrar un mensaje indicando que se debe seleccionar un almacén
                MessageBox.Show("Por favor, asegúrate de seleccionar un almacén antes de actualizarlo y de llenar todos los campos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verificar si se ha seleccionado un almacén y si los campos están llenos
            if (idAlmacenSeleccionado != -1 && camposEstanLlenos())
            {
                E_Almacenes almacen_eliminar = new E_Almacenes
                {
                    id_almacen = idAlmacenSeleccionado,
                    nombre_almacen = txtNombre.Text,
                    direccion = txtDireccion.Text,
                    pais = txtPais.Text
                };

                // Determinar el fragmento basado en algún criterio, por ejemplo, el país
                string fragmento;
                try
                {
                    fragmento = determinarFragmento(almacen_eliminar.pais);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Crear la conexión a la base de datos
                using (conn = Conexion.Conectar())
                {
                    // Consulta para eliminar datos en el fragmento correcto
                    string strComm = $"DELETE FROM {fragmento} WHERE id_almacen = :id_almacen";
                    using (comm = new OracleCommand(strComm, conn))
                    {
                        // Agregar los parámetros
                        comm.Parameters.Add(new OracleParameter("id_almacen", almacen_eliminar.id_almacen));

                        int rowsAffected = comm.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Mostrar mensaje de inserción exitosa
                            MessageBox.Show("Almacén eliminado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Actualizar el DataGridView
                            btnRefresh.PerformClick();
                            //Limpiar TextBoxes
                            btnLimpiar.PerformClick();
                        }
                        else
                        {
                            // Mostrar mensaje si no se insertaron filas
                            MessageBox.Show("No se pudo eliminar el almacén.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                // Mostrar un mensaje indicando que se debe seleccionar un almacén
                MessageBox.Show("Por favor, asegúrate de seleccionar un almacén antes de eliminarlo.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        string nombre_almacen = "";
        // Metodo para buscar almacenes por nombre
        private void btnBuscarAlmacen_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdAlmacenes.CurrentCell = null;

            using (conn = Conexion.Conectar())
            {
                nombre_almacen = txtNombre.Text;

                // Consulta para obtener los datos de la tabla film segun el titulo ingresado
                strComm = $@"
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_usa
                    WHERE nombre_almacen LIKE '{nombre_almacen}%'
                    UNION ALL
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_uk
                    WHERE nombre_almacen LIKE '{nombre_almacen}%'
                    UNION ALL
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_jp
                    WHERE nombre_almacen LIKE '{nombre_almacen}%'";

                using (comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdAlmacenes.Rows.Clear();
                        if (!reader.HasRows)
                        {
                            MessageBox.Show("Almacen no encontrado.");
                            btnRefresh.PerformClick();
                        }
                        else
                        {
                            while (reader.Read())
                            {
                                // Llenar el DataGridView con los datos de la busqueda
                                mostrarAlmacenes(reader);
                            }
                            // Desactivar la selección por defecto de la primera celda
                            grdAlmacenes.CurrentCell = null;
                        }
                    }
                }
            }
        }

        string pais_almacen = "";
        private void btnFiltrarPais_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdAlmacenes.CurrentCell = null;

            using (conn = Conexion.Conectar())
            {
                pais_almacen = txtPais.Text;

                // Consulta para obtener los datos de la tabla film segun el titulo ingresado
                strComm = $@"
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_usa
                    WHERE pais LIKE '{pais_almacen}%'
                    UNION ALL
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_uk
                    WHERE pais LIKE '{pais_almacen}%'
                    UNION ALL
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_jp
                    WHERE pais LIKE '{pais_almacen}%'";

                using (comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdAlmacenes.Rows.Clear();
                        if (!reader.HasRows)
                        {
                            MessageBox.Show("Filtro Invalido.");
                        }
                        else
                        {
                            while (reader.Read())
                            {
                                // Llenar el DataGridView con los datos de la busqueda
                                mostrarAlmacenes(reader);
                            }
                        }
                    }
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdAlmacenes.CurrentCell = null;
            idAlmacenSeleccionado = -1;

            // Limpiar TextBoxes
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    TextBox textBox = (TextBox)control;
                    textBox.Text = string.Empty;
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            using (conn = Conexion.Conectar())
            {
                // Consulta para obtener los datos de los fragmentos de almacenes
                strComm = @"
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_usa
                    UNION ALL
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_uk
                    UNION ALL
                    SELECT id_almacen, nombre_almacen, direccion, pais FROM almacenes_jp";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdAlmacenes.Rows.Clear();

                        while (reader.Read())
                        {
                            // Llenar el DataGridView con los datos de todos los fragmentos de almacenes
                            mostrarAlmacenes(reader);
                        }

                        // Desactivar la selección por defecto de la primera celda
                        grdAlmacenes.CurrentCell = null;
                        idAlmacenSeleccionado = -1;
                    }
                }
            }
        }

        private void grdAlmacenes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar si se ha seleccionado una fila
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Obtener el ID del almacen seleccionado y pasar dichos valores a los txt
                DataGridViewRow row = grdAlmacenes.Rows[e.RowIndex];

                idAlmacenSeleccionado = Convert.ToInt32(row.Cells[0].Value);
                txtNombre.Text = row.Cells[1].Value.ToString();
                txtDireccion.Text = row.Cells[2].Value.ToString();
                txtPais.Text = row.Cells[3].Value.ToString();
            }
        }

        // Método para determinar el fragmento basado en el criterio del país
        private string determinarFragmento(string pais)
        {
            // Lógica para determinar el fragmento
            // Si el pais es Estados Unidos, se inserta en 'almacenes_usa'
            // Si el pais es Reino Unido, se inserta en 'almacenes_uk'
            // y si el pais es Japon, se inserta en 'almacenes_jp'
            if (pais.Equals("Estados Unidos"))
            {
                return "almacenes_usa";
            }
            else if (pais.Equals("Reino Unido"))
            {
                return "almacenes_uk";
            }
            else if (pais.Equals("Japon"))
            {
                return "almacenes_jp";
            }
            else
            {
                throw new ArgumentException("País no reconocido, " + pais);
            }
        }

        // Método para verificar si los campos están llenos
        private bool camposEstanLlenos()
        {
            // Verificar TextBoxes
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    TextBox textBox = (TextBox)control;
                    if (string.IsNullOrEmpty(textBox.Text))
                    {
                        return false;
                    }
                }
            }

            // Si todos los campos están llenos, retorna true
            return true;
        }

        private void mostrarAlmacenes(OracleDataReader reader)
        {
            grdAlmacenes.Rows.Add(reader.GetInt32(0), reader.GetString(1),
                                  reader.GetString(2), reader.GetString(3));
        }
    }
}
