using hardwareStore.Datos;
using hardwareStore.Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace hardwareStore.Presentacion
{
    public partial class frmEmpleados : Form
    {
        string strComm = null;
        OracleConnection conn = null;
        OracleCommand comm = null;
        private int idEmpleadoSeleccionado = -1; //almacena el id del empleado seleccionado

        public frmEmpleados()
        {
            InitializeComponent();
        }

        private void frmEmpleados_Load(object sender, EventArgs e)
        {
            // Establecer cabecera del DataGridView
            grdEmpleados.ColumnCount = 6;
            grdEmpleados.Columns[0].HeaderText = "ID";
            grdEmpleados.Columns[1].HeaderText = "Nombre";
            grdEmpleados.Columns[2].HeaderText = "Email";
            grdEmpleados.Columns[3].HeaderText = "Telefono";
            grdEmpleados.Columns[4].HeaderText = "Fecha Contratación";
            grdEmpleados.Columns[5].HeaderText = "Almacen";

            using (conn = Conexion.Conectar())
            {
                strComm = @"
                    SELECT 
                        e.id_empleado,
                        e.nombre,
                        e.email,
                        e.telefono,
                        e.fecha_contratacion,
                        a.nombre_almacen
                    FROM 
                        empleados_usa e
                    JOIN 
                        almacenes_usa a
                    ON 
                        e.almacen = a.id_almacen

                    UNION ALL

                    SELECT 
                        e.id_empleado,
                        e.nombre,
                        e.email,
                        e.telefono,
                        e.fecha_contratacion,
                        a.nombre_almacen
                    FROM 
                        empleados_uk e
                    JOIN 
                        almacenes_uk a
                    ON 
                        e.almacen = a.id_almacen

                    UNION ALL

                    SELECT 
                        e.id_empleado,
                        e.nombre,
                        e.email,
                        e.telefono,
                        e.fecha_contratacion,
                        a.nombre_almacen
                    FROM
                        empleados_jp e
                    JOIN
                        almacenes_jp a
                    ON
                        e.almacen = a.id_almacen";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdEmpleados.Rows.Clear();
                    while (reader.Read())
                    {
                        mostrarEmpleados(reader);
                    }
                }

                // Desactivar la selección por defecto de la primera celda
                grdEmpleados.CurrentCell = null;
            }
        }

        private (string fragmento, int idAlmacen) determinarFragmento(string almacen)
        {
            using (OracleConnection conn = Conexion.Conectar())
            {
                // Consulta para obtener el fragmento y el id_almacen según el nombre del almacén
                string strComm = $@"
                    SELECT 'empleados_usa' AS fragmento, id_almacen FROM almacenes_usa WHERE nombre_almacen = '{almacen}'
                    UNION ALL
                    SELECT 'empleados_uk' AS fragmento, id_almacen FROM almacenes_uk WHERE nombre_almacen = '{almacen}'
                    UNION ALL
                    SELECT 'empleados_jp' AS fragmento, id_almacen FROM almacenes_jp WHERE nombre_almacen = '{almacen}'";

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

                E_Empleados nuevoEmpleado = new E_Empleados
                {
                    nombre = txtNombre.Text,
                    email = txtEmail.Text,
                    telefono = txtTelefono.Text,
                    fecha_contratacion = Convert.ToDateTime(dtpFechaContratacion.Value),
                    almacen = idAlmacen
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        string strComm = $"INSERT INTO {fragmento} (nombre, email, telefono, fecha_contratacion, almacen) ";
                        strComm += $"VALUES (:nombre, :email, :telefono, :fecha_contratacion, :almacen)";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            // Agregar los parámetros
                            comm.Parameters.Add(new OracleParameter("nombre", nuevoEmpleado.nombre));
                            comm.Parameters.Add(new OracleParameter("email", nuevoEmpleado.email));
                            comm.Parameters.Add(new OracleParameter("telefono", nuevoEmpleado.telefono));
                            comm.Parameters.Add(new OracleParameter("fecha_contratacion", nuevoEmpleado.fecha_contratacion));
                            comm.Parameters.Add(new OracleParameter("almacen", nuevoEmpleado.almacen));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Empleado registrado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                MessageBox.Show("No se pudo registrar el empleado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Por favor, llena todos los campos antes de insertar datos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idEmpleadoSeleccionado != -1 && camposEstanLlenos())
            {
                // Determinar el fragmento basado en el almacen 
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

                E_Empleados actualizarEmpleado = new E_Empleados
                {
                    nombre = txtNombre.Text,
                    email = txtEmail.Text,
                    telefono = txtTelefono.Text,
                    fecha_contratacion = Convert.ToDateTime(dtpFechaContratacion.Value),
                    almacen = idAlmacen
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        string strComm = $@"UPDATE {fragmento}
                                            SET nombre = :nombre, 
                                                email = :email, 
                                                telefono = :telefono, 
                                                fecha_contratacion = :fecha_contratacion, 
                                                almacen = :almacen 
                                            WHERE id_empleado = {idEmpleadoSeleccionado}";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            // Agregar los parámetros
                            comm.Parameters.Add(new OracleParameter("nombre", actualizarEmpleado.nombre));
                            comm.Parameters.Add(new OracleParameter("email", actualizarEmpleado.email));
                            comm.Parameters.Add(new OracleParameter("telefono", actualizarEmpleado.telefono));
                            comm.Parameters.Add(new OracleParameter("fecha_contratacion", actualizarEmpleado.fecha_contratacion));
                            comm.Parameters.Add(new OracleParameter("almacen", actualizarEmpleado.almacen));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Empleado actualizado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                MessageBox.Show("No se pudo actualizar el empleado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Por favor, asegúrate de seleccionar un empleado antes de actualizarlo y de llenar todos los campos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idEmpleadoSeleccionado != -1)
            {
                // Determinar el fragmento basado en el almacen 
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

                E_Empleados eliminarEmpleado = new E_Empleados
                {
                    nombre = txtNombre.Text,
                    email = txtEmail.Text,
                    telefono = txtTelefono.Text,
                    fecha_contratacion = Convert.ToDateTime(dtpFechaContratacion.Value),
                    almacen = idAlmacen
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        string strComm = $"DELETE FROM {fragmento} WHERE id_empleado = :id_empleado";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            comm.Parameters.Add(new OracleParameter("id_empleado", idEmpleadoSeleccionado));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Empleado eliminado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                MessageBox.Show("No se pudo eliminar el empleado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Por favor, asegúrate de seleccionar un empleado antes de eliminarlo.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        string nombre_cliente = "";
        // Metodo para buscar clientes por nombre
        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            string nombreEmpleado = txtNombre.Text;

            using (conn = Conexion.Conectar())
            {
                strComm = $@"
                    SELECT id_empleado, nombre, email, telefono, fecha_contratacion, almacen 
                    FROM empleados_usa WHERE nombre LIKE '{nombreEmpleado}%' 
                    UNION ALL 
                    SELECT id_empleado, nombre, email, telefono, fecha_contratacion, almacen 
                    FROM empleados_uk WHERE nombre LIKE '{nombreEmpleado}%' 
                    UNION ALL 
                    SELECT id_empleado, nombre, email, telefono, fecha_contratacion, almacen 
                    FROM empleados_jp WHERE nombre LIKE '{nombreEmpleado}%'";

                strComm = $@"
                    SELECT 
                        e.id_empleado,
                        e.nombre,
                        e.email,
                        e.telefono,
                        e.fecha_contratacion,
                        a.nombre_almacen
                    FROM 
                        empleados_usa e
                    JOIN 
                        almacenes_usa a
                    ON 
                        e.almacen = a.id_almacen
                    WHERE 
                        e.nombre LIKE '{nombreEmpleado}%'

                    UNION ALL

                    SELECT 
                        e.id_empleado,
                        e.nombre,
                        e.email,
                        e.telefono,
                        e.fecha_contratacion,
                        a.nombre_almacen
                    FROM 
                        empleados_uk e
                    JOIN 
                        almacenes_uk a
                    ON 
                        e.almacen = a.id_almacen
                    WHERE
                        e.nombre LIKE '{nombreEmpleado}%'

                    UNION ALL

                    SELECT 
                        e.id_empleado,
                        e.nombre,
                        e.email,
                        e.telefono,
                        e.fecha_contratacion,
                        a.nombre_almacen
                    FROM
                        empleados_jp e
                    JOIN
                        almacenes_jp a
                    ON
                        e.almacen = a.id_almacen
                    WHERE 
                        e.nombre LIKE '{nombreEmpleado}'";

                using (comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdEmpleados.Rows.Clear();
                    if (!reader.HasRows)
                    {
                        MessageBox.Show("Empleado no encontrado.");
                    }
                    else
                    {
                        while (reader.Read())
                        {
                            mostrarEmpleados(reader);
                        }
                        btnLimpiar.PerformClick();
                    }
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdEmpleados.CurrentCell = null;
            idEmpleadoSeleccionado = -1;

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
                strComm = @"
                    SELECT 
                        e.id_empleado,
                        e.nombre,
                        e.email,
                        e.telefono,
                        e.fecha_contratacion,
                        a.nombre_almacen
                    FROM 
                        empleados_usa e
                    JOIN 
                        almacenes_usa a
                    ON 
                        e.almacen = a.id_almacen

                    UNION ALL

                    SELECT 
                        e.id_empleado,
                        e.nombre,
                        e.email,
                        e.telefono,
                        e.fecha_contratacion,
                        a.nombre_almacen
                    FROM 
                        empleados_uk e
                    JOIN 
                        almacenes_uk a
                    ON 
                        e.almacen = a.id_almacen

                    UNION ALL

                    SELECT 
                        e.id_empleado,
                        e.nombre,
                        e.email,
                        e.telefono,
                        e.fecha_contratacion,
                        a.nombre_almacen
                    FROM
                        empleados_jp e
                    JOIN
                        almacenes_jp a
                    ON
                        e.almacen = a.id_almacen";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdEmpleados.Rows.Clear();
                    while (reader.Read())
                    {
                        mostrarEmpleados(reader);
                    }
                }

                // Desactivar la selección por defecto de la primera celda
                grdEmpleados.CurrentCell = null;
                idEmpleadoSeleccionado = -1;
            }
        }

        private void grdAlmacenes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar si se ha seleccionado una fila
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                DataGridViewRow row = grdEmpleados.Rows[e.RowIndex];
                idEmpleadoSeleccionado = Convert.ToInt32(row.Cells[0].Value);
                txtNombre.Text = row.Cells[1].Value.ToString();
                txtEmail.Text = row.Cells[2].Value.ToString();
                txtTelefono.Text = row.Cells[3].Value.ToString();
                dtpFechaContratacion.Value = Convert.ToDateTime(row.Cells[4].Value);
                txtAlmacen.Text = row.Cells[5].Value.ToString();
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

        private void mostrarEmpleados(OracleDataReader reader)
        {
            grdEmpleados.Rows.Add(reader.GetInt32(0), reader.GetString(1), 
                                  reader.GetString(2), reader.GetString(3), 
                                  reader.GetDateTime(4), reader.GetString(5));
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
