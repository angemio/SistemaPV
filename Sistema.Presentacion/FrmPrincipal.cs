using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmPrincipal : Form
    {
        private int childFormNumber = 0;

        public FrmPrincipal()
        {
            InitializeComponent();

            // llamamos a CustomizarDiseno

            CustomizarDiseno();
        }
        #region "Mis variables"

        private Form formulatioActivo;


        #endregion

        #region "Mis metodos"

        // metodo para ocultar los paneles

        private void CustomizarDiseno()
        {
            panelProcesos.Visible = false;
            panelReportes.Visible = false;
            panelDatosMaestros.Visible = false;
        }

        // metodo para ocultar los submenus

        private void OcultarSubMenu()
        {
            if (panelProcesos.Visible)
            {
                panelProcesos.Visible = false;
            }

            if (panelReportes.Visible)
            {
                panelReportes.Visible = false;

            }
            if (panelDatosMaestros.Visible)
            {
                panelDatosMaestros.Visible = false;
            }
        }

        // metodo para mostrar los submenus

        private void MostrarSubMenu(Panel panel)
        {
            if (!panel.Visible)
            {
                OcultarSubMenu();
                panel.Visible = true;
            }
            else
            {
                panel.Visible = false;
            }
        }

        //metodo para cargar un formulario

        private void AbrirFormulario(Form form)
        {
            if (formulatioActivo != null)
            {
                formulatioActivo.Close();
            }
            formulatioActivo = form;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill; 
            panelPrincipal.Controls.Add(form);
            panelPrincipal.Tag = form;
            form.StartPosition = FormStartPosition.CenterParent;
            form.BringToFront();
            form.Show();

        }

        #endregion

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void puntosDeVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // instanciar un objeto del formulario

            FrmPuntoVenta frm = new FrmPuntoVenta();

            // debo decirle quien es su padre o contenedor
            frm.MdiParent = this;
            frm.Show();
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmProducto frmProducto = new FrmProducto();
            frmProducto.MdiParent = this;
            frmProducto.Show();
        }

        private void marcasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMarca frmMarca = new FrmMarca();

            frmMarca.MdiParent = this;
            frmMarca.Show();
        }

        private void unidadesDeMedidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUnidadMedida frmUnidadMedida = new FrmUnidadMedida();

            frmUnidadMedida.MdiParent = this;
            frmUnidadMedida.Show();
        }

        private void subfamiliasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmSubFamilia frmSubFamilia = new FrmSubFamilia();
            
            frmSubFamilia.MdiParent = this;
            frmSubFamilia.Show();
        }

        private void familiasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmFamilia frmFamilia = new FrmFamilia();   

            frmFamilia.MdiParent = this;
            frmFamilia.Show();
        }

        private void areaDeDespachoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAreaDespacho frmAreaDespacho = new FrmAreaDespacho();
            frmAreaDespacho.MdiParent = this;
            frmAreaDespacho.Show();
        }

        private void mesasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMesa frmMesa = new FrmMesa();
            frmMesa.MdiParent = this;   
            frmMesa.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblHora.Text = "Hora: " +  DateTime.Now.ToLongTimeString();
            lblFecha.Text = "Fecha: " + DateTime.Now.ToLongDateString();

        }

        private void btnProcesos_Click(object sender, EventArgs e)
        {
            lblModuloActual.Text = btnProcesos.Text;
            MostrarSubMenu(panelProcesos);

        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panelReportes);
        }

        private void btnDatosMaestros_Click(object sender, EventArgs e)
        {
            lblModuloActual.Text = btnDatosMaestros.Text;
            MostrarSubMenu(panelDatosMaestros);
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            lblModuloActual.Text = btnProductos.Text;
            AbrirFormulario(new FrmProducto());
        }

        private void btnMarcas_Click(object sender, EventArgs e)
        {
            lblModuloActual.Text = btnMarcas.Text;
            AbrirFormulario(new FrmMarca());
        }

        private void btnUnidadesMedida_Click(object sender, EventArgs e)
        {
            lblModuloActual.Text = btnUnidadesMedida.Text;
            AbrirFormulario(new FrmUnidadMedida());
        }

        private void btnSubFamilia_Click(object sender, EventArgs e)
        {
            lblModuloActual.Text = btnSubFamilia.Text;
            AbrirFormulario(new FrmSubFamilia());
        }

        private void btnFamilias_Click(object sender, EventArgs e)
        {
            lblModuloActual.Text = btnFamilias.Text;
            AbrirFormulario(new FrmFamilia());
        }

        private void btnPuntoVenta_Click(object sender, EventArgs e)
        {
            lblModuloActual.Text = btnPuntoVenta.Text;
            AbrirFormulario(new FrmPuntoVenta());
        }

        private void btnAreaDespacho_Click(object sender, EventArgs e)
        {
            lblModuloActual.Text = btnAreaDespacho.Text;
            AbrirFormulario(new FrmAreaDespacho());
        }

        private void btnMesas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmMesa());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            lblModuloActual.Text = btnDashboard.Text;
            CustomizarDiseno();
        }

        private void btnRegistrarPedidos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmRegistroPedidos());
        }
    }
}
