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
    public partial class FrmRegistroPedidos : Form
    {
        public FrmRegistroPedidos()
        {
            InitializeComponent();
        }

        public int CodigoMesa { get; set; }

        public string DescripcionMesa { get; set; }

        public Image EstadoMesa { get; set; }

        public int CodigoPuntoVenta { get; set; }

        public string DescripcionPuntoVenta { get; set; }

        public int Codigousuario { get; set; }

        public int CodigoTurno { get; set; }
        #region 'Mis Metodos'

        // cargar los puntos de venta disponibles

        private void CargarPuntosVenta()
        {
            cmbPuntosVenta.DataSource = NPuntoVenta.Listar("%");
            cmbPuntosVenta.ValueMember = "codigo_pv";
            cmbPuntosVenta.DisplayMember = "descripcion_pv"; 
        }
        // metodo para mostrar el estado de un punto de venta
        private void EstadoTurnoPuntoVenta(int codigo)
        {
            DataTable tabla = NRegistroPedidos.EstadoTurnoPuntoVenta(codigo);
            if(tabla.Rows.Count > 0)
            {
                txtFechaTrabajo.Text = Convert.ToString(tabla.Rows[0][0]);
                txtEstado.Text = Convert.ToString(tabla.Rows[0][4]);
                txtTurno.Text = Convert.ToString(tabla.Rows[0][2]);
                CodigoTurno = Convert.ToInt32(tabla.Rows[0][1]);

                if (txtEstado.Text == "Cerrado")
                {
                    lblMensaje.Visible = true;
                }
                else
                {
                    lblMensaje.Visible = false;
                }
            }
            else
            {
                txtFechaTrabajo.Text = "Ninguno";
                txtEstado.Text = "Ninguno";
                txtTurno.Text = "Ninguno";
            }
        }

        private void LlenarPuntoVenta(FlowLayoutPanel contenedor)
        {
            if(txtEstado.Text == "Abierto")
            {

                contenedor.Controls.Clear();
              
                byte[] imagen1 = new byte[0];
                imagen1 = NRegistroPedidos.ImagenEstadoMesa(1);
                MemoryStream memoryStream1 = new MemoryStream(imagen1); // imagen de mesa disponible

                byte[] imagen2 = new byte[0];
                imagen2 = NRegistroPedidos.ImagenEstadoMesa(0);
                MemoryStream memoryStream2 = new MemoryStream(imagen2); // imagen de mesa no disponible

                // traemos todas las mesas asignadas al punto de venta
                DataTable tabla = new DataTable();
                tabla = NRegistroPedidos.MostrarMesas(Convert.ToInt32(cmbPuntosVenta.SelectedValue));

                // determinar si la mesa esta disponible
                for (int fila = 0; fila < tabla.Rows.Count; fila++)
                {
                    CodigoMesa = Convert.ToInt32(tabla.Rows[fila][0]);
                    DescripcionMesa = Convert.ToString(tabla.Rows[fila][1]);

                    if (tabla.Rows[fila][2] != DBNull.Value && Convert.ToInt32(tabla.Rows[fila][2]) == 1)
                    {
                       
                        memoryStream1.Seek(0, SeekOrigin.Begin);
                        EstadoMesa = Image.FromStream(memoryStream1);
                    }
                    else
                    {
                        memoryStream2.Seek(0, SeekOrigin.Begin);
                        EstadoMesa = Image.FromStream(memoryStream2);
                    }

                    CodigoPuntoVenta = Convert.ToInt32(tabla.Rows[fila][3]);
                    DescripcionPuntoVenta = Convert.ToString(tabla.Rows[fila][4]);
                    Codigousuario = 1; // temporal

                    // creamos la mesa
                    Controles.MiMesa miMesa = new Controles.MiMesa();

                    miMesa.Codigo = CodigoMesa; 
                    miMesa.Descripcion = DescripcionMesa;
                    miMesa.Disponible = EstadoMesa;
                    miMesa.CodigoPV = CodigoPuntoVenta;
                    miMesa.DescripcionPV = DescripcionPuntoVenta;
                    miMesa.CodigoUsuario = Codigousuario;
                    miMesa.CodigoTurno = CodigoTurno;

                    // añadir la mesa al panel
                    contenedor.Controls.Add(miMesa);
                }
            

        }
            else
            {
                // si el turno no esta abierto, limpia todas las mesas
                contenedor.Controls.Clear();
            }
        }

        #endregion

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.CargarPuntosVenta();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmRegistroPedidos_Load(object sender, EventArgs e)
        {
            lblMensaje.Text = "El punto de venta se encuentra cerrado. Contactar al administrador";
        }

        private void cmbPuntosVenta_SelectionChangeCommitted(object sender, EventArgs e)
        {
            this.EstadoTurnoPuntoVenta(Convert.ToInt32(cmbPuntosVenta.SelectedValue));
            this.LlenarPuntoVenta(flowLayoutPanel2);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbPuntosVenta.SelectedValue) > 0)
            {
                this.EstadoTurnoPuntoVenta(Convert.ToInt32(cmbPuntosVenta.SelectedValue));
            }
        }
    }
}
