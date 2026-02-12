using hardwareStore.Datos;
using hardwareStore.Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace hardwareStore.Presentacion
{
    public partial class frmInventarios : Form
    {
        string strComm = null;
        OracleConnection conn = null;
        OracleCommand comm = null;

        public frmInventarios()
        {
            InitializeComponent();
        }

        private void frmAlmacenes_Load(object sender, EventArgs e)
        {
            // Establecer cabecera del DataGridView
            grdInventarios.ColumnCount = 3;
            grdInventarios.Columns[0].HeaderText = "Producto";
            grdInventarios.Columns[1].HeaderText = "Almacen";
            grdInventarios.Columns[2].HeaderText = "Cantidad";

            using (conn = Conexion.Conectar())
            {
                // Consulta para obtener los datos de los fragmentos de inventarios
                strComm = @"
                    SELECT p.nombre_producto, a.nombre_almacen, i.cantidad
                    FROM inventarios_usa_store i
                    JOIN productos p ON i.id_producto = p.id_producto
                    JOIN almacenes_usa a ON i.id_almacen = a.id_almacen

                    UNION ALL

                    SELECT p.nombre_producto, a.nombre_almacen, i.cantidad
                    FROM inventarios_uk_store i
                    JOIN productos p ON i.id_producto = p.id_producto
                    JOIN almacenes_uk a ON i.id_almacen = a.id_almacen

                    UNION ALL

                    SELECT p.nombre_producto, a.nombre_almacen, i.cantidad
                    FROM inventarios_jp_store i
                    JOIN productos p ON i.id_producto = p.id_producto
                    JOIN almacenes_jp a ON i.id_almacen = a.id_almacen";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdInventarios.Rows.Clear();
                        while (reader.Read())
                        {
                            // Llenar el DataGridView con los datos de todos los fragmentos de almacenes
                            mostrarInventario(reader);
                        }
                    }
                }
            }

            // Desactivar la selección por defecto de la primera celda
            grdInventarios.CurrentCell = null;
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (camposEstanLlenos())
            {
                // Determinar el fragmento basado en el almacen ingresado
                string fragmento;
                int idAlmacen;
                try
                {
                    (fragmento, idAlmacen) = determinarFragmento(txtAlmacen.Text);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idProducto;
                try
                {
                    idProducto = determinarProducto(txtProducto.Text);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                E_Inventarios nuevoInventario = new E_Inventarios
                {
                    id_producto = idProducto,
                    id_almacen = idAlmacen,
                    cantidad = Convert.ToInt32(txtCantidad.Text)
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        // Consulta para insertar datos en el fragmento correcto
                        string strComm = $"INSERT INTO {fragmento} (id_producto, id_almacen, cantidad) ";
                        strComm += $"VALUES (:id_producto, :id_almacen, :cantidad)";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            // Agregar los parámetros
                            comm.Parameters.Add(new OracleParameter("id_producto", nuevoInventario.id_producto));
                            comm.Parameters.Add(new OracleParameter("id_almacen", nuevoInventario.id_almacen));
                            comm.Parameters.Add(new OracleParameter("cantidad", nuevoInventario.cantidad));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                // Mostrar mensaje de inserción exitosa
                                MessageBox.Show("Registro de inventario insertado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Actualizar el DataGridView
                                btnRefresh.PerformClick();

                                // Limpiar TextBoxes
                                btnLimpiar.PerformClick();
                            }
                            else
                            {
                                // Mostrar mensaje si no se insertaron filas
                                MessageBox.Show("No se pudo insertar el registro de inventario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, llena todos los campos antes de insertar datos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            // Verificar si los campos están llenos
            if (camposEstanLlenos())
            {
                // Determinar el fragmento basado en el almacen ingresado
                string fragmento;
                int idAlmacen;
                try
                {
                    (fragmento, idAlmacen) = determinarFragmento(txtAlmacen.Text);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idProducto;
                try
                {
                    idProducto = determinarProducto(txtProducto.Text);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int id_producto = idProducto;
                int id_almacen = idAlmacen;
                int cantidad = Convert.ToInt32(txtCantidad.Text);

                try
                {
                    using (OracleConnection conn = Conexion.Conectar())
                    {
                        // Consulta para actualizar los datos del inventario en el fragmento adecuado
                        string strComm = $@"
                            UPDATE {fragmento} 
                            SET cantidad = {cantidad}
                            WHERE id_producto = {id_producto} AND id_almacen = {id_almacen}";

                        using (OracleCommand comm = new OracleCommand(strComm, conn))
                        {
                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                // Mostrar mensaje de actualización exitosa
                                MessageBox.Show("Registro de inventario actualizado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                // Mostrar mensaje si no se actualizaron filas
                                MessageBox.Show("No se pudo actualizar el registro de inventario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                // Mostrar un mensaje indicando que se debe seleccionar un registro y llenar todos los campos
                MessageBox.Show("Por favor, asegúrate de seleccionar un registro y llenar todos los campos antes de actualizar.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verificar si los campos están llenos
            if (camposEstanLlenos())
            {
                // Determinar el fragmento basado en el almacen ingresado
                string fragmento;
                int idAlmacen;
                try
                {
                    (fragmento, idAlmacen) = determinarFragmento(txtAlmacen.Text);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idProducto;
                try
                {
                    idProducto = determinarProducto(txtProducto.Text);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                E_Inventarios inventario_eliminar = new E_Inventarios
                {
                    id_producto = idProducto,
                    id_almacen = idAlmacen,
                    cantidad = Convert.ToInt32(txtCantidad.Text)
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        // Consulta para eliminar datos en el fragmento correcto
                        string strComm = $"DELETE FROM {fragmento} WHERE id_producto = :id_producto AND id_almacen = :id_almacen";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            // Agregar los parámetros
                            comm.Parameters.Add(new OracleParameter("id_producto", inventario_eliminar.id_producto));
                            comm.Parameters.Add(new OracleParameter("id_almacen", inventario_eliminar.id_almacen));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                // Mostrar mensaje de eliminación exitosa
                                MessageBox.Show("Registro de inventario eliminado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                // Mostrar mensaje si no se eliminaron filas
                                MessageBox.Show("No se pudo eliminar el registro de inventario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Mostrar un mensaje indicando que se debe seleccionar un registro
                MessageBox.Show("Por favor, asegúrate de seleccionar un registro antes de eliminarlo.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Metodo para buscar inventarios por nombre de productos
        private void btnBuscarInventario_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdInventarios.CurrentCell = null;

            int idProducto;
            try
            {
                idProducto = determinarProducto(txtProducto.Text);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (conn = Conexion.Conectar())
            {
                // Consulta para obtener los datos de los fragmentos de inventario según el id_producto
                strComm = $@"
                    SELECT p.nombre_producto, a.nombre_almacen, i.cantidad
                    FROM inventarios_usa_store i
                    JOIN productos p ON i.id_producto = p.id_producto
                    JOIN almacenes_usa a ON i.id_almacen = a.id_almacen
                    WHERE i.id_producto = {idProducto}

                    UNION ALL

                    SELECT p.nombre_producto, a.nombre_almacen, i.cantidad
                    FROM inventarios_uk_store i
                    JOIN productos p ON i.id_producto = p.id_producto
                    JOIN almacenes_uk a ON i.id_almacen = a.id_almacen
                    WHERE i.id_producto = {idProducto}

                    UNION ALL

                    SELECT p.nombre_producto, a.nombre_almacen, i.cantidad
                    FROM inventarios_jp_store i
                    JOIN productos p ON i.id_producto = p.id_producto
                    JOIN almacenes_jp a ON i.id_almacen = a.id_almacen
                    WHERE i.id_producto = {idProducto}";

                using (comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdInventarios.Rows.Clear();
                    if (!reader.HasRows)
                    {
                        MessageBox.Show("Producto no encontrado.");
                    }
                    else
                    {
                        while (reader.Read())
                        {
                            // Llenar el DataGridView con los datos de la búsqueda
                            mostrarInventario(reader);
                        }
                    }
                }
            }

            // Desactivar la selección por defecto de la primera celda
            grdInventarios.CurrentCell = null;
        }

        private void btnFiltrarAlmacen_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdInventarios.CurrentCell = null;

            // Determinar el idAlmacen basado en el almacen ingresado
            string fragmento;
            int idAlmacen;
            try
            {
                (fragmento, idAlmacen) = determinarFragmento(txtAlmacen.Text);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string fragmentoAlmacenes = "";
            if (fragmento == "inventarios_usa_store")
            {
                fragmentoAlmacenes = "almacenes_usa";
            }
            else if(fragmento == "inventarios_uk_store")
            {
                fragmentoAlmacenes = "almacenes_uk";
            }
            else if(fragmento == "inventarios_jp_store")
            {
                fragmentoAlmacenes = "almacenes_jp";
            }
            else
            {
                MessageBox.Show("Fragmento de almacenes no encontrado.");
            }

            using (conn = Conexion.Conectar())
            {
                // Consulta para obtener los datos de los fragmentos de inventario según el id_almacen
                strComm = $@"
                    SELECT p.nombre_producto, a.nombre_almacen, i.cantidad
                    FROM {fragmento} i
                    JOIN productos p ON i.id_producto = p.id_producto
                    JOIN {fragmentoAlmacenes} a ON i.id_almacen = a.id_almacen
                    WHERE i.id_almacen = {idAlmacen}";

                using (comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdInventarios.Rows.Clear();
                    if (!reader.HasRows)
                    {
                        MessageBox.Show("Filtro inválido.");
                    }
                    else
                    {
                        while (reader.Read())
                        {
                            // Llenar el DataGridView con los datos del filtrado
                            mostrarInventario(reader);
                        }
                    }
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdInventarios.CurrentCell = null;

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
                // Consulta para obtener los datos de los fragmentos de inventario
                strComm = @"
                    SELECT p.nombre_producto, a.nombre_almacen, i.cantidad
                    FROM inventarios_usa_store i
                    JOIN productos p ON i.id_producto = p.id_producto
                    JOIN almacenes_usa a ON i.id_almacen = a.id_almacen

                    UNION ALL

                    SELECT p.nombre_producto, a.nombre_almacen, i.cantidad
                    FROM inventarios_uk_store i
                    JOIN productos p ON i.id_producto = p.id_producto
                    JOIN almacenes_uk a ON i.id_almacen = a.id_almacen

                    UNION ALL

                    SELECT p.nombre_producto, a.nombre_almacen, i.cantidad
                    FROM inventarios_jp_store i
                    JOIN productos p ON i.id_producto = p.id_producto
                    JOIN almacenes_jp a ON i.id_almacen = a.id_almacen";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdInventarios.Rows.Clear();
                    while (reader.Read())
                    {
                        // Llenar el DataGridView con los datos de todos los fragmentos de inventario
                        mostrarInventario(reader);
                    }
                }
            }

            // Desactivar la selección por defecto de la primera celda
            grdInventarios.CurrentCell = null;
        }

        private void grdAlmacenes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar si se ha seleccionado una fila
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Obtener el ID del producto y almacén seleccionados y pasar dichos valores a los txt
                DataGridViewRow row = grdInventarios.Rows[e.RowIndex];
                txtProducto.Text = row.Cells[0].Value.ToString();
                txtAlmacen.Text = row.Cells[1].Value.ToString();
                txtCantidad.Text = row.Cells[2].Value.ToString();
            }
        }

        // Método para determinar el id de un producto basado en su id
        private int determinarProducto(string nombreProducto)
        {
            using (OracleConnection conn = Conexion.Conectar())
            {
                // Consulta para obtener el id de producto según el nombre del mismo
                string strComm = $@"SELECT id_producto AS producto FROM productos WHERE nombre_producto = '{nombreProducto}'";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Retornar el id del producto encontrado
                            int idProducto = Convert.ToInt32(reader["producto"]);
                            return idProducto;
                        }
                        else
                        {
                            // En caso de que no se encuentre el producto, retornar un valor por defecto o lanzar una excepción
                            throw new ArgumentException("Producto no encontrado.");
                        }
                    }
                }
            }
        }

        private (string fragmento, int idAlmacen) determinarFragmento(string almacen)
        {
            using (OracleConnection conn = Conexion.Conectar())
            {
                // Consulta para obtener el fragmento y según el nombre del almacén
                string strComm = $@"
                    SELECT 'inventarios_usa_store' AS fragmento, id_almacen FROM almacenes_usa WHERE nombre_almacen = '{almacen}'
                    UNION ALL
                    SELECT 'inventarios_uk_store' AS fragmento, id_almacen FROM almacenes_uk WHERE nombre_almacen = '{almacen}'
                    UNION ALL
                    SELECT 'inventarios_jp_store' AS fragmento, id_almacen FROM almacenes_jp WHERE nombre_almacen = '{almacen}'";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Retornar el fragmento y el id_almacen encontrado
                            string fragmento = reader["fragmento"].ToString();
                            int idAlmacen = Convert.ToInt32(reader["id_almacen"]);
                            return (fragmento, idAlmacen);
                        }
                        else
                        {
                            // En caso de que no se encuentre un fragmento, retornar un valor por defecto o lanzar una excepción
                            throw new ArgumentException("Almacén no encontrado.");
                        }
                    }
                }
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

        private void mostrarInventario(OracleDataReader reader)
        {
            grdInventarios.Rows.Add(reader.GetString(0), reader.GetString(1),
                                    reader.GetInt32(2));
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
