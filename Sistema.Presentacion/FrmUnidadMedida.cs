using System;
using System.Windows.Forms;
using Sistema.Negocios;

namespace Sistema.Presentacion
{
    public partial class FrmUnidadMedida : Form
    {
        public FrmUnidadMedida()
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

        private void LimpiarDescripcion()
        {
            txtDescripcion.Clear();
            txtDescripcion.Focus();
        }

        private void EstadoDescripcion(bool estado)
        {
            txtDescripcion.Enabled = estado;
        }

        private void Formato()
        {
            dgvListado.Columns["codigo_um"].HeaderText = "CÓDIGO";
            dgvListado.Columns["descripcion_um"].HeaderText = "UNIDAD DE MEDIDA";
            dgvListado.Columns["codigo_um"].Width = 250;
            dgvListado.Columns["descripcion_um"].Width = 390;
        }

        private void Listar(string valor)
        {
            try
            {
                dgvListado.DataSource = NUnidadMedida.Listar(valor);
                this.Formato();
                this.LimpiarDescripcion();
                this.EstadoDescripcion(false);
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
                dgvListado.DataSource = NUnidadMedida.Listar(valor);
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

            codigo = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_um"].Value);
            txtDescripcion.Text = Convert.ToString(dgvListado.CurrentRow.Cells["descripcion_um"].Value);
        }

        private void Guardar()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MensajeError("Debe ingresar la descripción de la unidad de medida.");
                    return;
                }

                if (NUnidadMedida.Existe(txtDescripcion.Text.Trim()) == "1")
                {
                    MensajeError("Ya existe una unidad de medida con esa descripción.");
                    return;
                }

                string respuesta = NUnidadMedida.Guardar(this.EstadoGuardar, 0, txtDescripcion.Text.Trim());

                if (respuesta == "OK")
                {
                    MensajeOK("La unidad de medida se creó correctamente.");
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
                    MensajeError("Debe ingresar la descripción de la unidad de medida.");
                    return;
                }

                string respuesta = NUnidadMedida.Guardar(this.EstadoGuardar, this.codigo, txtDescripcion.Text.Trim());

                if (respuesta == "OK")
                {
                    MensajeOK("La unidad de medida se actualizó correctamente.");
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
                MensajeError("Debes seleccionar una unidad de medida para eliminar.");
                return;
            }

            if (MessageBox.Show("¿Está seguro de que desea eliminar la unidad de medida?", "Sistema de Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int codigoAEliminar = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_um"].Value);
                    string respuesta = NUnidadMedida.Eliminar(codigoAEliminar);

                    if (respuesta == "OK")
                    {
                        MensajeOK("La unidad de medida fue eliminada correctamente.");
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

        private void FrmUnidadMedida_Load(object sender, EventArgs e)
        {
            this.Listar("%");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar(txtBuscar.Text.Trim());
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.EstadoGuardar = 1;
            this.EstadoDescripcion(true);
            this.LimpiarDescripcion();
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
                this.EstadoDescripcion(true);
                tabPrincipal.SelectedIndex = 1;
            }
            else
            {
                MensajeError("Debe seleccionar una unidad para actualizar.");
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
                this.EstadoDescripcion(true);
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
            this.LimpiarDescripcion();
            this.EstadoDescripcion(false);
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