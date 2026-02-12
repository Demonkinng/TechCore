using hardwareStore.Datos;
using hardwareStore.Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace hardwareStore.Presentacion
{
    public partial class frmProductos : Form
    {
        string strComm = null;
        string strCmb = null;
        OracleConnection conn = null;
        OracleCommand comm = null;
        private int idProductoSeleccionado = -1; //almacena el id del producto seleccionado

        public frmProductos()
        {
            InitializeComponent();
        }

        private void frmProductos_Load(object sender, EventArgs e)
        {
            // Establecer cabecera del DataGridView
            grdProductos.ColumnCount = 5;
            grdProductos.Columns[0].HeaderText = "ID";
            grdProductos.Columns[1].HeaderText = "Nombre";
            grdProductos.Columns[2].HeaderText = "Descripción";
            grdProductos.Columns[3].HeaderText = "Costo";
            grdProductos.Columns[4].HeaderText = "Categoria";


            using (conn = Conexion.Conectar())
            {
                // Consulta para obtener los datos de los productos
                strComm = @"
                    SELECT p.id_producto, p.nombre_producto, p.descripcion, p.costo, c.nombre_categoria
                    FROM 
                        productos p
                    JOIN
                        categorias_producto c
                    ON
                        p.id_categoria = c.id_categoria";

                // Consulta para llenar el combo box con las categorias de los productos
                strCmb = @"SELECT nombre_categoria
                           FROM categorias_producto
                           ORDER BY id_categoria";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdProductos.Rows.Clear();
                        while (reader.Read())
                        {
                            // Llenar el DataGridView con los datos de todos los productos
                            mostrarProductos(reader);
                        }
                    }
                }

                using (OracleCommand comm = new OracleCommand(strCmb, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        cmbCategoria.Items.Clear();
                        while (reader.Read())
                        {
                            // Llenar el ComboBox con las direcciones de las tiendas
                            cmbCategoria.Items.Add(reader["nombre_categoria"].ToString());
                        }
                    }
                }
            }

            // Establece el primer item del comboBox como seleccionado
            if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = -1;
            // Desactivar la selección por defecto de la primera celda
            grdProductos.CurrentCell = null;
        }

        private int determinarCategoria(string categoria)
        {
            using (conn = Conexion.Conectar())
            {
                // Consulta para obtener el id de la categoria seleccionada
                strComm = $@"SELECT id_categoria FROM categorias_producto WHERE nombre_categoria = '{categoria}'";

                using (comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Retornar el id_categoria encontrado
                            int idCategoria = Convert.ToInt32(reader["id_categoria"]);
                            return idCategoria;
                        }
                        else
                        {
                            // En caso de que no se encuentre una categoria, retornar un valor por defecto o lanzar una excepción
                            throw new ArgumentException("Categoría no válida.");
                        }
                    }
                }
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (camposEstanLlenos() && cmbCategoria.SelectedIndex > -1)
            {
                E_Productos nuevoProducto = new E_Productos
                {
                    nombre_producto = txtNombre.Text,
                    descripcion = txtDescripcion.Text,
                    costo = Convert.ToDouble(txtCosto.Text),
                    categoria = (cmbCategoria.SelectedIndex + 1)
                };

                // Crear la conexión a la base de datos
                using (conn = Conexion.Conectar())
                {
                    // Consulta para insertar datos en la tabla productos
                    string strComm = $"INSERT INTO productos (nombre_producto, descripcion, costo, id_categoria) ";
                    strComm += $"VALUES (:nombre_producto, :descripcion, :costo, :id_categoria)";

                    using (comm = new OracleCommand(strComm, conn))
                    {
                        // Agregar los parámetros
                        comm.Parameters.Add(new OracleParameter("nombre_almacen", nuevoProducto.nombre_producto));
                        comm.Parameters.Add(new OracleParameter("descripcion", nuevoProducto.descripcion));
                        comm.Parameters.Add(new OracleParameter("costo", nuevoProducto.costo));
                        comm.Parameters.Add(new OracleParameter("id_categoria", nuevoProducto.categoria));

                        int rowsAffected = comm.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Mostrar mensaje de inserción exitosa
                            MessageBox.Show("Producto registrado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Actualizar el DataGridView
                            btnRefresh.PerformClick();
                            //Limpiar TextBoxes
                            btnLimpiar.PerformClick();
                        }
                        else
                        {
                            // Mostrar mensaje si no se insertaron filas
                            MessageBox.Show("No se pudo registrar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            // Verificar si se ha seleccionado un producto y si los campos están llenos
            if (idProductoSeleccionado != -1 && camposEstanLlenos() && cmbCategoria.SelectedIndex > -1)
            {
                E_Productos actualizarProducto = new E_Productos
                {
                    id_producto = idProductoSeleccionado,
                    nombre_producto = txtNombre.Text,
                    descripcion = txtDescripcion.Text,
                    costo = Convert.ToDouble(txtCosto.Text),
                    categoria = (cmbCategoria.SelectedIndex + 1)
                };

                try
                {
                    // Crear la conexión a la base de datos
                    using (OracleConnection conn = Conexion.Conectar())
                    {
                        // Consulta para actualizar los datos de un producto
                        string strComm = @"
                            UPDATE productos 
                            SET nombre_producto = :nombreProducto, descripcion = :descripcion, costo = :costo, id_categoria = :id_categoria
                            WHERE id_producto = :idProductoSeleccionado";

                        using (OracleCommand comm = new OracleCommand(strComm, conn))
                        {
                            // Agregar los parámetros
                            comm.Parameters.Add(new OracleParameter("nombre_almacen", actualizarProducto.nombre_producto));
                            comm.Parameters.Add(new OracleParameter("descripcion", actualizarProducto.descripcion));
                            comm.Parameters.Add(new OracleParameter("costo", actualizarProducto.costo));
                            comm.Parameters.Add(new OracleParameter("id_categoria", actualizarProducto.categoria));
                            comm.Parameters.Add(new OracleParameter("idProductoSeleccionado", actualizarProducto.id_producto));

                            int rowsAffected = comm.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                // Mostrar mensaje de actualización exitosa
                                MessageBox.Show("Producto actualizado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnRefresh.PerformClick(); // Actualizar el DataGridView
                                btnLimpiar.PerformClick(); // Limpiar TextBoxes
                            }
                            else
                            {
                                // Mostrar mensaje si no se actualizaron filas
                                MessageBox.Show("No se pudo actualizar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                // Mostrar un mensaje indicando que se debe seleccionar un producto
                MessageBox.Show("Por favor, asegúrate de seleccionar un producto antes de actualizarlo y de llenar todos los campos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verificar si se ha seleccionado un producto y si los campos están llenos
            if (idProductoSeleccionado != -1 && camposEstanLlenos() && cmbCategoria.SelectedIndex > -1)
            {
                E_Productos producto_eliminar = new E_Productos
                {
                    id_producto = idProductoSeleccionado,
                    nombre_producto = txtNombre.Text,
                    descripcion = txtDescripcion.Text,
                    costo = Convert.ToDouble(txtCosto.Text),
                    categoria = (cmbCategoria.SelectedIndex + 1)
                };

                // Crear la conexión a la base de datos
                using (conn = Conexion.Conectar())
                {
                    // Consulta para eliminar un producto
                    string strComm = $"DELETE FROM productos WHERE id_producto = :id_producto";
                    using (comm = new OracleCommand(strComm, conn))
                    {
                        // Agregar los parámetros
                        comm.Parameters.Add(new OracleParameter("id_producto", producto_eliminar.id_producto));

                        int rowsAffected = comm.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Mostrar mensaje de inserción exitosa
                            MessageBox.Show("Producto eliminado con éxito.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Actualizar el DataGridView
                            btnRefresh.PerformClick();
                            //Limpiar TextBoxes
                            btnLimpiar.PerformClick();
                        }
                        else
                        {
                            // Mostrar mensaje si no se insertaron filas
                            MessageBox.Show("No se pudo eliminar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                // Mostrar un mensaje indicando que se debe seleccionar un producto
                MessageBox.Show("Por favor, asegúrate de seleccionar un producto antes de eliminarlo.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        string nombre_producto = "";
        // Metodo para buscar productos por nombre
        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdProductos.CurrentCell = null;

            using (conn = Conexion.Conectar())
            {
                nombre_producto = txtNombre.Text;

                // Consulta para obtener los datos de la tablaproductos segun el nombre ingresado
                strComm = $@"
                    SELECT p.id_producto, p.nombre_producto, p.descripcion, p.costo, c.nombre_categoria
                    FROM productos p
                    JOIN categorias_producto c
                    ON p.id_categoria = c.id_categoria
                    WHERE nombre_producto LIKE '{nombre_producto}%'";

                using (comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdProductos.Rows.Clear();
                        if (!reader.HasRows)
                        {
                            MessageBox.Show("Prodcuto no encontrado.");
                            btnRefresh.PerformClick();
                        }
                        else
                        {
                            while (reader.Read())
                            {
                                // Llenar el DataGridView con los datos de la busqueda
                                mostrarProductos(reader);
                            }
                            // Desactivar la selección por defecto de la primera celda
                            grdProductos.CurrentCell = null;
                        }
                    }
                }
            }
        }

        int categoria_producto;
        private void btnFiltrarCategoria_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdProductos.CurrentCell = null;

            using (conn = Conexion.Conectar())
            {
                categoria_producto = cmbCategoria.SelectedIndex + 1;

                // Consulta para obtener los datos de la tabla productos segun la categoria ingresada
                strComm = $@"
                    SELECT p.id_producto, p.nombre_producto, p.descripcion, p.costo, c.nombre_categoria
                    FROM productos p
                    JOIN categorias_producto c  
                    ON p.id_categoria = c.id_categoria
                    WHERE p.id_categoria = {categoria_producto}";

                using (comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdProductos.Rows.Clear();
                        if (!reader.HasRows)
                        {
                            MessageBox.Show("No hay productos con esa categoria.");
                        }
                        else
                        {
                            while (reader.Read())
                            {
                                // Llenar el DataGridView con los datos de la busqueda
                                mostrarProductos(reader);
                            }
                        }
                        btnRefresh.PerformClick();
                        btnLimpiar.PerformClick();
                    }
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Desactivar la selección por defecto de la primera celda
            grdProductos.CurrentCell = null;
            idProductoSeleccionado = -1;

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
                // Consulta para obtener los datos de los productos
                strComm = @"
                    SELECT p.id_producto, p.nombre_producto, p.descripcion, p.costo, c.nombre_categoria
                    FROM 
                        productos p
                    JOIN
                        categorias_producto c
                    ON
                        p.id_categoria = c.id_categoria
                    ";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdProductos.Rows.Clear();

                        while (reader.Read())
                        {
                            // Llenar el DataGridView con los datos de todos los productos
                            mostrarProductos(reader);
                        }

                        // Desactivar la selección por defecto de la primera celda
                        grdProductos.CurrentCell = null;
                        idProductoSeleccionado = -1;
                    }
                }
            }
        }

        private void grdProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar si se ha seleccionado una fila
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Obtener el ID del producto seleccionado y pasar dichos valores a los txt
                DataGridViewRow row = grdProductos.Rows[e.RowIndex];

                idProductoSeleccionado = Convert.ToInt32(row.Cells[0].Value);
                txtNombre.Text = row.Cells[1].Value.ToString();
                txtDescripcion.Text = row.Cells[2].Value.ToString();
                txtCosto.Text = row.Cells[3].Value.ToString();
                cmbCategoria.Text = row.Cells[4].Value.ToString();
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

        private void mostrarProductos(OracleDataReader reader)
        {
            grdProductos.Rows.Add(reader.GetInt32(0), reader.GetString(1),
                                  reader.GetString(2), reader.GetDouble(3),
                                  reader.GetString(4));
        }

        private void txtCosto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void btnNuevaCategoria_Click(object sender, EventArgs e)
        {
            frmCategoriasProducto frmCategorias = new frmCategoriasProducto();
            frmCategorias.ShowDialog();
        }
    }
}
