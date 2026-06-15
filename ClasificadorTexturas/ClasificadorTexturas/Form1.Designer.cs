namespace ClasificadorTexturas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pictureBoxOriginal = new PictureBox();
            pictureBoxResultado = new PictureBox();
            btnCargar = new Button();
            btnGuardarMuestra = new Button();
            btnClasificar = new Button();
            lblInfo = new Label();
            cmbClase = new ComboBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxResultado).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxOriginal
            // 
            pictureBoxOriginal.Location = new Point(27, 24);
            pictureBoxOriginal.Name = "pictureBoxOriginal";
            pictureBoxOriginal.Size = new Size(276, 184);
            pictureBoxOriginal.TabIndex = 0;
            pictureBoxOriginal.TabStop = false;
            // 
            // pictureBoxResultado
            // 
            pictureBoxResultado.Location = new Point(27, 225);
            pictureBoxResultado.Name = "pictureBoxResultado";
            pictureBoxResultado.Size = new Size(276, 191);
            pictureBoxResultado.TabIndex = 1;
            pictureBoxResultado.TabStop = false;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(340, 91);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(186, 47);
            btnCargar.TabIndex = 2;
            btnCargar.Text = "Cargar";
            btnCargar.UseVisualStyleBackColor = true;
            // 
            // btnGuardarMuestra
            // 
            btnGuardarMuestra.Location = new Point(340, 167);
            btnGuardarMuestra.Name = "btnGuardarMuestra";
            btnGuardarMuestra.Size = new Size(186, 41);
            btnGuardarMuestra.TabIndex = 3;
            btnGuardarMuestra.Text = "Guardar";
            btnGuardarMuestra.UseVisualStyleBackColor = true;
            // 
            // btnClasificar
            // 
            btnClasificar.Location = new Point(340, 238);
            btnClasificar.Name = "btnClasificar";
            btnClasificar.Size = new Size(186, 39);
            btnClasificar.TabIndex = 4;
            btnClasificar.Text = "Clasificar";
            btnClasificar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClasificar.UseVisualStyleBackColor = true;
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(605, 113);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(0, 25);
            lblInfo.TabIndex = 5;
            // 
            // cmbClase
            // 
            cmbClase.FormattingEnabled = true;
            cmbClase.Items.AddRange(new object[] { "Cesped", "Tierra", "Asfalto", "Cielo" });
            cmbClase.Location = new Point(355, 315);
            cmbClase.Name = "cmbClase";
            cmbClase.Size = new Size(156, 33);
            cmbClase.TabIndex = 8;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbClase);
            Controls.Add(lblInfo);
            Controls.Add(btnClasificar);
            Controls.Add(btnGuardarMuestra);
            Controls.Add(btnCargar);
            Controls.Add(pictureBoxResultado);
            Controls.Add(pictureBoxOriginal);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxResultado).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxOriginal;
        private PictureBox pictureBoxResultado;
        private Button btnCargar;
        private Button btnGuardarMuestra;
        private Button btnClasificar;
        private Label lblInfo;
        private ComboBox cmbClase;
        private ContextMenuStrip contextMenuStrip1;
    }
}
