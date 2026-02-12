using hardwareStore.Datos;
using hardwareStore.Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace hardwareStore.Presentacion
{
    public partial class frmPedidos : Form
    {
        string strComm = null;
        OracleConnection conn = null;
        OracleCommand comm = null;
        private int idPedidoSeleccionado = -1; //almacena el id del pedido seleccionado

        public frmPedidos()
        {
            InitializeComponent();
        }

        private void frmPedidos_Load(object sender, EventArgs e)
        {
            // Establecer cabecera del DataGridView
            grdPedidos.ColumnCount = 5;
            grdPedidos.Columns[0].HeaderText = "ID";
            grdPedidos.Columns[1].HeaderText = "Cliente";
            grdPedidos.Columns[2].HeaderText = "Estado";
            grdPedidos.Columns[3].HeaderText = "Vendedor";
            grdPedidos.Columns[4].HeaderText = "Fecha del Pedido";

            using (conn = Conexion.Conectar())
            {
                strComm = @"
                    SELECT 
                        p.id_pedido, c.nombre, p.estado, e_usa.nombre, p.fecha_pedido
                    FROM 
                        pedidos_usa p
                    JOIN 
                        clientes c ON p.id_cliente = c.id_cliente
                    LEFT JOIN 
                        empleados_usa e_usa ON p.id_vendedor = e_usa.id_empleado

                    UNION ALL

                    SELECT 
                        p.id_pedido, c.nombre, p.estado, e_uk.nombre, p.fecha_pedido
                    FROM 
                        pedidos_uk p
                    JOIN 
                        clientes c ON p.id_cliente = c.id_cliente
                    LEFT JOIN 
                        empleados_uk e_uk ON p.id_vendedor = e_uk.id_empleado

                    UNION ALL

                    SELECT 
                        p.id_pedido, c.nombre, p.estado, e_jp.nombre, p.fecha_pedido
                    FROM 
                        pedidos_jp p
                    JOIN 
                        clientes c ON p.id_cliente = c.id_cliente
                    LEFT JOIN 
                        empleados_jp e_jp ON p.id_vendedor = e_jp.id_empleado";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdPedidos.Rows.Clear();
                    while (reader.Read())
                    {
                        mostrarPedidos(reader);
                    }
                }

                // Desactivar la selección por defecto de la primera celda
                grdPedidos.CurrentCell = null;
            }
        }

        private (string fragmento, int idEmpleado) determinarFragmento(string empleado)
        {
            using (OracleConnection conn = Conexion.Conectar())
            {
                // Consulta para obtener el fragmento y el id_almacen según el nombre del empleado
                string strComm = $@"
                    SELECT 'pedidos_usa' AS fragmento, id_empleado FROM empleados_usa WHERE nombre = '{empleado}'
                    UNION ALL
                    SELECT 'pedidos_uk' AS fragmento, id_empleado FROM empleados_uk WHERE nombre = '{empleado}'
                    UNION ALL
                    SELECT 'pedidos_jp' AS fragmento, id_empleado FROM empleados_jp WHERE nombre = '{empleado}'";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Retornar el fragmento y el id_empleado encontrado
                            string fragmento = reader["fragmento"].ToString();
                            int idEmpleado = Convert.ToInt32(reader["id_empleado"]);
                            return (fragmento, idEmpleado);
                        }
                        else
                        {
                            // En caso de que no se encuentre un fragmento, retornar un valor por defecto o lanzar una excepción
                            throw new ArgumentException("Empleado no encontrado.");
                        }
                    }
                }
            }
        }

        private int determinarCliente(string cliente)
        {
            using (OracleConnection conn = Conexion.Conectar())
            {
                // Consulta para obtener el fragmento y el id_almacen según el nombre del almacén
                string strComm = $@"SELECT id_cliente FROM clientes WHERE nombre = '{cliente}'";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Retornar el id_cliente encontrado
                            int idAlmacen = Convert.ToInt32(reader["id_cliente"]);
                            return idAlmacen;
                        }
                        else
                        {
                            // En caso de que no se encuentre un fragmento, retornar un valor por defecto o lanzar una excepción
                            throw new ArgumentException("Cliente no encontrado.");
                        }
                    }
                }
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (camposEstanLlenos())
            {
                // Determinar el fragmento basado en el empleado ingresado
                string fragmento;
                int idEmpleado;
                try
                {
                    (fragmento, idEmpleado) = determinarFragmento(txtVendedor.Text);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idCliente;
                try
                {
                    idCliente = determinarCliente(txtCliente.Text);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                E_Pedidos nuevoPedido = new E_Pedidos
                {
                    id_cliente = idCliente,
                    estado = txtEstado.Text,
                    id_vendedor = idEmpleado,
                    fecha_pedido = Convert.ToDateTime(dtpFechaPedido.Value)
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        string strComm = $"INSERT INTO {fragmento} (id_cliente, estado, id_vendedor, fecha_pedido) ";
                        strComm += $"VALUES (:id_cliente, :estado, :id_vendedor, :fecha_pedido)";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            // Agregar los parámetros
                            comm.Parameters.Add(new OracleParameter("id_cliente", nuevoPedido.id_cliente));
                            comm.Parameters.Add(new OracleParameter("estado", nuevoPedido.estado));
                            comm.Parameters.Add(new OracleParameter("id_vendedor", nuevoPedido.id_vendedor));
                            comm.Parameters.Add(new OracleParameter("fecha_pedido", nuevoPedido.fecha_pedido));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Pedido registrado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                MessageBox.Show("No se pudo registrar el pedido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (idPedidoSeleccionado != -1 && camposEstanLlenos())
            {
                // Determinar el fragmento basado en el almacen 
                string fragmento;
                int idEmpleado;
                try
                {
                    (fragmento, idEmpleado) = determinarFragmento(txtVendedor.Text);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                E_Pedidos actualizarPedido = new E_Pedidos
                {
                    id_cliente = determinarCliente(txtCliente.Text),
                    estado = txtEstado.Text,
                    id_vendedor = idEmpleado,
                    fecha_pedido = Convert.ToDateTime(dtpFechaPedido.Value)
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        string strComm = $@"UPDATE {fragmento}
                                            SET id_cliente = :id_cliente, 
                                                estado = :estado,
                                                id_vendedor = :id_vendedor,
                                                fecha_pedido = :fecha_pedido 
                                            WHERE id_pedido = :idPedidoSeleccionado";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            // Agregar los parámetros
                            comm.Parameters.Add(new OracleParameter("id_cliente", actualizarPedido.id_cliente));
                            comm.Parameters.Add(new OracleParameter("estado", actualizarPedido.estado));
                            comm.Parameters.Add(new OracleParameter("id_vendedor", actualizarPedido.id_vendedor));
                            comm.Parameters.Add(new OracleParameter("fecha_pedido", actualizarPedido.fecha_pedido));
                            comm.Parameters.Add(new OracleParameter("idPedidoSeleccionado", idPedidoSeleccionado));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Pedido actualizado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                MessageBox.Show("No se pudo actualizar el pedido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Por favor, asegúrate de seleccionar un pedido antes de actualizarlo y de llenar todos los campos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idPedidoSeleccionado != -1)
            {
                // Determinar el fragmento basado en el empleado 
                string fragmento;
                int idEmpleado;
                try
                {
                    (fragmento, idEmpleado) = determinarFragmento(txtVendedor.Text);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                E_Pedidos eliminarPedido = new E_Pedidos
                {
                    id_pedido = idPedidoSeleccionado,
                    id_vendedor = idEmpleado
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        string strComm = $"DELETE FROM {fragmento} WHERE id_pedido = :id_pedido AND id_vendedor = :id_vendedor";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            comm.Parameters.Add(new OracleParameter("id_pedido", eliminarPedido.id_pedido));
                            comm.Parameters.Add(new OracleParameter("id_vendedor", eliminarPedido.id_vendedor));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Pedido eliminado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                MessageBox.Show("No se pudo eliminar el pedido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Por favor, asegúrate de seleccionar un pedido antes de eliminarlo.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Metodo para buscar pedidos por clientes
        private void btnBuscarPedido_Click(object sender, EventArgs e)
        {
            string nombreCliente = txtCliente.Text;

            using (conn = Conexion.Conectar())
            {
                strComm = $@"
                    SELECT 
                        p.id_pedido, c.nombre, p.estado, e_usa.nombre, p.fecha_pedido
                    FROM 
                        pedidos_usa p
                    JOIN 
                        clientes c ON p.id_cliente = c.id_cliente
                    LEFT JOIN 
                        empleados_usa e_usa ON p.id_vendedor = e_usa.id_empleado
                    WHERE
                        c.nombre LIKE '{nombreCliente}%'

                    UNION ALL

                    SELECT 
                        p.id_pedido, c.nombre, p.estado, e_uk.nombre, p.fecha_pedido
                    FROM 
                        pedidos_uk p
                    JOIN 
                        clientes c ON p.id_cliente = c.id_cliente
                    LEFT JOIN 
                        empleados_uk e_uk ON p.id_vendedor = e_uk.id_empleado
                    WHERE 
                        c.nombre LIKE '{nombreCliente}%'

                    UNION ALL

                    SELECT 
                        p.id_pedido, c.nombre, p.estado, e_jp.nombre, p.fecha_pedido
                    FROM 
                        pedidos_jp p
                    JOIN 
                        clientes c ON p.id_cliente = c.id_cliente
                    LEFT JOIN 
                        empleados_jp e_jp ON p.id_vendedor = e_jp.id_empleado
                    WHERE 
                        c.nombre LIKE '{nombreCliente}%'";

                using (comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdPedidos.Rows.Clear();
                    if (!reader.HasRows)
                    {
                        MessageBox.Show("Cliente no encontrado.");
                    }
                    else
                    {
                        while (reader.Read())
                        {
                            mostrarPedidos(reader);
                        }
                        btnLimpiar.PerformClick();
                    }
                    btnRefresh.PerformClick(); // Actualizar el DataGridView
                    btnLimpiar.PerformClick(); // Limpiar TextBoxes
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdPedidos.CurrentCell = null;
            idPedidoSeleccionado = -1;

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
                        p.id_pedido, c.nombre, p.estado, e_usa.nombre, p.fecha_pedido
                    FROM 
                        pedidos_usa p
                    JOIN 
                        clientes c ON p.id_cliente = c.id_cliente
                    LEFT JOIN 
                        empleados_usa e_usa ON p.id_vendedor = e_usa.id_empleado

                    UNION ALL

                    SELECT 
                        p.id_pedido, c.nombre, p.estado, e_uk.nombre, p.fecha_pedido
                    FROM 
                        pedidos_uk p
                    JOIN 
                        clientes c ON p.id_cliente = c.id_cliente
                    LEFT JOIN 
                        empleados_uk e_uk ON p.id_vendedor = e_uk.id_empleado

                    UNION ALL

                    SELECT 
                        p.id_pedido, c.nombre, p.estado, e_jp.nombre, p.fecha_pedido
                    FROM 
                        pedidos_jp p
                    JOIN 
                        clientes c ON p.id_cliente = c.id_cliente
                    LEFT JOIN 
                        empleados_jp e_jp ON p.id_vendedor = e_jp.id_empleado";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdPedidos.Rows.Clear();
                    while (reader.Read())
                    {
                        mostrarPedidos(reader);
                    }
                }

                // Desactivar la selección por defecto de la primera celda
                grdPedidos.CurrentCell = null;
                idPedidoSeleccionado = -1;
            }
        }

        private void grdAlmacenes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar si se ha seleccionado una fila
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                DataGridViewRow row = grdPedidos.Rows[e.RowIndex];
                idPedidoSeleccionado = Convert.ToInt32(row.Cells[0].Value);
                txtCliente.Text = row.Cells[1].Value.ToString();
                txtEstado.Text = row.Cells[2].Value.ToString();
                txtVendedor.Text = row.Cells[3].Value.ToString();
                dtpFechaPedido.Value = Convert.ToDateTime(row.Cells[4].Value);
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

        private void mostrarPedidos(OracleDataReader reader)
        {
            grdPedidos.Rows.Add(reader.GetInt32(0), reader.GetString(1), 
                                reader.GetString(2), reader.GetString(3), 
                                reader.GetDateTime(4));
        }

        private void grdPedidos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Determinar el fragmento basado en el empleado 
            string fragmento;
            try
            {
                (fragmento, _) = determinarFragmento(txtVendedor.Text);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Ha ocurrido un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(fragmento == "pedidos_usa")
            {
                fragmento = "items_pedido_usa";
            }
            else if(fragmento == "pedidos_uk")
            {
                fragmento = "items_pedido_uk";
            }
            else if(fragmento == "pedidos_jp")
            {
                fragmento = "items_pedido_jp";
            }

            frmItemsPedido items = new frmItemsPedido();
            items.txtIdPedido.Text = this.grdPedidos.CurrentRow.Cells[0].Value.ToString();
            items.txtCliente.Text = this.grdPedidos.CurrentRow.Cells[1].Value.ToString();
            items.fragmentoItems = fragmento;
            items.ShowDialog();
        }
    }
}
