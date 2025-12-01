using System;
using System.Data;
using System.Windows.Forms;
using Sistema.Negocios;

namespace Sistema.Presentacion
{

    using System;
    using System.Windows.Forms;

    public partial class FrmMesa : Form
    {
        public FrmMesa()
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
            cmbPuntoVenta.SelectedIndex = -1;
            txtDescripcion.Focus();
        }

        private void EstadoControles(bool estado)
        {
            txtDescripcion.Enabled = estado;
            cmbPuntoVenta.Enabled = estado;
        }

        private void Formato()
        {
            dgvListado.Columns["codigo_me"].HeaderText = "CÓDIGO";
            dgvListado.Columns["descripcion_me"].HeaderText = "MESA";
            dgvListado.Columns["descripcion_pv"].HeaderText = "PUNTO DE VENTA";
            dgvListado.Columns["codigo_pv"].Visible = false;
        }

        private void ListarPuntosVenta()
        {
            try
            {
                cmbPuntoVenta.DataSource = NPuntoVenta.Listar("%");
                cmbPuntoVenta.ValueMember = "codigo_pv";
                cmbPuntoVenta.DisplayMember = "descripcion_pv";
                cmbPuntoVenta.SelectedIndex = -1;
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
                dgvListado.DataSource = NMesa.Listar(valor);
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
                dgvListado.DataSource = NMesa.Listar(valor);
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

            codigo = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_me"].Value);
            txtDescripcion.Text = Convert.ToString(dgvListado.CurrentRow.Cells["descripcion_me"].Value);
            cmbPuntoVenta.SelectedValue = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_pv"].Value);
        }

        private void Guardar()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MensajeError("Debe ingresar el nombre de la mesa.");
                    return;
                }
                if (cmbPuntoVenta.SelectedIndex < 0)
                {
                    MensajeError("Debe seleccionar un punto de venta.");
                    return;
                }

                int codigoPV = Convert.ToInt32(cmbPuntoVenta.SelectedValue);
                string respuesta = NMesa.Guardar(this.EstadoGuardar, 0, codigoPV, txtDescripcion.Text.Trim());

                if (respuesta == "OK")
                {
                    MensajeOK("La mesa se creó correctamente.");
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
                    MensajeError("Debe ingresar el nombre de la mesa.");
                    return;
                }
                if (cmbPuntoVenta.SelectedIndex < 0)
                {
                    MensajeError("Debe seleccionar un punto de venta.");
                    return;
                }

                int codigoPV = Convert.ToInt32(cmbPuntoVenta.SelectedValue);
                string respuesta = NMesa.Guardar(this.EstadoGuardar, this.codigo, codigoPV, txtDescripcion.Text.Trim());

                if (respuesta == "OK")
                {
                    MensajeOK("La mesa se actualizó correctamente.");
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
                MensajeError("Debes seleccionar una mesa para eliminar.");
                return;
            }

            if (MessageBox.Show("¿Está seguro de que desea eliminar la mesa?", "Sistema de Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int codigoAEliminar = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_me"].Value);
                    string respuesta = NMesa.Eliminar(codigoAEliminar);

                    if (respuesta == "OK")
                    {
                        MensajeOK("La mesa fue eliminada correctamente.");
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

        private void FrmMesa_Load(object sender, EventArgs e)
        {
            this.ListarPuntosVenta();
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
                MensajeError("Debe seleccionar una mesa para actualizar.");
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