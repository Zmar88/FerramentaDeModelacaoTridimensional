namespace desenhaFaces_v1
{
    partial class Form1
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
            this.tb_transx = new System.Windows.Forms.TrackBar();
            this.tb_transy = new System.Windows.Forms.TrackBar();
            this.tb_transz = new System.Windows.Forms.TrackBar();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pb_desenho = new System.Windows.Forms.PictureBox();
            this.CorStroke_pb = new System.Windows.Forms.PictureBox();
            this.CorStroke_btn = new System.Windows.Forms.Button();
            this.CorFill_btn = new System.Windows.Forms.Button();
            this.CorFill_pb = new System.Windows.Forms.PictureBox();
            this.cb_wireframe = new System.Windows.Forms.CheckBox();
            this.Espessura_nud = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ficheiroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abrirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abrirFicheiroObjToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sobreToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Roty_tb = new System.Windows.Forms.TrackBar();
            this.Rotx_tb = new System.Windows.Forms.TrackBar();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.Rotz_tb = new System.Windows.Forms.TrackBar();
            this.Zoom = new System.Windows.Forms.GroupBox();
            this.Zoom_tb = new System.Windows.Forms.TrackBar();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.cb_backface = new System.Windows.Forms.CheckBox();
            this.cb_paralela = new System.Windows.Forms.CheckBox();
            this.cb_prespetiva = new System.Windows.Forms.CheckBox();
            this.cb_BoudingBox = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.nFaces_nud = new System.Windows.Forms.NumericUpDown();
            this.altura_nud = new System.Windows.Forms.NumericUpDown();
            this.raio_nud = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.tb_transx)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tb_transy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tb_transz)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_desenho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CorStroke_pb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CorFill_pb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Espessura_nud)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Roty_tb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Rotx_tb)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Rotz_tb)).BeginInit();
            this.Zoom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Zoom_tb)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nFaces_nud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.altura_nud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.raio_nud)).BeginInit();
            this.SuspendLayout();
            // 
            // tb_transx
            // 
            this.tb_transx.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_transx.Location = new System.Drawing.Point(785, 55);
            this.tb_transx.Margin = new System.Windows.Forms.Padding(2);
            this.tb_transx.Maximum = 50;
            this.tb_transx.Minimum = -50;
            this.tb_transx.Name = "tb_transx";
            this.tb_transx.Size = new System.Drawing.Size(139, 45);
            this.tb_transx.TabIndex = 1;
            this.tb_transx.ValueChanged += new System.EventHandler(this.tb_transx_ValueChanged);
            // 
            // tb_transy
            // 
            this.tb_transy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_transy.Location = new System.Drawing.Point(785, 101);
            this.tb_transy.Margin = new System.Windows.Forms.Padding(2);
            this.tb_transy.Maximum = 50;
            this.tb_transy.Minimum = -50;
            this.tb_transy.Name = "tb_transy";
            this.tb_transy.Size = new System.Drawing.Size(139, 45);
            this.tb_transy.TabIndex = 3;
            this.tb_transy.ValueChanged += new System.EventHandler(this.tb_transy_ValueChanged);
            // 
            // tb_transz
            // 
            this.tb_transz.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_transz.Location = new System.Drawing.Point(38, 112);
            this.tb_transz.Margin = new System.Windows.Forms.Padding(2);
            this.tb_transz.Maximum = 0;
            this.tb_transz.Minimum = -50;
            this.tb_transz.Name = "tb_transz";
            this.tb_transz.Size = new System.Drawing.Size(139, 45);
            this.tb_transz.TabIndex = 4;
            this.tb_transz.Value = -25;
            this.tb_transz.ValueChanged += new System.EventHandler(this.tb_transz_ValueChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.tb_transz);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(747, 34);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(187, 165);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Translação";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(14, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Z";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Y";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "X";
            // 
            // pb_desenho
            // 
            this.pb_desenho.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pb_desenho.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pb_desenho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_desenho.Location = new System.Drawing.Point(24, 34);
            this.pb_desenho.Margin = new System.Windows.Forms.Padding(2);
            this.pb_desenho.Name = "pb_desenho";
            this.pb_desenho.Size = new System.Drawing.Size(698, 432);
            this.pb_desenho.TabIndex = 0;
            this.pb_desenho.TabStop = false;
            this.pb_desenho.Paint += new System.Windows.Forms.PaintEventHandler(this.pb_desenho_Paint);
            // 
            // CorStroke_pb
            // 
            this.CorStroke_pb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CorStroke_pb.BackColor = System.Drawing.Color.Blue;
            this.CorStroke_pb.Location = new System.Drawing.Point(887, 422);
            this.CorStroke_pb.Name = "CorStroke_pb";
            this.CorStroke_pb.Size = new System.Drawing.Size(47, 44);
            this.CorStroke_pb.TabIndex = 6;
            this.CorStroke_pb.TabStop = false;
            // 
            // CorStroke_btn
            // 
            this.CorStroke_btn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CorStroke_btn.Location = new System.Drawing.Point(747, 422);
            this.CorStroke_btn.Name = "CorStroke_btn";
            this.CorStroke_btn.Size = new System.Drawing.Size(124, 44);
            this.CorStroke_btn.TabIndex = 7;
            this.CorStroke_btn.Text = "Cor Contorno";
            this.CorStroke_btn.UseVisualStyleBackColor = true;
            this.CorStroke_btn.Click += new System.EventHandler(this.CorStroke_btn_Click);
            // 
            // CorFill_btn
            // 
            this.CorFill_btn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CorFill_btn.Location = new System.Drawing.Point(747, 478);
            this.CorFill_btn.Name = "CorFill_btn";
            this.CorFill_btn.Size = new System.Drawing.Size(124, 44);
            this.CorFill_btn.TabIndex = 9;
            this.CorFill_btn.Text = "Cor Preenchimento";
            this.CorFill_btn.UseVisualStyleBackColor = true;
            this.CorFill_btn.Click += new System.EventHandler(this.CorFill_btn_Click);
            // 
            // CorFill_pb
            // 
            this.CorFill_pb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CorFill_pb.BackColor = System.Drawing.Color.OrangeRed;
            this.CorFill_pb.Location = new System.Drawing.Point(887, 478);
            this.CorFill_pb.Name = "CorFill_pb";
            this.CorFill_pb.Size = new System.Drawing.Size(47, 44);
            this.CorFill_pb.TabIndex = 8;
            this.CorFill_pb.TabStop = false;
            // 
            // cb_wireframe
            // 
            this.cb_wireframe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cb_wireframe.AutoSize = true;
            this.cb_wireframe.Location = new System.Drawing.Point(747, 545);
            this.cb_wireframe.Name = "cb_wireframe";
            this.cb_wireframe.Size = new System.Drawing.Size(74, 17);
            this.cb_wireframe.TabIndex = 10;
            this.cb_wireframe.Text = "Wireframe";
            this.cb_wireframe.UseVisualStyleBackColor = true;
            this.cb_wireframe.CheckedChanged += new System.EventHandler(this.cb_wireframe_CheckedChanged);
            // 
            // Espessura_nud
            // 
            this.Espessura_nud.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Espessura_nud.Location = new System.Drawing.Point(885, 542);
            this.Espessura_nud.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.Espessura_nud.Name = "Espessura_nud";
            this.Espessura_nud.Size = new System.Drawing.Size(49, 20);
            this.Espessura_nud.TabIndex = 11;
            this.Espessura_nud.ValueChanged += new System.EventHandler(this.Espessura_nud_ValueChanged);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(827, 546);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Espessura";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ficheiroToolStripMenuItem,
            this.sobreToolStripMenuItem,
            this.resetToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(949, 24);
            this.menuStrip1.TabIndex = 13;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ficheiroToolStripMenuItem
            // 
            this.ficheiroToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.abrirToolStripMenuItem,
            this.sairToolStripMenuItem,
            this.abrirFicheiroObjToolStripMenuItem});
            this.ficheiroToolStripMenuItem.Name = "ficheiroToolStripMenuItem";
            this.ficheiroToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.ficheiroToolStripMenuItem.Text = "Ficheiro";
            // 
            // abrirToolStripMenuItem
            // 
            this.abrirToolStripMenuItem.Name = "abrirToolStripMenuItem";
            this.abrirToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
            this.abrirToolStripMenuItem.Text = "Abrir Ficheiro txt";
            this.abrirToolStripMenuItem.Click += new System.EventHandler(this.abrirToolStripMenuItem_Click);
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
            this.sairToolStripMenuItem.Text = "Sair";
            this.sairToolStripMenuItem.Click += new System.EventHandler(this.sairToolStripMenuItem_Click);
            // 
            // abrirFicheiroObjToolStripMenuItem
            // 
            this.abrirFicheiroObjToolStripMenuItem.Name = "abrirFicheiroObjToolStripMenuItem";
            this.abrirFicheiroObjToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
            this.abrirFicheiroObjToolStripMenuItem.Text = "Abrir Ficheiro obj";
            this.abrirFicheiroObjToolStripMenuItem.Click += new System.EventHandler(this.abrirFicheiroObjToolStripMenuItem_Click);
            // 
            // sobreToolStripMenuItem
            // 
            this.sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            this.sobreToolStripMenuItem.Size = new System.Drawing.Size(49, 20);
            this.sobreToolStripMenuItem.Text = "Sobre";
            this.sobreToolStripMenuItem.Click += new System.EventHandler(this.sobreToolStripMenuItem_Click);
            // 
            // resetToolStripMenuItem
            // 
            this.resetToolStripMenuItem.Name = "resetToolStripMenuItem";
            this.resetToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.resetToolStripMenuItem.Text = "Reset";
            this.resetToolStripMenuItem.Click += new System.EventHandler(this.resetToolStripMenuItem_Click);
            // 
            // Roty_tb
            // 
            this.Roty_tb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Roty_tb.Location = new System.Drawing.Point(783, 283);
            this.Roty_tb.Margin = new System.Windows.Forms.Padding(2);
            this.Roty_tb.Maximum = 180;
            this.Roty_tb.Minimum = -180;
            this.Roty_tb.Name = "Roty_tb";
            this.Roty_tb.Size = new System.Drawing.Size(139, 45);
            this.Roty_tb.TabIndex = 15;
            this.Roty_tb.ValueChanged += new System.EventHandler(this.Roty_tb_ValueChanged);
            // 
            // Rotx_tb
            // 
            this.Rotx_tb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Rotx_tb.Location = new System.Drawing.Point(783, 235);
            this.Rotx_tb.Margin = new System.Windows.Forms.Padding(2);
            this.Rotx_tb.Maximum = 180;
            this.Rotx_tb.Minimum = -180;
            this.Rotx_tb.Name = "Rotx_tb";
            this.Rotx_tb.Size = new System.Drawing.Size(139, 45);
            this.Rotx_tb.TabIndex = 14;
            this.Rotx_tb.ValueChanged += new System.EventHandler(this.Rotx_tb_ValueChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.Rotz_tb);
            this.groupBox2.Location = new System.Drawing.Point(747, 217);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(187, 162);
            this.groupBox2.TabIndex = 16;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Rotação";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(19, 113);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(14, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Z";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(19, 72);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(14, 13);
            this.label6.TabIndex = 7;
            this.label6.Text = "Y";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(19, 32);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(14, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "X";
            // 
            // Rotz_tb
            // 
            this.Rotz_tb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Rotz_tb.Location = new System.Drawing.Point(38, 110);
            this.Rotz_tb.Margin = new System.Windows.Forms.Padding(2);
            this.Rotz_tb.Maximum = 180;
            this.Rotz_tb.Minimum = -180;
            this.Rotz_tb.Name = "Rotz_tb";
            this.Rotz_tb.Size = new System.Drawing.Size(139, 45);
            this.Rotz_tb.TabIndex = 4;
            this.Rotz_tb.ValueChanged += new System.EventHandler(this.Rotz_tb_ValueChanged);
            // 
            // Zoom
            // 
            this.Zoom.Controls.Add(this.Zoom_tb);
            this.Zoom.Location = new System.Drawing.Point(24, 502);
            this.Zoom.Name = "Zoom";
            this.Zoom.Size = new System.Drawing.Size(254, 86);
            this.Zoom.TabIndex = 17;
            this.Zoom.TabStop = false;
            this.Zoom.Text = "Zoom";
            // 
            // Zoom_tb
            // 
            this.Zoom_tb.Location = new System.Drawing.Point(6, 35);
            this.Zoom_tb.Maximum = 15;
            this.Zoom_tb.Minimum = 1;
            this.Zoom_tb.Name = "Zoom_tb";
            this.Zoom_tb.Size = new System.Drawing.Size(242, 45);
            this.Zoom_tb.TabIndex = 0;
            this.Zoom_tb.Value = 1;
            this.Zoom_tb.ValueChanged += new System.EventHandler(this.Zoom_tb_ValueChanged);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Items.AddRange(new object[] {
            "Cubo",
            "Tetraedro",
            "Prisma Hexagonal",
            "Tronco do Cone"});
            this.listBox1.Location = new System.Drawing.Point(284, 506);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(120, 82);
            this.listBox1.TabIndex = 18;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // cb_backface
            // 
            this.cb_backface.AutoSize = true;
            this.cb_backface.Location = new System.Drawing.Point(747, 568);
            this.cb_backface.Name = "cb_backface";
            this.cb_backface.Size = new System.Drawing.Size(109, 17);
            this.cb_backface.TabIndex = 19;
            this.cb_backface.Text = "BackFace Culling";
            this.cb_backface.UseVisualStyleBackColor = true;
            this.cb_backface.CheckedChanged += new System.EventHandler(this.cb_backface_CheckedChanged);
            // 
            // cb_paralela
            // 
            this.cb_paralela.AutoSize = true;
            this.cb_paralela.Checked = true;
            this.cb_paralela.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cb_paralela.Location = new System.Drawing.Point(613, 546);
            this.cb_paralela.Name = "cb_paralela";
            this.cb_paralela.Size = new System.Drawing.Size(109, 17);
            this.cb_paralela.TabIndex = 20;
            this.cb_paralela.Text = "Projeção Paralela";
            this.cb_paralela.UseVisualStyleBackColor = true;
            this.cb_paralela.CheckedChanged += new System.EventHandler(this.cb_paralela_CheckedChanged);
            // 
            // cb_prespetiva
            // 
            this.cb_prespetiva.AutoSize = true;
            this.cb_prespetiva.Location = new System.Drawing.Point(613, 569);
            this.cb_prespetiva.Name = "cb_prespetiva";
            this.cb_prespetiva.Size = new System.Drawing.Size(121, 17);
            this.cb_prespetiva.TabIndex = 21;
            this.cb_prespetiva.Text = "Projeção Perspetiva";
            this.cb_prespetiva.UseVisualStyleBackColor = true;
            this.cb_prespetiva.CheckedChanged += new System.EventHandler(this.cb_prespetiva_CheckedChanged);
            // 
            // cb_BoudingBox
            // 
            this.cb_BoudingBox.AutoSize = true;
            this.cb_BoudingBox.Location = new System.Drawing.Point(857, 568);
            this.cb_BoudingBox.Name = "cb_BoudingBox";
            this.cb_BoudingBox.Size = new System.Drawing.Size(92, 17);
            this.cb_BoudingBox.TabIndex = 22;
            this.cb_BoudingBox.Text = "Bounding Box";
            this.cb_BoudingBox.UseVisualStyleBackColor = true;
            this.cb_BoudingBox.CheckedChanged += new System.EventHandler(this.cb_BoudingBox_CheckedChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.nFaces_nud);
            this.groupBox3.Controls.Add(this.altura_nud);
            this.groupBox3.Controls.Add(this.raio_nud);
            this.groupBox3.Location = new System.Drawing.Point(450, 491);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(135, 97);
            this.groupBox3.TabIndex = 23;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Tronco do Cone";
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(9, 73);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(66, 13);
            this.label10.TabIndex = 26;
            this.label10.Text = "Nº de Faces";
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(9, 47);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(34, 13);
            this.label9.TabIndex = 25;
            this.label9.Text = "Altura";
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 26);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(29, 13);
            this.label8.TabIndex = 24;
            this.label8.Text = "Raio";
            // 
            // nFaces_nud
            // 
            this.nFaces_nud.Location = new System.Drawing.Point(81, 71);
            this.nFaces_nud.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nFaces_nud.Minimum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nFaces_nud.Name = "nFaces_nud";
            this.nFaces_nud.Size = new System.Drawing.Size(48, 20);
            this.nFaces_nud.TabIndex = 2;
            this.nFaces_nud.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nFaces_nud.ValueChanged += new System.EventHandler(this.nFaces_nud_ValueChanged);
            // 
            // altura_nud
            // 
            this.altura_nud.Location = new System.Drawing.Point(81, 45);
            this.altura_nud.Maximum = new decimal(new int[] {
            70,
            0,
            0,
            0});
            this.altura_nud.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.altura_nud.Name = "altura_nud";
            this.altura_nud.Size = new System.Drawing.Size(48, 20);
            this.altura_nud.TabIndex = 1;
            this.altura_nud.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.altura_nud.ValueChanged += new System.EventHandler(this.altura_nud_ValueChanged);
            // 
            // raio_nud
            // 
            this.raio_nud.Location = new System.Drawing.Point(81, 19);
            this.raio_nud.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.raio_nud.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.raio_nud.Name = "raio_nud";
            this.raio_nud.Size = new System.Drawing.Size(48, 20);
            this.raio_nud.TabIndex = 0;
            this.raio_nud.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.raio_nud.ValueChanged += new System.EventHandler(this.raio_nud_ValueChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(949, 600);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.cb_BoudingBox);
            this.Controls.Add(this.cb_prespetiva);
            this.Controls.Add(this.cb_paralela);
            this.Controls.Add(this.cb_backface);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.Zoom);
            this.Controls.Add(this.Roty_tb);
            this.Controls.Add(this.Rotx_tb);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Espessura_nud);
            this.Controls.Add(this.cb_wireframe);
            this.Controls.Add(this.CorFill_btn);
            this.Controls.Add(this.CorFill_pb);
            this.Controls.Add(this.CorStroke_btn);
            this.Controls.Add(this.CorStroke_pb);
            this.Controls.Add(this.tb_transy);
            this.Controls.Add(this.tb_transx);
            this.Controls.Add(this.pb_desenho);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.groupBox2);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(800, 395);
            this.Name = "Form1";
            this.Text = "Desenho de Faces Poligonais";
            this.Resize += new System.EventHandler(this.Form1_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.tb_transx)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tb_transy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tb_transz)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_desenho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CorStroke_pb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CorFill_pb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Espessura_nud)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Roty_tb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Rotx_tb)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Rotz_tb)).EndInit();
            this.Zoom.ResumeLayout(false);
            this.Zoom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Zoom_tb)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nFaces_nud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.altura_nud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.raio_nud)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TrackBar tb_transx;
        private System.Windows.Forms.TrackBar tb_transy;
        private System.Windows.Forms.TrackBar tb_transz;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pb_desenho;
        private System.Windows.Forms.PictureBox CorStroke_pb;
        private System.Windows.Forms.Button CorStroke_btn;
        private System.Windows.Forms.Button CorFill_btn;
        private System.Windows.Forms.PictureBox CorFill_pb;
        private System.Windows.Forms.CheckBox cb_wireframe;
        private System.Windows.Forms.NumericUpDown Espessura_nud;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ficheiroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem abrirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sobreToolStripMenuItem;
        private System.Windows.Forms.TrackBar Roty_tb;
        private System.Windows.Forms.TrackBar Rotx_tb;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TrackBar Rotz_tb;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox Zoom;
        private System.Windows.Forms.TrackBar Zoom_tb;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.CheckBox cb_backface;
        private System.Windows.Forms.CheckBox cb_paralela;
        private System.Windows.Forms.CheckBox cb_prespetiva;
        private System.Windows.Forms.ToolStripMenuItem abrirFicheiroObjToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resetToolStripMenuItem;
        private System.Windows.Forms.CheckBox cb_BoudingBox;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.NumericUpDown raio_nud;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nFaces_nud;
        private System.Windows.Forms.NumericUpDown altura_nud;
    }
}

