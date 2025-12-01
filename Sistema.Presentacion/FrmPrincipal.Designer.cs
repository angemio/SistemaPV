namespace Sistema.Presentacion
{
    partial class FrmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.panelMenu = new System.Windows.Forms.Panel();
            this.panelDatosMaestros = new System.Windows.Forms.Panel();
            this.btnMesas = new System.Windows.Forms.Button();
            this.btnAreaDespacho = new System.Windows.Forms.Button();
            this.btnPuntoVenta = new System.Windows.Forms.Button();
            this.btnFamilias = new System.Windows.Forms.Button();
            this.btnSubFamilia = new System.Windows.Forms.Button();
            this.btnUnidadesMedida = new System.Windows.Forms.Button();
            this.btnMarcas = new System.Windows.Forms.Button();
            this.btnProductos = new System.Windows.Forms.Button();
            this.btnDatosMaestros = new System.Windows.Forms.Button();
            this.panelReportes = new System.Windows.Forms.Panel();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.panelProcesos = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnRegistrarPedidos = new System.Windows.Forms.Button();
            this.btnProcesos = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelSuperior = new System.Windows.Forms.Panel();
            this.lblModuloActual = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelInferior = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblHora = new System.Windows.Forms.Label();
            this.panelPrincipal = new System.Windows.Forms.Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.menuStrip.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.panelDatosMaestros.SuspendLayout();
            this.panelReportes.SuspendLayout();
            this.panelProcesos.SuspendLayout();
            this.panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelSuperior.SuspendLayout();
            this.panelInferior.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salirToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(9, 3, 0, 3);
            this.menuStrip.Size = new System.Drawing.Size(1500, 30);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.AutoToolTip = true;
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(52, 24);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.ToolTipText = "Salir del sistema.";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // panelMenu
            // 
            this.panelMenu.AutoScroll = true;
            this.panelMenu.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panelMenu.Controls.Add(this.panelDatosMaestros);
            this.panelMenu.Controls.Add(this.btnDatosMaestros);
            this.panelMenu.Controls.Add(this.panelReportes);
            this.panelMenu.Controls.Add(this.btnReportes);
            this.panelMenu.Controls.Add(this.panelProcesos);
            this.panelMenu.Controls.Add(this.btnProcesos);
            this.panelMenu.Controls.Add(this.btnDashboard);
            this.panelMenu.Controls.Add(this.panelLogo);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 30);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(296, 701);
            this.panelMenu.TabIndex = 4;
            // 
            // panelDatosMaestros
            // 
            this.panelDatosMaestros.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panelDatosMaestros.Controls.Add(this.btnMesas);
            this.panelDatosMaestros.Controls.Add(this.btnAreaDespacho);
            this.panelDatosMaestros.Controls.Add(this.btnPuntoVenta);
            this.panelDatosMaestros.Controls.Add(this.btnFamilias);
            this.panelDatosMaestros.Controls.Add(this.btnSubFamilia);
            this.panelDatosMaestros.Controls.Add(this.btnUnidadesMedida);
            this.panelDatosMaestros.Controls.Add(this.btnMarcas);
            this.panelDatosMaestros.Controls.Add(this.btnProductos);
            this.panelDatosMaestros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDatosMaestros.Location = new System.Drawing.Point(0, 528);
            this.panelDatosMaestros.Name = "panelDatosMaestros";
            this.panelDatosMaestros.Size = new System.Drawing.Size(275, 285);
            this.panelDatosMaestros.TabIndex = 10;
            // 
            // btnMesas
            // 
            this.btnMesas.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnMesas.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMesas.FlatAppearance.BorderSize = 0;
            this.btnMesas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMesas.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMesas.ForeColor = System.Drawing.Color.Navy;
            this.btnMesas.Location = new System.Drawing.Point(0, 250);
            this.btnMesas.Name = "btnMesas";
            this.btnMesas.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnMesas.Size = new System.Drawing.Size(275, 34);
            this.btnMesas.TabIndex = 14;
            this.btnMesas.Text = "Mesas";
            this.btnMesas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMesas.UseVisualStyleBackColor = false;
            this.btnMesas.Click += new System.EventHandler(this.btnMesas_Click);
            // 
            // btnAreaDespacho
            // 
            this.btnAreaDespacho.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnAreaDespacho.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAreaDespacho.FlatAppearance.BorderSize = 0;
            this.btnAreaDespacho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAreaDespacho.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAreaDespacho.ForeColor = System.Drawing.Color.Navy;
            this.btnAreaDespacho.Location = new System.Drawing.Point(0, 216);
            this.btnAreaDespacho.Name = "btnAreaDespacho";
            this.btnAreaDespacho.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnAreaDespacho.Size = new System.Drawing.Size(275, 34);
            this.btnAreaDespacho.TabIndex = 13;
            this.btnAreaDespacho.Text = "Areas de despacho";
            this.btnAreaDespacho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAreaDespacho.UseVisualStyleBackColor = false;
            this.btnAreaDespacho.Click += new System.EventHandler(this.btnAreaDespacho_Click);
            // 
            // btnPuntoVenta
            // 
            this.btnPuntoVenta.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnPuntoVenta.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPuntoVenta.FlatAppearance.BorderSize = 0;
            this.btnPuntoVenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPuntoVenta.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPuntoVenta.ForeColor = System.Drawing.Color.Navy;
            this.btnPuntoVenta.Location = new System.Drawing.Point(0, 182);
            this.btnPuntoVenta.Name = "btnPuntoVenta";
            this.btnPuntoVenta.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnPuntoVenta.Size = new System.Drawing.Size(275, 34);
            this.btnPuntoVenta.TabIndex = 12;
            this.btnPuntoVenta.Text = "Puntos de venta";
            this.btnPuntoVenta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPuntoVenta.UseVisualStyleBackColor = false;
            this.btnPuntoVenta.Click += new System.EventHandler(this.btnPuntoVenta_Click);
            // 
            // btnFamilias
            // 
            this.btnFamilias.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnFamilias.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFamilias.FlatAppearance.BorderSize = 0;
            this.btnFamilias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFamilias.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFamilias.ForeColor = System.Drawing.Color.Navy;
            this.btnFamilias.Location = new System.Drawing.Point(0, 148);
            this.btnFamilias.Name = "btnFamilias";
            this.btnFamilias.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnFamilias.Size = new System.Drawing.Size(275, 34);
            this.btnFamilias.TabIndex = 11;
            this.btnFamilias.Text = "Familias";
            this.btnFamilias.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFamilias.UseVisualStyleBackColor = false;
            this.btnFamilias.Click += new System.EventHandler(this.btnFamilias_Click);
            // 
            // btnSubFamilia
            // 
            this.btnSubFamilia.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnSubFamilia.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSubFamilia.FlatAppearance.BorderSize = 0;
            this.btnSubFamilia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubFamilia.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubFamilia.ForeColor = System.Drawing.Color.Navy;
            this.btnSubFamilia.Location = new System.Drawing.Point(0, 114);
            this.btnSubFamilia.Name = "btnSubFamilia";
            this.btnSubFamilia.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnSubFamilia.Size = new System.Drawing.Size(275, 34);
            this.btnSubFamilia.TabIndex = 10;
            this.btnSubFamilia.Text = "Sub Familias";
            this.btnSubFamilia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubFamilia.UseVisualStyleBackColor = false;
            this.btnSubFamilia.Click += new System.EventHandler(this.btnSubFamilia_Click);
            // 
            // btnUnidadesMedida
            // 
            this.btnUnidadesMedida.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnUnidadesMedida.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUnidadesMedida.FlatAppearance.BorderSize = 0;
            this.btnUnidadesMedida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnidadesMedida.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUnidadesMedida.ForeColor = System.Drawing.Color.Navy;
            this.btnUnidadesMedida.Location = new System.Drawing.Point(0, 80);
            this.btnUnidadesMedida.Name = "btnUnidadesMedida";
            this.btnUnidadesMedida.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnUnidadesMedida.Size = new System.Drawing.Size(275, 34);
            this.btnUnidadesMedida.TabIndex = 9;
            this.btnUnidadesMedida.Text = "Unidad de Medida";
            this.btnUnidadesMedida.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUnidadesMedida.UseVisualStyleBackColor = false;
            this.btnUnidadesMedida.Click += new System.EventHandler(this.btnUnidadesMedida_Click);
            // 
            // btnMarcas
            // 
            this.btnMarcas.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnMarcas.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMarcas.FlatAppearance.BorderSize = 0;
            this.btnMarcas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarcas.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarcas.ForeColor = System.Drawing.Color.Navy;
            this.btnMarcas.Location = new System.Drawing.Point(0, 40);
            this.btnMarcas.Name = "btnMarcas";
            this.btnMarcas.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnMarcas.Size = new System.Drawing.Size(275, 40);
            this.btnMarcas.TabIndex = 8;
            this.btnMarcas.Text = "Marcas";
            this.btnMarcas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMarcas.UseVisualStyleBackColor = false;
            this.btnMarcas.Click += new System.EventHandler(this.btnMarcas_Click);
            // 
            // btnProductos
            // 
            this.btnProductos.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnProductos.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnProductos.FlatAppearance.BorderSize = 0;
            this.btnProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductos.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProductos.ForeColor = System.Drawing.Color.Navy;
            this.btnProductos.Location = new System.Drawing.Point(0, 0);
            this.btnProductos.Name = "btnProductos";
            this.btnProductos.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnProductos.Size = new System.Drawing.Size(275, 40);
            this.btnProductos.TabIndex = 7;
            this.btnProductos.Text = "Productos";
            this.btnProductos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProductos.UseVisualStyleBackColor = false;
            this.btnProductos.Click += new System.EventHandler(this.btnProductos_Click);
            // 
            // btnDatosMaestros
            // 
            this.btnDatosMaestros.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnDatosMaestros.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDatosMaestros.FlatAppearance.BorderSize = 0;
            this.btnDatosMaestros.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDatosMaestros.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDatosMaestros.ForeColor = System.Drawing.Color.Black;
            this.btnDatosMaestros.Location = new System.Drawing.Point(0, 494);
            this.btnDatosMaestros.Name = "btnDatosMaestros";
            this.btnDatosMaestros.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnDatosMaestros.Size = new System.Drawing.Size(275, 34);
            this.btnDatosMaestros.TabIndex = 9;
            this.btnDatosMaestros.Text = "Datos Maestros";
            this.btnDatosMaestros.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDatosMaestros.UseVisualStyleBackColor = false;
            this.btnDatosMaestros.Click += new System.EventHandler(this.btnDatosMaestros_Click);
            // 
            // panelReportes
            // 
            this.panelReportes.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panelReportes.Controls.Add(this.button4);
            this.panelReportes.Controls.Add(this.button5);
            this.panelReportes.Controls.Add(this.button6);
            this.panelReportes.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelReportes.Location = new System.Drawing.Point(0, 374);
            this.panelReportes.Name = "panelReportes";
            this.panelReportes.Size = new System.Drawing.Size(275, 120);
            this.panelReportes.TabIndex = 8;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button4.Dock = System.Windows.Forms.DockStyle.Top;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.Navy;
            this.button4.Location = new System.Drawing.Point(0, 80);
            this.button4.Name = "button4";
            this.button4.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.button4.Size = new System.Drawing.Size(275, 34);
            this.button4.TabIndex = 9;
            this.button4.Text = "Reporte 3";
            this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button5.Dock = System.Windows.Forms.DockStyle.Top;
            this.button5.FlatAppearance.BorderSize = 0;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.ForeColor = System.Drawing.Color.Navy;
            this.button5.Location = new System.Drawing.Point(0, 40);
            this.button5.Name = "button5";
            this.button5.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.button5.Size = new System.Drawing.Size(275, 40);
            this.button5.TabIndex = 8;
            this.button5.Text = "Reporte 2";
            this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button5.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button6.Dock = System.Windows.Forms.DockStyle.Top;
            this.button6.FlatAppearance.BorderSize = 0;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.ForeColor = System.Drawing.Color.Navy;
            this.button6.Location = new System.Drawing.Point(0, 0);
            this.button6.Name = "button6";
            this.button6.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.button6.Size = new System.Drawing.Size(275, 40);
            this.button6.TabIndex = 7;
            this.button6.Text = "Reporte 1";
            this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button6.UseVisualStyleBackColor = false;
            // 
            // btnReportes
            // 
            this.btnReportes.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnReportes.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnReportes.FlatAppearance.BorderSize = 0;
            this.btnReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportes.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReportes.ForeColor = System.Drawing.Color.Black;
            this.btnReportes.Location = new System.Drawing.Point(0, 340);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnReportes.Size = new System.Drawing.Size(275, 34);
            this.btnReportes.TabIndex = 7;
            this.btnReportes.Text = "Reportes";
            this.btnReportes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReportes.UseVisualStyleBackColor = false;
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);
            // 
            // panelProcesos
            // 
            this.panelProcesos.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panelProcesos.Controls.Add(this.button3);
            this.panelProcesos.Controls.Add(this.button2);
            this.panelProcesos.Controls.Add(this.btnRegistrarPedidos);
            this.panelProcesos.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelProcesos.Location = new System.Drawing.Point(0, 220);
            this.panelProcesos.Name = "panelProcesos";
            this.panelProcesos.Size = new System.Drawing.Size(275, 120);
            this.panelProcesos.TabIndex = 6;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button3.Dock = System.Windows.Forms.DockStyle.Top;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.Navy;
            this.button3.Location = new System.Drawing.Point(0, 80);
            this.button3.Name = "button3";
            this.button3.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.button3.Size = new System.Drawing.Size(275, 34);
            this.button3.TabIndex = 9;
            this.button3.Text = "Procesos";
            this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button2.Dock = System.Windows.Forms.DockStyle.Top;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Navy;
            this.button2.Location = new System.Drawing.Point(0, 40);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.button2.Size = new System.Drawing.Size(275, 40);
            this.button2.TabIndex = 8;
            this.button2.Text = "Procesos";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // btnRegistrarPedidos
            // 
            this.btnRegistrarPedidos.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnRegistrarPedidos.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRegistrarPedidos.FlatAppearance.BorderSize = 0;
            this.btnRegistrarPedidos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarPedidos.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrarPedidos.ForeColor = System.Drawing.Color.Navy;
            this.btnRegistrarPedidos.Location = new System.Drawing.Point(0, 0);
            this.btnRegistrarPedidos.Name = "btnRegistrarPedidos";
            this.btnRegistrarPedidos.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnRegistrarPedidos.Size = new System.Drawing.Size(275, 40);
            this.btnRegistrarPedidos.TabIndex = 7;
            this.btnRegistrarPedidos.Text = "Registro de Pedidos";
            this.btnRegistrarPedidos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRegistrarPedidos.UseVisualStyleBackColor = false;
            this.btnRegistrarPedidos.Click += new System.EventHandler(this.btnRegistrarPedidos_Click);
            // 
            // btnProcesos
            // 
            this.btnProcesos.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnProcesos.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnProcesos.FlatAppearance.BorderSize = 0;
            this.btnProcesos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProcesos.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProcesos.ForeColor = System.Drawing.Color.Black;
            this.btnProcesos.Location = new System.Drawing.Point(0, 180);
            this.btnProcesos.Name = "btnProcesos";
            this.btnProcesos.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnProcesos.Size = new System.Drawing.Size(275, 40);
            this.btnProcesos.TabIndex = 6;
            this.btnProcesos.Text = "Procesos";
            this.btnProcesos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProcesos.UseVisualStyleBackColor = false;
            this.btnProcesos.Click += new System.EventHandler(this.btnProcesos_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.Black;
            this.btnDashboard.Location = new System.Drawing.Point(0, 140);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(275, 40);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // panelLogo
            // 
            this.panelLogo.Controls.Add(this.pictureBox1);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(275, 140);
            this.panelLogo.TabIndex = 5;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(68, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(137, 128);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // panelSuperior
            // 
            this.panelSuperior.BackColor = System.Drawing.Color.PowderBlue;
            this.panelSuperior.Controls.Add(this.lblModuloActual);
            this.panelSuperior.Controls.Add(this.label1);
            this.panelSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSuperior.Location = new System.Drawing.Point(296, 30);
            this.panelSuperior.Name = "panelSuperior";
            this.panelSuperior.Size = new System.Drawing.Size(1204, 100);
            this.panelSuperior.TabIndex = 0;
            // 
            // lblModuloActual
            // 
            this.lblModuloActual.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModuloActual.ForeColor = System.Drawing.Color.LightCoral;
            this.lblModuloActual.Location = new System.Drawing.Point(28, 27);
            this.lblModuloActual.Name = "lblModuloActual";
            this.lblModuloActual.Size = new System.Drawing.Size(363, 48);
            this.lblModuloActual.TabIndex = 1;
            this.lblModuloActual.Text = "Dashboard";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.LightCoral;
            this.label1.Location = new System.Drawing.Point(494, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(698, 48);
            this.label1.TabIndex = 0;
            this.label1.Text = "SISTEMA PUNTO DE VENTAS V1.0";
            // 
            // panelInferior
            // 
            this.panelInferior.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panelInferior.Controls.Add(this.groupBox1);
            this.panelInferior.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelInferior.Location = new System.Drawing.Point(296, 653);
            this.panelInferior.Name = "panelInferior";
            this.panelInferior.Size = new System.Drawing.Size(1204, 78);
            this.panelInferior.TabIndex = 5;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblFecha);
            this.groupBox1.Controls.Add(this.lblHora);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(964, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(240, 78);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Fecha y Hora:";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.Location = new System.Drawing.Point(3, 56);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(72, 24);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "label3";
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.Location = new System.Drawing.Point(3, 24);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(72, 24);
            this.lblHora.TabIndex = 0;
            this.lblHora.Text = "label2";
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.ForeColor = System.Drawing.Color.Navy;
            this.panelPrincipal.Location = new System.Drawing.Point(296, 130);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Size = new System.Drawing.Size(1204, 523);
            this.panelPrincipal.TabIndex = 6;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1500, 731);
            this.Controls.Add(this.panelPrincipal);
            this.Controls.Add(this.panelInferior);
            this.Controls.Add(this.panelSuperior);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmPrincipal";
            this.Text = "Sistema Punto de Venta";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.panelMenu.ResumeLayout(false);
            this.panelDatosMaestros.ResumeLayout(false);
            this.panelReportes.ResumeLayout(false);
            this.panelProcesos.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelSuperior.ResumeLayout(false);
            this.panelSuperior.PerformLayout();
            this.panelInferior.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelSuperior;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Panel panelInferior;
        private System.Windows.Forms.Panel panelPrincipal;
        private System.Windows.Forms.Panel panelProcesos;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnRegistrarPedidos;
        private System.Windows.Forms.Button btnProcesos;
        private System.Windows.Forms.Button btnDatosMaestros;
        private System.Windows.Forms.Panel panelReportes;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Panel panelDatosMaestros;
        private System.Windows.Forms.Button btnMesas;
        private System.Windows.Forms.Button btnAreaDespacho;
        private System.Windows.Forms.Button btnPuntoVenta;
        private System.Windows.Forms.Button btnFamilias;
        private System.Windows.Forms.Button btnSubFamilia;
        private System.Windows.Forms.Button btnUnidadesMedida;
        private System.Windows.Forms.Button btnMarcas;
        private System.Windows.Forms.Button btnProductos;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblModuloActual;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Timer timer1;
    }
}



