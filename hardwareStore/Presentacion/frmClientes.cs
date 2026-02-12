using hardwareStore.Datos;
using hardwareStore.Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace hardwareStore.Presentacion
{
    public partial class frmClientes : Form
    {
        string strComm = null;
        OracleConnection conn = null;
        OracleCommand comm = null;
        private int idClienteSeleccionado = -1; //almacena el id del cliente seleccionado

        public frmClientes()
        {
            InitializeComponent();
        }

        private void frmClientes_Load(object sender, EventArgs e)
        {
            // Establecer cabecera del DataGridView
            grdClientes.ColumnCount = 5;
            grdClientes.Columns[0].HeaderText = "ID";
            grdClientes.Columns[1].HeaderText = "Nombre";
            grdClientes.Columns[2].HeaderText = "Dirección";
            grdClientes.Columns[3].HeaderText = "Email";
            grdClientes.Columns[4].HeaderText = "Telefono";

            using (conn = Conexion.Conectar())
            {
                // Consulta para obtener los datos de los clientes
                strComm = @"
                    SELECT id_cliente, nombre, direccion, email, telefono FROM clientes";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdClientes.Rows.Clear();
                        while (reader.Read())
                        {
                            // Llenar el DataGridView
                            mostrarClientes(reader);
                        }
                    }
                }
            }

            // Desactivar la selección por defecto de la primera celda
            grdClientes.CurrentCell = null;
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (camposEstanLlenos())
            {
                E_Clientes nuevoCliente = new E_Clientes
                {
                    nombre = txtNombre.Text,
                    direccion = txtDireccion.Text,
                    email = txtEmail.Text,
                    telefono = txtTelefono.Text
                };

                // Crear la conexión a la base de datos
                using (conn = Conexion.Conectar())
                {
                    // Consulta para insertar datos en la tabla clientes
                    string strComm = $"INSERT INTO clientes (nombre, direccion, email, telefono) ";
                    strComm += $"VALUES (:nombre, :direccion, :email, :telefono)";

                    using (comm = new OracleCommand(strComm, conn))
                    {
                        // Agregar los parámetros
                        comm.Parameters.Add(new OracleParameter("nombre", nuevoCliente.nombre));
                        comm.Parameters.Add(new OracleParameter("direccion", nuevoCliente.direccion));
                        comm.Parameters.Add(new OracleParameter("email", nuevoCliente.email));
                        comm.Parameters.Add(new OracleParameter("telefono", nuevoCliente.telefono));

                        int rowsAffected = comm.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Mostrar mensaje de inserción exitosa
                            MessageBox.Show("Cliente registrado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            btnRefresh.PerformClick(); // Actualizar el DataGridView
                            btnLimpiar.PerformClick(); //Limpiar TextBoxes
                        }
                        else
                        {
                            // Mostrar mensaje si no se insertaron filas
                            MessageBox.Show("No se pudo registrar al cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            // Verificar si se ha seleccionado un cliente y si los campos están llenos
            if (idClienteSeleccionado != -1 && camposEstanLlenos())
            {
                string nombreCliente = txtNombre.Text;
                string direccion = txtDireccion.Text;
                string email = txtEmail.Text;
                string telefono = txtTelefono.Text;

                try
                {
                    // Crear la conexión a la base de datos
                    using (OracleConnection conn = Conexion.Conectar())
                    {
                        // Consulta para actualizar los datos del cliente
                        string strComm = $@"
                            UPDATE clientes 
                            SET nombre = '{nombreCliente}', direccion = '{direccion}', email = '{email}', telefono = {telefono} 
                            WHERE id_cliente = {idClienteSeleccionado}";

                        using (OracleCommand comm = new OracleCommand(strComm, conn))
                        {
                            int rowsAffected = comm.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                // Mostrar mensaje de actualización exitosa
                                MessageBox.Show("Cliente actualizado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                // Mostrar mensaje si no se actualizaron filas
                                MessageBox.Show("No se pudo actualizar el cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                // Mostrar un mensaje indicando que se debe seleccionar un cliente
                MessageBox.Show("Por favor, asegúrate de seleccionar un cliente antes de actualizarlo y de llenar todos los campos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verificar si se ha seleccionado un cliente y si los campos estan llenos
            if (idClienteSeleccionado != -1 && camposEstanLlenos())
            {
                E_Clientes cliente_eliminar = new E_Clientes
                {
                    id_cliente = idClienteSeleccionado,
                };

                // Crear la conexión a la base de datos
                using (conn = Conexion.Conectar())
                {
                    // Consulta para eliminar un cliente
                    string strComm = $"DELETE FROM clientes WHERE id_cliente = :id_cliente";
                    using (comm = new OracleCommand(strComm, conn))
                    {
                        // Agregar los parámetros
                        comm.Parameters.Add(new OracleParameter("id_cliente", cliente_eliminar.id_cliente));

                        int rowsAffected = comm.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Mostrar mensaje de inserción exitosa
                            MessageBox.Show("Cliente eliminado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            btnRefresh.PerformClick(); // Actualizar el DataGridView
                            btnLimpiar.PerformClick(); //Limpiar TextBoxes
                        }
                        else
                        {
                            // Mostrar mensaje si no se insertaron filas
                            MessageBox.Show("No se pudo eliminar el cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                // Mostrar un mensaje indicando que se debe seleccionar un cliente
                MessageBox.Show("Por favor, asegúrate de seleccionar un cliente antes de eliminarlo.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        string nombre_cliente = "";
        // Metodo para buscar almacenes por nombre
        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdClientes.CurrentCell = null;

            using (conn = Conexion.Conectar())
            {
                nombre_cliente = txtNombre.Text;

                // Consulta para obtener los datos de la tabla clientes segun el nombre ingresado
                strComm = $@"
                    SELECT id_cliente, nombre, direccion, email, telefono FROM clientes
                    WHERE nombre LIKE '{nombre_cliente}%'";

                using (comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdClientes.Rows.Clear();
                        if (!reader.HasRows)
                        {
                            MessageBox.Show("Cliente no encontrado.");
                            btnRefresh.PerformClick();
                        }
                        else
                        {
                            while (reader.Read())
                            {
                                // Llenar el DataGridView con los datos de la busqueda
                                mostrarClientes(reader);
                            }
                            // Desactivar la selección por defecto de la primera celda
                            grdClientes.CurrentCell = null;
                        }
                    }
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdClientes.CurrentCell = null;
            idClienteSeleccionado = -1;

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
                // Consulta para obtener los datos de los clientes
                strComm = @"
                    SELECT id_cliente, nombre, direccion, email, telefono FROM clientes";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdClientes.Rows.Clear();

                        while (reader.Read())
                        {
                            // Llenar el DataGridView
                            mostrarClientes(reader);
                        }

                        // Desactivar la selección por defecto de la primera celda
                        grdClientes.CurrentCell = null;
                        idClienteSeleccionado = -1;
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
                DataGridViewRow row = grdClientes.Rows[e.RowIndex];

                idClienteSeleccionado = Convert.ToInt32(row.Cells[0].Value);
                txtNombre.Text = row.Cells[1].Value.ToString();
                txtDireccion.Text = row.Cells[2].Value.ToString();
                txtEmail.Text = row.Cells[3].Value.ToString();
                txtTelefono.Text = row.Cells[4].Value.ToString();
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

        private void mostrarClientes(OracleDataReader reader)
        {
            grdClientes.Rows.Add(reader.GetInt32(0), reader.GetString(1),
                                  reader.GetString(2), reader.GetString(3),
                                  reader.GetString(4));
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
