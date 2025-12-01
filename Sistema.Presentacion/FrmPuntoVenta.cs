using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema.Negocios;

namespace Sistema.Presentacion
{
    public partial class FrmPuntoVenta : Form
    {
        public FrmPuntoVenta()
        {
            InitializeComponent();
        }
        #region "Mis variables"

        int codigo = 0;

        public int EstadoGuardar { get; set; }

        #endregion

        #region "Mis Metodos"

        // metodo para almacenar los datos de un registro seleccionado
        private void SeleccionarItem()
        {

            // validamos que el usuario haya seleccionado un registro
            if (!string.IsNullOrEmpty(Convert.ToString(dgvListado.CurrentRow.Cells["codigo_pv"].Value)))
            {
                codigo = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_pv"].Value);
                txtDescripcion.Text = Convert.ToString(dgvListado.CurrentRow.Cells["descripcion_pv"].Value);
            }
            else
            {
                MensajeError("Debe seleccionar un registro");
            }

        }

        private void MensajeOK(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema Punto de Venta", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void LimpiarDescripcion()
        {
            txtDescripcion.Text = ""; // Borra el contenido del TextBox
            txtDescripcion.Focus();   // Pone el cursor en el TextBox
        }

        private void EstadoDescripcion(bool estado)
        {
            txtDescripcion.Enabled = estado; // Habilita o deshabilita el TextBox
        }

        private void MensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema Punto de Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Formato()
        {
            dgvListado.Columns[0].Width = 250;
            dgvListado.Columns[0].HeaderText = "CODIGO PUNTO DE VENTA";
            dgvListado.Columns[1].Width = 390;
            dgvListado.Columns[1].HeaderText = "PUNTO DE VENTA";
        }



        //Listar los puntos de ventas
        private void Listar(string valor)
        {
            try
            {
                //Cargar el DgvListado con un DataTable
                dgvListado.DataSource = NPuntoVenta.Listar(valor);
                this.Formato();
                //resetear la interfaz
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
         private void Actualizar()
        {
            string respuesta = ""; //aqui almacenamos la respuesta enviada desde la capa de datos
            try
            {
                // verificamos si el usuario digito algo en txtDescripcion
                if (txtDescripcion.Text == "")
                {
                    this.MensajeError("Debe ingresar un nombre para el punto de venta");
                }
                else
                {
                    // investigamos si ya hay un punto de venta con ese nombre
                    if (NPuntoVenta.Existe(txtDescripcion.Text.Trim()) == "1")
                    {
                        MensajeError("Ya existe un Punto de Venta con ese nombre");
                    }
                    else
                    {
                        // insertamos el punto de venta
                        respuesta = NPuntoVenta.Guardar(EstadoGuardar, codigo, txtDescripcion.Text.Trim());
                        if (respuesta == "OK")
                        {
                            MensajeOK("El punto de venta se actualizo correctamente.");
                            // refrescar el DataGridView
                            this.Listar("%");
                            this.EstadoGuardar = 0;
                            tabPrincipal.SelectedIndex = 0; // que se mueva a la pestaña de consulta
                        }
                        else
                        {
                            MensajeError(respuesta);
                        }
                    }

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

        }

        // metodo para eliminar un punto de venta

        private void Eliminar()
        {
            try
            {
                if (!string.IsNullOrEmpty(Convert.ToString(dgvListado.CurrentRow.Cells["codigo_pv"].Value)))
                {
                    // preguntamos al usuario si esta seguro que desea eliminar
                    if (MessageBox.Show("Esta seguro que desea eliminar el Punto de Venta?", "Sistema de Punto de Venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // obtener el codigo del punto de venta de ese registro
                        codigo = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_pv"].Value);
                        // eliminamos el punto de venta
                        string respuesta = NPuntoVenta.Eliminar(codigo);
                        if (respuesta == "OK")
                        {
                            this.MensajeOK("El punto de venta fue eliminado correctamente.");
                            this.Listar("%"); // refresca el dgvListado
                        }
                        else
                        {
                            MensajeError(respuesta);
                        }

                    }

                }
                else
                {
                    MensajeError("Debes seleccionar un punto de venta.");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        
        #endregion

        private void Guardar()
        {
            string respuesta = ""; //aqui almacenamos la respuesta enviada desde la capa de datos
            try
            {
                // verificamos si el usuario digito algo en txtDescripcion
                if(txtDescripcion.Text == "")
                {
                    this.MensajeError("Debe ingresar un nombre para el punto de venta");
                }
                else
                {
                    // investigamos si ya hay un punto de venta con ese nombre
                    if (NPuntoVenta.Existe(txtDescripcion.Text.Trim()) == "1")
                    {
                        MensajeError("Ya existe un Punto de Venta con ese nombre");
                    }
                    else
                    {
                        // insertamos el punto de venta
                        respuesta = NPuntoVenta.Guardar(EstadoGuardar, codigo, txtDescripcion.Text.Trim());
                        if(respuesta == "OK")
                        {
                            MensajeOK("El punto de venta se creo correctamente.");
                            // refrescar el DataGridView
                            this.Listar("%");
                            this.EstadoGuardar = 0;
                            tabPrincipal.SelectedIndex = 0; // que se mueva a la pestaña de consulta
                        }
                        else
                        {
                            MensajeError(respuesta);
                        }
                    }

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }


        }
        private void FrmPuntoVenta_Load(object sender, EventArgs e)
        {
            this.Listar("%");
        }

        private void Buscar(string valor)
        {
            try
            {
                dgvListado.DataSource = NPuntoVenta.Listar(valor);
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
            btnRetornar.Enabled = estado;
            btnCancelar.Enabled = estado;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar(txtBuscar.Text.Trim());     
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.EstadoGuardar = 1; // inserta un nuevo punto de venta
            this.EstadoDescripcion(true); // habilita txtDescripcion
            this.LimpiarDescripcion();
            this.EstadoBotones(false); // deshabilita estos botones
            this.BotonesProcesos(true); 
            tabPrincipal.SelectedIndex = 1;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if(this.EstadoGuardar ==1)
            {
                this.Guardar(); // inserta un registro
            }
            else
            {
                this.Actualizar();  // actualiza un registro

            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            this.EstadoGuardar = 2; // actualizar un registro
            this.SeleccionarItem();
            this.EstadoBotones(false);
            this.BotonesProcesos(true);
            this.EstadoDescripcion(true);
            tabPrincipal.SelectedIndex = 1;
        }


        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.EstadoGuardar = 2; // actualizar un registro
            this.SeleccionarItem();
            this.EstadoBotones(false);
            this.BotonesProcesos(true);
            this.EstadoDescripcion(true);
            tabPrincipal.SelectedIndex = 1;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            this.Eliminar();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRetornar_Click(object sender, EventArgs e)
        {
            tabPrincipal.SelectedIndex = 0;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.LimpiarDescripcion();
            this.EstadoDescripcion(false);
            this.EstadoBotones(true);
            this.BotonesProcesos(false);
            tabPrincipal.SelectedIndex = 0;

        }

        private void txtDescripcion_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
