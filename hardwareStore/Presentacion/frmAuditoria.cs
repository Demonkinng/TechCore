using hardwareStore.Datos;
using hardwareStore.Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace hardwareStore.Presentacion
{
    public partial class frmAuditoria : Form
    {
        string strComm = null;
        OracleConnection conn = null;
        OracleCommand comm = null;

        public frmAuditoria()
        {
            InitializeComponent();
        }

        private void frmAlmacenes_Load(object sender, EventArgs e)
        {
            // Establecer cabecera del DataGridView
            grdAuditoria.ColumnCount = 6;
            grdAuditoria.Columns[0].HeaderText = "Usuario";
            grdAuditoria.Columns[1].HeaderText = "Fecha";
            grdAuditoria.Columns[2].HeaderText = "Tipo Operacioón";
            grdAuditoria.Columns[3].HeaderText = "Tabla";
            grdAuditoria.Columns[4].HeaderText = "Anterior";
            grdAuditoria.Columns[5].HeaderText = "Nuevo";

            using (conn = Conexion.Conectar())
            {
                // Consulta para obtener los datos de la tabla auditoria
                strComm = @"
                    SELECT user_name, fecha, tipo_operacion, nombre_table, anterior, nuevo FROM auditoria";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdAuditoria.Rows.Clear();
                        while (reader.Read())
                        {
                            // Llenar el DataGridView con los datos de todos los fragmentos de almacenes
                            mostrarAuditoria(reader);
                        }
                    }
                }
            }

            // Desactivar la selección por defecto de la primera celda
            grdAuditoria.CurrentCell = null;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            using (conn = Conexion.Conectar())
            {
                // Consulta
                strComm = @"
                    SELECT user_name, fecha, tipo_operacion, nombre_table, anterior, nuevo FROM auditoria";

                using (OracleCommand comm = new OracleCommand(strComm, conn))
                {
                    using (OracleDataReader reader = comm.ExecuteReader())
                    {
                        grdAuditoria.Rows.Clear();

                        while (reader.Read())
                        {
                            // Llenar el DataGridView con los datos de todos los fragmentos de almacenes
                            mostrarAuditoria(reader);
                        }

                        // Desactivar la selección por defecto de la primera celda
                        grdAuditoria.CurrentCell = null;
                    }
                }
            }
        }

        private void grdAlmacenes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar si se ha seleccionado una fila
            //if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            //{
            //    // Obtener el ID del almacen seleccionado y pasar dichos valores a los txt
            //    DataGridViewRow row = grdAuditoria.Rows[e.RowIndex];

            //    idAlmacenSeleccionado = Convert.ToInt32(row.Cells[0].Value);
            //    txtNombre.Text = row.Cells[1].Value.ToString();
            //    txtDireccion.Text = row.Cells[2].Value.ToString();
            //    txtPais.Text = row.Cells[3].Value.ToString();
            //}
        }

        private void mostrarAuditoria(OracleDataReader reader)
        {
            grdAuditoria.Rows.Add(reader.GetString(0), reader.GetDateTime(1),
                                  reader.GetString(2), reader.GetString(3),
                                  reader.GetString(4), reader.GetString(5));
        }
    }
}
