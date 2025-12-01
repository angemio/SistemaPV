using System;
using System.Data;
using System.Windows.Forms;
using Sistema.Negocios;

namespace Sistema.Presentacion
{
    public partial class FrmSubFamilia : Form
    {
        public FrmSubFamilia()
        {
            InitializeComponent();
        }

        #region "Mis variables"

        int codigo = 0;
        public int EstadoGuardar { get; set; }

        #endregion

        #region "Mis Metodos"

        private void MensajeOK(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void LimpiarControles()
        {
            txtDescripcion.Clear();
            cmbFamilia.SelectedIndex = -1;
            txtDescripcion.Focus();
        }

        private void EstadoControles(bool estado)
        {
            txtDescripcion.Enabled = estado;
            cmbFamilia.Enabled = estado;
        }

        private void Formato()
        {
            dgvListado.Columns["codigo_sf"].HeaderText = "CÓDIGO";
            dgvListado.Columns["descripcion_sf"].HeaderText = "SUBFAMILIA";
            dgvListado.Columns["descripcion_fa"].HeaderText = "FAMILIA";
            dgvListado.Columns["codigo_fa"].Visible = false;
        }

        private void ListarFamilias()
        {
            try
            {
                cmbFamilia.DataSource = NFamilia.Listar("%");
                cmbFamilia.ValueMember = "codigo_fa";
                cmbFamilia.DisplayMember = "descripcion_fa";
                cmbFamilia.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Listar(string valor)
        {
            try
            {
                dgvListado.DataSource = NSubFamilia.Listar(valor);
                this.Formato();
                this.LimpiarControles();
                this.EstadoControles(false);
                this.EstadoBotones(true);
                this.BotonesProcesos(false);
                lblTotal.Text = "Total de registros: " + dgvListado.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Buscar(string valor)
        {
            try
            {
                dgvListado.DataSource = NSubFamilia.Listar(valor);
                this.Formato();
                lblTotal.Text = "Total de registros: " + dgvListado.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void EstadoBotones(bool estado)
        {
            btnNuevo.Enabled = estado;
            btnActualizar.Enabled = estado;
            btnEliminar.Enabled = estado;
            btnReporte.Enabled = estado;
        }

        private void BotonesProcesos(bool estado)
        {
            btnGuardar.Enabled = estado;
            btnCancelar.Enabled = estado;
        }

        private void SeleccionarItem()
        {
            if (dgvListado.CurrentRow == null)
            {
                MensajeError("Debes seleccionar un registro.");
                return;
            }

            codigo = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_sf"].Value);
            txtDescripcion.Text = Convert.ToString(dgvListado.CurrentRow.Cells["descripcion_sf"].Value);
            cmbFamilia.SelectedValue = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_fa"].Value);
        }

        private void Guardar()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MensajeError("Debe ingresar el nombre de la subfamilia.");
                    return;
                }
                if (cmbFamilia.SelectedIndex < 0)
                {
                    MensajeError("Debe seleccionar una familia.");
                    return;
                }

                int codigoFamilia = Convert.ToInt32(cmbFamilia.SelectedValue);
                string respuesta = NSubFamilia.Guardar(this.EstadoGuardar, 0, codigoFamilia, txtDescripcion.Text.Trim());

                if (respuesta == "OK")
                {
                    MensajeOK("La subfamilia se creó correctamente.");
                    this.Listar("%");
                    tabPrincipal.SelectedIndex = 0;
                }
                else
                {
                    MensajeError(respuesta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Actualizar()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MensajeError("Debe ingresar el nombre de la subfamilia.");
                    return;
                }
                if (cmbFamilia.SelectedIndex < 0)
                {
                    MensajeError("Debe seleccionar una familia.");
                    return;
                }

                int codigoFamilia = Convert.ToInt32(cmbFamilia.SelectedValue);
                string respuesta = NSubFamilia.Guardar(this.EstadoGuardar, 0, codigoFamilia, txtDescripcion.Text.Trim());

                if (respuesta == "OK")
                {
                    MensajeOK("La subfamilia se actualizó correctamente.");
                    this.Listar("%");
                    tabPrincipal.SelectedIndex = 0;
                }
                else
                {
                    MensajeError(respuesta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Eliminar()
        {
            if (dgvListado.CurrentRow == null)
            {
                MensajeError("Debes seleccionar una subfamilia para eliminar.");
                return;
            }

            if (MessageBox.Show("¿Está seguro de que desea eliminar la subfamilia?", "Sistema de Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int codigoAEliminar = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_sf"].Value);
                    string respuesta = NSubFamilia.Eliminar(codigoAEliminar);

                    if (respuesta == "OK")
                    {
                        MensajeOK("La subfamilia fue eliminada correctamente.");
                        this.Listar("%");
                    }
                    else
                    {
                        MensajeError(respuesta);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        #endregion

        #region "Eventos de Controles"

        private void FrmSubFamilia_Load(object sender, EventArgs e)
        {
            this.ListarFamilias();
            this.Listar("%");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar(txtBuscar.Text.Trim());
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.EstadoGuardar = 1;
            this.EstadoControles(true);
            this.LimpiarControles();
            this.EstadoBotones(false);
            this.BotonesProcesos(true);
            tabPrincipal.SelectedIndex = 1;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvListado.CurrentRow != null)
            {
                this.EstadoGuardar = 2;
                this.SeleccionarItem();
                this.EstadoBotones(false);
                this.BotonesProcesos(true);
                this.EstadoControles(true);
                tabPrincipal.SelectedIndex = 1;
            }
            else
            {
                MensajeError("Debe seleccionar una subfamilia para actualizar.");
            }
        }

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                this.EstadoGuardar = 2;
                this.SeleccionarItem();
                this.EstadoBotones(false);
                this.BotonesProcesos(true);
                this.EstadoControles(true);
                tabPrincipal.SelectedIndex = 1;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (this.EstadoGuardar == 1)
            {
                this.Guardar();
            }
            else
            {
                this.Actualizar();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            this.Eliminar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.LimpiarControles();
            this.EstadoControles(false);
            this.EstadoBotones(true);
            this.BotonesProcesos(false);
            tabPrincipal.SelectedIndex = 0;
        }

        private void btnRetornar_Click(object sender, EventArgs e)
        {
            tabPrincipal.SelectedIndex = 0;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}