using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace hardwareStore.Presentacion
{
    public partial class MainForm : Form
    {
        private Form formActivo;
        public MainForm()
        {
            InitializeComponent();
            //string username = LoginForm.LoggedInUsername;
            //string email = LoginForm.LoggedInEmail;
            //txtNombreVendedor.Text = username;
            //txtCorreoVendedor.Text = email;
            pnlOpcion.Height = btnAlmacenes.Height;
            pnlOpcion.Top = btnAlmacenes.Top;
            abrirFormularioHijo(new frmAlmacenes());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            //var loginForm = new LoginForm();
            //loginForm.Show();
            this.Close();
        }

        private void btnAlmacenes_Click(object sender, EventArgs e)
        {
            pnlOpcion.Height = btnAlmacenes.Height;
            pnlOpcion.Top = btnAlmacenes.Top;
            abrirFormularioHijo(new frmAlmacenes());
        }

        private void btnProdcutos_Click(object sender, EventArgs e)
        {
            pnlOpcion.Height = btnProductos.Height;
            pnlOpcion.Top = btnProductos.Top;
            abrirFormularioHijo(new frmProductos());
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            pnlOpcion.Height = btnClientes.Height;
            pnlOpcion.Top = btnClientes.Top;
            abrirFormularioHijo(new frmClientes());
        }

        private void btnPedidos_Click(object sender, EventArgs e)
        {
            pnlOpcion.Height = btnPedidos.Height;
            pnlOpcion.Top = btnPedidos.Top;
            abrirFormularioHijo(new frmPedidos());
        }

        private void btnInventarios_Click(object sender, EventArgs e)
        {
            pnlOpcion.Height = btnInventarios.Height;
            pnlOpcion.Top = btnInventarios.Top;
            abrirFormularioHijo(new frmInventarios());
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            pnlOpcion.Height = btnEmpleados.Height;
            pnlOpcion.Top = btnEmpleados.Top;
            abrirFormularioHijo(new frmEmpleados());

        }

        private void btnAuditoria_Click(object sender, EventArgs e)
        {
            pnlOpcion.Height = btnAuditoria.Height;
            pnlOpcion.Top = btnAuditoria.Top;
            abrirFormularioHijo(new frmAuditoria());
        }

        private void abrirFormularioHijo(Form formHijo)
        {
            if (formActivo != null)
            {
                formActivo.Close();
            }
            formActivo = formHijo;
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;
            this.pnlContenedor.Controls.Add(formHijo);
            this.pnlContenedor.Tag = formHijo;
            formHijo.BringToFront();
            formHijo.Show();
        }

    }
}
