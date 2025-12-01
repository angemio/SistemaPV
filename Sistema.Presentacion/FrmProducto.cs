using Sistema.Entidad;
using Sistema.Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmProducto : Form
    {
        public FrmProducto()
        {
            InitializeComponent();
        }

        #region " Mis variables"
        int codigo = 0;
        int estadoGuardar = 0;
        DataTable detalle = new DataTable();

        #endregion

        #region "Mis metodos"
        private void MensajeOK(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void MensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void LimpiarTexto()
        {
            txtDescripcion.Clear();
            txtPrecio.Text = "0.00";
        }

        private void EstadoBotones(bool estado)
        {
            btnGuardar.Enabled = estado;
            btnCancelar.Enabled = estado;
            btnNuevo.Enabled = estado;
            btnActualizar.Enabled = estado;
            btnEliminar.Enabled = estado;

            tabPrincipal.SelectedIndex = estado ? 0 : 1;
            if (!estado) txtDescripcion.Focus();
        }

        private void EstadoTexto(bool estado)
        {
            txtDescripcion.ReadOnly = estado;
        }

        private void BotonesProcesos(bool estado)
        {
            btnCancelar.Visible = estado;
            btnGuardar.Visible = estado;
            btnRetornar.Visible = estado;
        }

        private void FormatoGrid()
        {
            dgvListado.Columns[0].Width = 120;
            dgvListado.Columns[0].HeaderText = "CÓDIGO PRODUCTO";
            dgvListado.Columns[1].Width = 200;
            dgvListado.Columns[1].HeaderText = "PRODUCTO";
            dgvListado.Columns[2].Width = 200;
            dgvListado.Columns[2].HeaderText = "MARCA";
            dgvListado.Columns[3].Width = 200;
            dgvListado.Columns[3].HeaderText = "SUB FAMILIA";
            dgvListado.Columns[4].Width = 240;
            dgvListado.Columns[4].HeaderText = "PRECIO UNITARIO";
            dgvListado.Columns[5].Width = 200;
            dgvListado.Columns[5].HeaderText = "AREA DESPACHO";
            dgvListado.Columns[6].Width = 300;
            dgvListado.Columns[6].HeaderText = "OBSERVACION";
            dgvListado.Columns[7].Visible = false;
            dgvListado.Columns[8].Visible = false;
            dgvListado.Columns[9].Visible = false;
            dgvListado.Columns[10].Visible = false;
        }

        // cargar los comboboxes

        private void CargarComboBox()
        {

            cmbMarca.DataSource = NMarca.Listar("");
            cmbMarca.ValueMember = "codigo_ma";
            cmbMarca.DisplayMember = "descripcion_ma";

            cmbUnidadMedida.DataSource = NUnidadMedida.Listar("");
            cmbUnidadMedida.ValueMember = "codigo_um";
            cmbUnidadMedida.DisplayMember = "descripcion_um";

            cmbSubFamilia.DataSource = NSubFamilia.Listar("");
            cmbSubFamilia.ValueMember = "codigo_sf";
            cmbSubFamilia.DisplayMember = "descripcion_sf";

            cmbAreaDespacho.DataSource = NAreaDespacho.Listar("");
            cmbAreaDespacho.ValueMember = "codigo_ad";
            cmbAreaDespacho.DisplayMember = "descripcion_ad";
        }

        private void Listar(string valor)
        {
            try
            {
                dgvListado.DataSource = NProducto.Listar(valor);
                this.FormatoGrid();
                lblTotal.Text = "Total de registros: " + dgvListado.Rows.Count.ToString();
                lblTotal.TextAlign = ContentAlignment.MiddleRight;

                this.LimpiarTexto();
                this.EstadoBotones(true);
                this.EstadoTexto(false);
                this.BotonesProcesos(false);

            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void Buscar()
        {
            this.Listar(txtBuscar.Text.Trim());
        }

        private void SeleccionarItem()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(dgvListado.CurrentRow.Cells["codigo_pr"].Value)))
            {
                codigo = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_pr"].Value);
                txtDescripcion.Text = dgvListado.CurrentRow.Cells["descripcion_sf"].Value.ToString();
                cmbMarca.SelectedValue = Convert.ToString(dgvListado.CurrentRow.Cells["codigo_ma"].Value);
                cmbUnidadMedida.SelectedValue = Convert.ToString(dgvListado.CurrentRow.Cells["codigo_um"].Value);
                cmbSubFamilia.SelectedValue = Convert.ToString(dgvListado.CurrentRow.Cells["codigo_sf"].Value);
                cmbAreaDespacho.SelectedValue = Convert.ToString(dgvListado.CurrentRow.Cells["codigo_ad"].Value);
                txtPrecio.Text = dgvListado.CurrentRow.Cells["precio_unitario"].Value.ToString();
                txtObservaciones.Text = dgvListado.CurrentRow.Cells["observacion"].Value.ToString();

                //mostrar imagen del producto
                MostrarImagen(codigo);
                //mostrar los puntos de venta
                ListarPuntosVenta(estadoGuardar, codigo);
            }
            else
            {
                MensajeError("Debes seleccionar un registro.");
            }

        }

        // mostrar la imagen de un producto

        private void MostrarImagen(int id)
        {
            var imagen = NProducto.MostrarImagen(id);
            MemoryStream memoryStream = new MemoryStream(imagen);
            pictureBoxImagenProducto.Image = System.Drawing.Bitmap.FromStream(memoryStream);
        }

        // mostrar la imagen por defecto

        private void MostrarImagenDefecto()
        {
            var imagen = NProducto.MostrarImagenDefecto();
            MemoryStream memoryStream = new MemoryStream(imagen);
            pictureBoxImagenProducto.Image = System.Drawing.Bitmap.FromStream(memoryStream);
        }

        // metodo para crear la estructura de la tabla en memoria para los puntos de venta

        private void CrearTabla()
        {
            detalle = new DataTable("Detalle");
            detalle.Columns.Add("descripcion_pv", Type.GetType("System.String"));
            detalle.Columns.Add("ok", Type.GetType("System.Boolean"));
            detalle.Columns.Add("codigo_pv", Type.GetType("System.Int32"));

            dgvPuntosVenta.DataSource = detalle;

            //formato a este DataGridView
            dgvPuntosVenta.Columns[0].Width = 200;
            dgvPuntosVenta.Columns[0].HeaderText = "PUNTO DE VENTA";
            dgvPuntosVenta.Columns[1].Width = 100;
            dgvPuntosVenta.Columns[1].HeaderText = "DISPONIBLE";
            dgvPuntosVenta.Columns[1].ReadOnly = true;
            dgvPuntosVenta.Columns[2].Visible = false;

        }

        // metodo para llenar una fila en la tabla en memoria para los puntos de venta

        private void AgregarPuntoventa(string descripcion, bool ok, int codigo)
        {
            DataRow fila = detalle.NewRow();
            fila["descripcion_pv"] = descripcion;
            fila["ok"] = ok;
            fila["codigo_pv"] = codigo;
            detalle.Rows.Add(fila);
        }


        // metodo para llenar el DataGridView con la tabla en memoria para los puntos de venta

        private void ListarPuntosVenta(int opcion, int codigo)
        {
            try
            {
                DataTable tabla = new DataTable();
                tabla = NProducto.ListarPuntosVenta(opcion, codigo);
                detalle.Clear();

                for (int i = 0; i < tabla.Rows.Count; i++)
                {
                    AgregarPuntoventa(Convert.ToString(tabla.Rows[i][0]), Convert.ToBoolean(tabla.Rows[i][1]), Convert.ToInt32(tabla.Rows[i][2]));
                }
                dgvPuntosVenta.DataSource = detalle;

                if (opcion >= 1)
                {
                    dgvPuntosVenta.Columns["ok"].ReadOnly = false;
                }
                else
                {
                    dgvPuntosVenta.Columns["ok"].ReadOnly = true;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void Guardar()
        {
            string respuesta = "";
            try
            {
                if (txtDescripcion.Text == string.Empty
                    || cmbSubFamilia.Text == string.Empty
                    || cmbMarca.Text == string.Empty
                    || cmbAreaDespacho.Text == string.Empty
                    || cmbUnidadMedida.Text == string.Empty
                    || txtPrecio.Text == string.Empty)
                {
                    this.MensajeError("Debe completar todos los campos.");
                    return;
                }
                else
                {
                    if (NProducto.Existe(txtDescripcion.Text.Trim()) == "1")
                    {
                        MensajeError("El producto ya existe. Si se ha eliminado previamente, contactar al Admin.");
                        return;
                    }

                    Producto producto = new Producto();
                    producto.Codigo = codigo;
                    producto.Descripcion = txtDescripcion.Text;
                    producto.CodigoMarca = Convert.ToInt32(cmbMarca.SelectedValue);
                    producto.CodigoUnidadMedida = Convert.ToInt32(cmbUnidadMedida.SelectedValue);
                    producto.CodigoSubFamilia = Convert.ToInt32(cmbSubFamilia.SelectedValue);
                    producto.CodigoAreaDespacho = Convert.ToInt32(cmbAreaDespacho.SelectedValue);
                    producto.PrecioUnitario = Convert.ToDecimal(txtPrecio.Text.Trim());
                    producto.Observacion = txtObservaciones.Text.Trim();

                    // imagen del producto
                    MemoryStream ms = new MemoryStream();
                    pictureBoxImagenProducto.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    producto.Imagen = ms.GetBuffer();

                    respuesta = NProducto.Guardar(estadoGuardar, producto, detalle);
                    if (respuesta == "OK")
                    {
                        this.MensajeOK("El registro se inserto correctamente");
                        this.Listar("%");
                        this.estadoGuardar = 0;
                        tabPrincipal.SelectedIndex = 0;
                    }
                    else
                    {
                        this.MensajeError(respuesta);
                    }
                }
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message + ex.StackTrace);
            }
        }

        private void Actualizar()
        {
            string respuesta = "";
            try
            {
                if (txtDescripcion.Text == string.Empty
                    || cmbSubFamilia.Text == string.Empty
                    || cmbMarca.Text == string.Empty
                    || cmbAreaDespacho.Text == string.Empty
                    || cmbUnidadMedida.Text == string.Empty
                    || txtPrecio.Text == string.Empty)
                {
                    this.MensajeError("Debe completar todos los campos.");
                    return;
                }
                else
                {

                    Producto producto = new Producto();
                    producto.Codigo = codigo;
                    producto.Descripcion = txtDescripcion.Text;
                    producto.CodigoMarca = Convert.ToInt32(cmbMarca.SelectedValue);
                    producto.CodigoUnidadMedida = Convert.ToInt32(cmbUnidadMedida.SelectedValue);
                    producto.CodigoSubFamilia = Convert.ToInt32(cmbSubFamilia.SelectedValue);
                    producto.CodigoAreaDespacho = Convert.ToInt32(cmbAreaDespacho.SelectedValue);
                    producto.PrecioUnitario = Convert.ToDecimal(txtPrecio.Text.Trim());
                    producto.Observacion = txtObservaciones.Text.Trim();

                    // imagen del producto
                    MemoryStream ms = new MemoryStream();
                    pictureBoxImagenProducto.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    producto.Imagen = ms.GetBuffer();

                    respuesta = NProducto.Guardar(estadoGuardar, producto, detalle);
                    if (respuesta == "OK")
                    {
                        this.MensajeOK("El registro se actualizo correctamente");
                        this.Listar("%");
                        this.estadoGuardar = 0;
                        tabPrincipal.SelectedIndex = 0;
                    }
                    else
                    {
                        this.MensajeError(respuesta);
                    }
                }
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message + ex.StackTrace);
            }
        }

        private void Eliminar()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(dgvListado.CurrentRow.Cells["codigo_pr"].Value)))
            {
                if (MessageBox.Show("Seguro que desea eliminar este registro?", "Eliminar Punto de Venta", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    int codigo = Convert.ToInt32(dgvListado.CurrentRow.Cells["codigo_pr"].Value);
                    string Respuesta = NProducto.Eliminar(codigo);
                    if (Respuesta == "OK")
                    {
                        this.MensajeOK("Se elimino el registro correctamente");
                    }
                    this.Listar("%");

                }
            }
            else
            {
                this.MensajeError("Debe seleccionar un registro");
            }
        }
        #endregion

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            estadoGuardar = 1; // insertar un nuevo registro
            LimpiarTexto();
            EstadoBotones(true);
            BotonesProcesos(true);
            EstadoTexto(false);
            ListarPuntosVenta(estadoGuardar, codigo);
            MostrarImagenDefecto();
            tabPrincipal.SelectedIndex = 1;
            txtDescripcion.Focus();
        }

        private void FrmProducto_Load(object sender, EventArgs e)
        {
            this.Listar("%");
            this.CargarComboBox();
            this.CrearTabla();
            dgvPuntosVenta.ReadOnly = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (estadoGuardar == 1)
            {
                this.Guardar();
            }
            else 
            {
                this.Actualizar();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvListado.Rows.Count > 0)
            {
                this.SeleccionarItem();
                this.EstadoBotones(true);
                this.BotonesProcesos(true);
                this.EstadoTexto(false);
                tabPrincipal.SelectedIndex = 1;
            }
        }

        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog foto = new OpenFileDialog();
            foto.Filter = "Image files(*.jpg, *.png, *.jpeg, *.webp) | *.jpg;*.jpeg;*.png;*.webp";
            if(foto.ShowDialog() == DialogResult.OK)
            {
                pictureBoxImagenProducto.Image = Image.FromFile(foto.FileName);
            }
        }

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.SeleccionarItem();
            this.EstadoBotones(true);
            this.BotonesProcesos(true);
            this.EstadoTexto(false);
            tabPrincipal.SelectedIndex = 1;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            this.Eliminar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Listar(txtBuscar.Text);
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
            this.LimpiarTexto();
            EstadoBotones(false);
            BotonesProcesos(false);
            EstadoTexto(true);
            tabPrincipal.SelectedIndex = 0;
        }
    }
}   