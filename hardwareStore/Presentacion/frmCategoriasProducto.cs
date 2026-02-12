using hardwareStore.Datos;
using hardwareStore.Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace hardwareStore.Presentacion
{
    public partial class frmCategoriasProducto : Form
    {
        string strComm = null;
        OracleConnection conn = null;
        OracleCommand comm = null;
        private int idCategoriaSeleccionada = -1; //almacena el id del item seleccionado

        public frmCategoriasProducto()
        {
            InitializeComponent();
        }

        private void frmItems_Load(object sender, EventArgs e)
        {
            // Establecer cabecera del DataGridView
            grdCategorias.ColumnCount = 2;
            grdCategorias.Columns[0].HeaderText = "ID";
            grdCategorias.Columns[1].HeaderText = "Categoría";

            using (conn = Conexion.Conectar())
            {
                strComm = $@"
                    SELECT id_categoria, nombre_categoria
                    FROM categorias_producto
                    ORDER BY id_categoria";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdCategorias.Rows.Clear();
                    while (reader.Read())
                    {
                        mostrarItems(reader);
                    }
                }

                // Desactivar la selección por defecto de la primera celda
                grdCategorias.CurrentCell = null;
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (camposEstanLlenos())
            {
                E_CategoriaProducto nuevoItem = new E_CategoriaProducto
                {
                    nombre_categoria = txtCategoria.Text
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        string strComm = $"INSERT INTO categorias_producto (nombre_categoria) ";
                        strComm += $"VALUES (:nombre_categoria)";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            // Agregar los parámetros
                            comm.Parameters.Add(new OracleParameter("nombre_categoria", nuevoItem.nombre_categoria));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Categoría registrada con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                MessageBox.Show("No se pudo registrar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (idCategoriaSeleccionada != -1 && camposEstanLlenos())
            {
                E_CategoriaProducto actualizarItem = new E_CategoriaProducto
                {
                    nombre_categoria = txtCategoria.Text
                };

                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        strComm = $@"
                            UPDATE categorias_producto
                            SET nombre_categoria = :nombre_categoria
                            WHERE id_categoria = :id_categoria";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            comm.Parameters.Add(new OracleParameter("nombre_categoria", actualizarItem.nombre_categoria));
                            comm.Parameters.Add(new OracleParameter("id_categoria", idCategoriaSeleccionada));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Categoría actualizada con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick();
                                btnLimpiar.PerformClick();
                            }
                            else
                            {
                                MessageBox.Show("No se pudo actualizar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Por favor, asegúrate de seleccionar una categoría antes de actualizarla y de llenar todos los campos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idCategoriaSeleccionada != -1)
            {
                try
                {
                    using (conn = Conexion.Conectar())
                    {
                        strComm = $@"DELETE FROM categorias_producto WHERE id_categoria = :id_categoria";

                        using (comm = new OracleCommand(strComm, conn))
                        {
                            comm.Parameters.Add(new OracleParameter("id_categoria", idCategoriaSeleccionada));

                            int rowsAffected = comm.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Categoría eliminada con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick();
                                btnLimpiar.PerformClick();
                            }
                            else
                            {
                                MessageBox.Show("No se pudo eliminar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Por favor, asegúrate de seleccionar una categoría antes de eliminarlo.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdCategorias.CurrentCell = null;
            idCategoriaSeleccionada = -1;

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
                    SELECT id_categoria, nombre_categoria
                    FROM categorias_producto
                    ORDER BY id_categoria";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                using (OracleDataReader reader = comm.ExecuteReader())
                {
                    grdCategorias.Rows.Clear();
                    while (reader.Read())
                    {
                        mostrarItems(reader);
                    }
                }

                // Desactivar la selección por defecto de la primera celda
                grdCategorias.CurrentCell = null;
                idCategoriaSeleccionada = -1;
            }
        }

        private void grdItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar si se ha seleccionado una fila
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                DataGridViewRow row = grdCategorias.Rows[e.RowIndex];
                idCategoriaSeleccionada = Convert.ToInt32(row.Cells[0].Value);
                txtCategoria.Text = row.Cells[1].Value.ToString();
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
            grdCategorias.Rows.Add(reader.GetInt32(0), reader.GetString(1));
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
