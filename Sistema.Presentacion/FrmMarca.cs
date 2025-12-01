using System;
using System.Windows.Forms;
using Sistema.Negocios;

namespace Sistema.Presentacion
{
    public partial class FrmMarca : Form
    {
        public FrmMarca()
        {
            InitializeComponent();
        }

        #region "Mis variables"

        int codigo = 0;
        public int EstadoGuardar { get; set; } // 1 = Nuevo, 2 = Actualizar

        #endregion

        #region "Mis Metodos"

        // Muestra un mensaje de confirmación
        private void MensajeOK(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Muestra un mensaje de error
        private void MensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Limpia el campo de texto de descripción
        private void LimpiarDescripcion()
        {
            txtDescripcion.Text = "";
            txtDescripcion.Focus();
        }

        // Habilita o deshabilita el campo de descripción
        private void EstadoDescripcion(bool estado)
        {
            txtDescripcion.Enabled = estado;
        }

        // Da formato a las columnas del DataGridView
        private void Formato()
        {
            dgvListado.Columns["codigo_ma"].Width = 250;
            dgvListado.Columns["codigo_ma"].HeaderText = "CÓDIGO MARCA";
            dgvListado.Columns["descripcion_ma"].Width = 390;
            dgvListado.Columns["descripcion_ma"].HeaderText = "MARCA";
        }

        // Carga los datos en el DataGridView y reinicia la interfaz
        private void Listar(string valor)
        {
            try
            {
                dgvListado.DataSource = NMarca.Listar(valor);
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

        // Busca registros que coincidan con el valor
        private void Buscar(string valor)
        {
            try
            {
                dgvListado.DataSource = NMarca.Listar(valor);
                this.Formato();
                lblTotal.Text = "Total de registros: " + dgvListado.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Habilita/deshabilita los botones principales
        private void EstadoBotones(bool estado)
        {
            btnNuevo.Enabled = estado;
            btnActualizar.Enabled = estado;
            btnEliminar.Enabled = estado;
            btnReporte.Enabled = estado; // Asumiendo que tienes este botón
        }

        // Habilita/deshabilita los botones del proceso de guardado
        private void BotonesProcesos(bool estado)
        {
            btnGuardar.Enabled = estado;
            btnCancelar.Enabled = estado;
            
        }

        // Carga los datos de la fila seleccionada en los controles
        private void SeleccionarItem()
        {
            if (dgvListado.CurrentRow == null || string.IsNullOrEmpty(Convert.ToString(dgvListado.CurrentRow.Cells["codigo_ma"].Value)))
            {
                MensajeError("Debes seleccionar un registro.");
                return;
            }

            codigo = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_ma"].Value);
            txtDescripcion.Text = Convert.ToString(dgvListado.CurrentRow.Cells["descripcion_ma"].Value);
        }

        // Lógica para guardar un nuevo registro
        private void Guardar()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MensajeError("Debe ingresar el nombre de la marca.");
                    return;
                }

                // Validamos si ya existe una marca con esa descripción
                if (NMarca.Existe(txtDescripcion.Text.Trim()) == "1") // Usando "1" para consistencia
                {
                    MensajeError("Ya existe una marca con ese nombre.");
                    return;
                }

                string respuesta = NMarca.Guardar(this.EstadoGuardar, 0, txtDescripcion.Text.Trim());

                if (respuesta == "OK")
                {
                    MensajeOK("La marca se creó correctamente.");
                    this.Listar("%"); // Usando "%" para listar todo, como en el original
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

        // Lógica para actualizar un registro existente
        private void Actualizar()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MensajeError("Debe ingresar el nombre de la marca.");
                    return;
                }

                string respuesta = NMarca.Guardar(this.EstadoGuardar, this.codigo, txtDescripcion.Text.Trim());

                if (respuesta == "OK")
                {
                    MensajeOK("La marca se actualizó correctamente.");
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

        // Lógica para eliminar un registro
        private void Eliminar()
        {
            if (dgvListado.CurrentRow == null)
            {
                MensajeError("Debes seleccionar una marca para eliminar.");
                return;
            }

            if (MessageBox.Show("¿Está seguro de que desea eliminar la marca?", "Sistema de Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int codigoAEliminar = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_ma"].Value);
                    string respuesta = NMarca.Eliminar(codigoAEliminar);

                    if (respuesta == "OK")
                    {
                        MensajeOK("La marca fue eliminada correctamente.");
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

        private void FrmMarca_Load(object sender, EventArgs e)
        {
            this.Listar("%");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar(txtBuscar.Text.Trim());
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.EstadoGuardar = 1; // Nuevo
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
                this.EstadoGuardar = 2; // Actualizar
                this.SeleccionarItem();
                this.EstadoBotones(false);
                this.BotonesProcesos(true);
                this.EstadoDescripcion(true);
                tabPrincipal.SelectedIndex = 1;
            }
            else
            {
                MensajeError("Debe seleccionar una marca para actualizar.");
            }
        }

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Asegurarse de que no sea el encabezado
            {
                this.EstadoGuardar = 2; // Actualizar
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
            // Opcional: podrías resetear el estado si es necesario
            // this.btnCancelar_Click(sender, e);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}