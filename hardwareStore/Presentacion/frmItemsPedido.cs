using hardwareStore.Datos;
using hardwareStore.Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace hardwareStore.Presentacion
{
    public partial class frmItemsPedido : Form
    {
        string strComm = null;
        OracleConnection conn = null;
        OracleCommand comm = null;
        private int idItemSeleccionado = -1; //almacena el id del item seleccionado
        public string fragmentoItems;

        public frmItemsPedido()
        {
            InitializeComponent();
        }

        private void frmItems_Load(object sender, EventArgs e)
        {
            // Establecer cabecera del DataGridView
            grdItems.ColumnCount = 4;
            grdItems.Columns[0].HeaderText = "Item ID";
            grdItems.Columns[1].HeaderText = "Producto";
            grdItems.Columns[2].HeaderText = "Cantidad";
            grdItems.Columns[3].HeaderText = "Precio Unitario";

            using (conn = Conexion.Conectar())
            {
                strComm = $@"
                    SELECT i.item_id, p.nombre_producto, i.cantidad, i.precio_unitario
                    FROM {fragmentoItems} i
                    JOIN productos p ON i.id_producto = p.id_producto
                    WHERE i.id_pedido = {txtIdPedido.Text}";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdItems.Rows.Clear();
                    while (reader.Read())
                    {
                        mostrarItems(reader);
                    }
                }

                // Desactivar la selección por defecto de la primera celda
                grdItems.CurrentCell = null;
            }
        }

        private int determinarProducto(string producto)
        {
            using (OracleConnection conn = Conexion.Conectar())
            {
                // Consulta para obtener el id_producto según el nombre del producto
                string strComm = $@"SELECT id_producto FROM productos WHERE nombre_producto = '{producto}'";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Retornar el id_producto encontrado
                            int idProducto = Convert.ToInt32(reader["id_producto"]);
                            return idProducto;
                        }
                        else
                        {
                            // En caso de que no se encuentre un fragmento, retornar un valor por defecto o lanzar una excepción
                            throw new ArgumentException("Producto no encontrado.");
                        }
                    }
                }
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (camposEstanLlenos())
            {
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

                E_Items_Pedido nuevoItem = new E_Items_Pedido
                {
                    id_producto = idProducto,
                    cantidad = Convert.ToDouble(txtCantidad.Text),
                    precio = Convert.ToDouble(txtPrecio.Text)
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        string strComm = $"INSERT INTO {fragmentoItems} (id_pedido, id_producto, cantidad, precio_unitario) ";
                        strComm += $"VALUES (:id_pedido, :id_producto, :cantidad, :precio_unitario)";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            // Agregar los parámetros
                            comm.Parameters.Add(new OracleParameter("id_pedido", txtIdPedido.Text));
                            comm.Parameters.Add(new OracleParameter("id_producto", nuevoItem.id_producto));
                            comm.Parameters.Add(new OracleParameter("cantidad", nuevoItem.cantidad));
                            comm.Parameters.Add(new OracleParameter("precio_unitario", nuevoItem.precio));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Item registrado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                MessageBox.Show("No se pudo registrar el item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (idItemSeleccionado != -1 && camposEstanLlenos())
            {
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

                E_Items_Pedido actualizarItem = new E_Items_Pedido
                {
                    id_producto = idProducto,
                    cantidad = Convert.ToDouble(txtCantidad.Text),
                    precio = Convert.ToDouble(txtPrecio.Text)
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        strComm = $@"
                            UPDATE {fragmentoItems}
                            SET id_producto = :id_producto, 
                                cantidad = :cantidad, 
                                precio_unitario = :precio_unitario 
                            WHERE id_pedido = :id_pedido AND item_id = :item_id";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            comm.Parameters.Add(new OracleParameter("id_producto", actualizarItem.id_producto));
                            comm.Parameters.Add(new OracleParameter("cantidad", actualizarItem.cantidad));
                            comm.Parameters.Add(new OracleParameter("precio_unitario", actualizarItem.precio));
                            comm.Parameters.Add(new OracleParameter("id_pedido", txtIdPedido.Text));
                            comm.Parameters.Add(new OracleParameter("item_id", idItemSeleccionado));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Item actualizado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick();
                                btnLimpiar.PerformClick();
                            }
                            else
                            {
                                MessageBox.Show("No se pudo actualizar el item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Por favor, asegúrate de seleccionar un item antes de actualizarlo y de llenar todos los campos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idItemSeleccionado != -1)
            {
                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        strComm = $@"DELETE FROM {fragmentoItems} WHERE id_pedido = :id_pedido AND item_id = :item_id";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            comm.Parameters.Add(new OracleParameter("id_pedido", txtIdPedido.Text));
                            comm.Parameters.Add(new OracleParameter("item_id", idItemSeleccionado));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Item eliminado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick();
                                btnLimpiar.PerformClick();
                            }
                            else
                            {
                                MessageBox.Show("No se pudo eliminar el item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Por favor, asegúrate de seleccionar un item antes de eliminarlo.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdItems.CurrentCell = null;
            idItemSeleccionado = -1;

            // Limpiar TextBoxes
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    TextBox textBox = (TextBox)control;
                    // Verificar si el TextBox no es de solo lectura
                    if (!textBox.ReadOnly)
                    {
                        textBox.Text = string.Empty;
                    }
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            using (conn = Conexion.Conectar())
            {
                strComm = $@"
                    SELECT i.item_id, p.nombre_producto, i.cantidad, i.precio_unitario
                    FROM {fragmentoItems} i
                    JOIN productos p ON i.id_producto = p.id_producto
                    WHERE i.id_pedido = {txtIdPedido.Text}";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdItems.Rows.Clear();
                    while (reader.Read())
                    {
                        mostrarItems(reader);
                    }
                }

                // Desactivar la selección por defecto de la primera celda
                grdItems.CurrentCell = null;
                idItemSeleccionado = -1;
            }
        }

        private void grdItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar si se ha seleccionado una fila
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                DataGridViewRow row = grdItems.Rows[e.RowIndex];
                idItemSeleccionado = Convert.ToInt32(row.Cells[0].Value);
                txtProducto.Text = row.Cells[1].Value.ToString();
                txtCantidad.Text = row.Cells[2].Value.ToString();
                txtPrecio.Text = row.Cells[3].Value.ToString();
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

        private void mostrarItems(OracleDataReader reader)
        {
            grdItems.Rows.Add(reader.GetInt32(0), reader.GetString(1), 
                              reader.GetInt32(2), reader.GetDouble(3));
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }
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
