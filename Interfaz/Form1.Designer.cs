namespace Interfaz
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            labelTitulo = new Label();
            labelEstados = new Label();
            panelInfectado = new Panel();
            labelInfectado = new Label();
            panelSano = new Panel();
            labelSano = new Label();
            labelRecuperado = new Label();
            panelRecuperado = new Panel();
            labelMuerto = new Label();
            panelMuerto = new Panel();
            panelPrincipal = new Panel();
            labelTextoTurno = new Label();
            labelTurno = new Label();
            labelInicio = new Label();
            labelCantidadSano = new Label();
            labelCantidadInfectado = new Label();
            labelCantidadRecuperado = new Label();
            labelCantidadMuerto = new Label();
            SuspendLayout();
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Cambria", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitulo.ForeColor = SystemColors.ButtonFace;
            labelTitulo.Location = new Point(816, 31);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(356, 37);
            labelTitulo.TabIndex = 1;
            labelTitulo.Text = "Simulador de epidemia";
            // 
            // labelEstados
            // 
            labelEstados.AutoSize = true;
            labelEstados.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEstados.ForeColor = SystemColors.ButtonFace;
            labelEstados.Location = new Point(816, 114);
            labelEstados.Name = "labelEstados";
            labelEstados.Size = new Size(94, 25);
            labelEstados.TabIndex = 2;
            labelEstados.Text = "Estados:";
            // 
            // panelInfectado
            // 
            panelInfectado.BackColor = Color.Red;
            panelInfectado.BorderStyle = BorderStyle.FixedSingle;
            panelInfectado.Location = new Point(814, 200);
            panelInfectado.Name = "panelInfectado";
            panelInfectado.Size = new Size(25, 25);
            panelInfectado.TabIndex = 3;
            // 
            // labelInfectado
            // 
            labelInfectado.AutoSize = true;
            labelInfectado.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelInfectado.ForeColor = SystemColors.ButtonFace;
            labelInfectado.Location = new Point(851, 200);
            labelInfectado.Name = "labelInfectado";
            labelInfectado.Size = new Size(115, 25);
            labelInfectado.TabIndex = 4;
            labelInfectado.Text = "Infectado: ";
            // 
            // panelSano
            // 
            panelSano.BackColor = Color.Lime;
            panelSano.BorderStyle = BorderStyle.FixedSingle;
            panelSano.Location = new Point(814, 155);
            panelSano.Name = "panelSano";
            panelSano.Size = new Size(25, 25);
            panelSano.TabIndex = 4;
            // 
            // labelSano
            // 
            labelSano.AutoSize = true;
            labelSano.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSano.ForeColor = SystemColors.ButtonFace;
            labelSano.Location = new Point(851, 155);
            labelSano.Name = "labelSano";
            labelSano.Size = new Size(70, 25);
            labelSano.TabIndex = 5;
            labelSano.Text = "Sano: ";
            // 
            // labelRecuperado
            // 
            labelRecuperado.AutoSize = true;
            labelRecuperado.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelRecuperado.ForeColor = SystemColors.ButtonFace;
            labelRecuperado.Location = new Point(851, 245);
            labelRecuperado.Name = "labelRecuperado";
            labelRecuperado.Size = new Size(141, 25);
            labelRecuperado.TabIndex = 7;
            labelRecuperado.Text = "Recuperado: ";
            // 
            // panelRecuperado
            // 
            panelRecuperado.BackColor = Color.Cyan;
            panelRecuperado.BorderStyle = BorderStyle.FixedSingle;
            panelRecuperado.Location = new Point(814, 245);
            panelRecuperado.Name = "panelRecuperado";
            panelRecuperado.Size = new Size(25, 25);
            panelRecuperado.TabIndex = 6;
            // 
            // labelMuerto
            // 
            labelMuerto.AutoSize = true;
            labelMuerto.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMuerto.ForeColor = SystemColors.ButtonFace;
            labelMuerto.Location = new Point(851, 290);
            labelMuerto.Name = "labelMuerto";
            labelMuerto.Size = new Size(95, 25);
            labelMuerto.TabIndex = 9;
            labelMuerto.Text = "Muerto: ";
            // 
            // panelMuerto
            // 
            panelMuerto.BackColor = Color.FromArgb(64, 64, 64);
            panelMuerto.BorderStyle = BorderStyle.FixedSingle;
            panelMuerto.Location = new Point(814, 290);
            panelMuerto.Name = "panelMuerto";
            panelMuerto.Size = new Size(25, 25);
            panelMuerto.TabIndex = 8;
            // 
            // panelPrincipal
            // 
            panelPrincipal.BorderStyle = BorderStyle.Fixed3D;
            panelPrincipal.Location = new Point(15, 7);
            panelPrincipal.Name = "panelPrincipal";
            panelPrincipal.Size = new Size(750, 750);
            panelPrincipal.TabIndex = 10;
            // 
            // labelTextoTurno
            // 
            labelTextoTurno.AutoSize = true;
            labelTextoTurno.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTextoTurno.ForeColor = SystemColors.ButtonFace;
            labelTextoTurno.Location = new Point(814, 340);
            labelTextoTurno.Name = "labelTextoTurno";
            labelTextoTurno.Size = new Size(83, 25);
            labelTextoTurno.TabIndex = 11;
            labelTextoTurno.Text = "Turno: ";
            // 
            // labelTurno
            // 
            labelTurno.AutoSize = true;
            labelTurno.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTurno.ForeColor = SystemColors.ButtonFace;
            labelTurno.Location = new Point(886, 340);
            labelTurno.Name = "labelTurno";
            labelTurno.Size = new Size(24, 25);
            labelTurno.TabIndex = 12;
            labelTurno.Text = "1";
            // 
            // labelInicio
            // 
            labelInicio.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelInicio.ForeColor = SystemColors.ButtonFace;
            labelInicio.Location = new Point(784, 636);
            labelInicio.Name = "labelInicio";
            labelInicio.Size = new Size(388, 84);
            labelInicio.TabIndex = 13;
            labelInicio.Text = "Haz click sobre un cuadro para iniciar la epidemia.";
            // 
            // labelCantidadSano
            // 
            labelCantidadSano.AutoSize = true;
            labelCantidadSano.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCantidadSano.ForeColor = SystemColors.ButtonFace;
            labelCantidadSano.Location = new Point(913, 155);
            labelCantidadSano.Name = "labelCantidadSano";
            labelCantidadSano.Size = new Size(60, 25);
            labelCantidadSano.TabIndex = 14;
            labelCantidadSano.Text = "2500";
            // 
            // labelCantidadInfectado
            // 
            labelCantidadInfectado.AutoSize = true;
            labelCantidadInfectado.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCantidadInfectado.ForeColor = SystemColors.ButtonFace;
            labelCantidadInfectado.Location = new Point(959, 200);
            labelCantidadInfectado.Name = "labelCantidadInfectado";
            labelCantidadInfectado.Size = new Size(24, 25);
            labelCantidadInfectado.TabIndex = 15;
            labelCantidadInfectado.Text = "0";
            // 
            // labelCantidadRecuperado
            // 
            labelCantidadRecuperado.AutoSize = true;
            labelCantidadRecuperado.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCantidadRecuperado.ForeColor = SystemColors.ButtonFace;
            labelCantidadRecuperado.Location = new Point(985, 245);
            labelCantidadRecuperado.Name = "labelCantidadRecuperado";
            labelCantidadRecuperado.Size = new Size(24, 25);
            labelCantidadRecuperado.TabIndex = 16;
            labelCantidadRecuperado.Text = "0";
            // 
            // labelCantidadMuerto
            // 
            labelCantidadMuerto.AutoSize = true;
            labelCantidadMuerto.Font = new Font("Cambria", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCantidadMuerto.ForeColor = SystemColors.ButtonFace;
            labelCantidadMuerto.Location = new Point(939, 290);
            labelCantidadMuerto.Name = "labelCantidadMuerto";
            labelCantidadMuerto.Size = new Size(24, 25);
            labelCantidadMuerto.TabIndex = 17;
            labelCantidadMuerto.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(1184, 761);
            Controls.Add(labelCantidadMuerto);
            Controls.Add(labelCantidadRecuperado);
            Controls.Add(labelCantidadInfectado);
            Controls.Add(labelCantidadSano);
            Controls.Add(labelInicio);
            Controls.Add(labelTurno);
            Controls.Add(labelTextoTurno);
            Controls.Add(panelPrincipal);
            Controls.Add(labelMuerto);
            Controls.Add(panelMuerto);
            Controls.Add(labelRecuperado);
            Controls.Add(panelRecuperado);
            Controls.Add(labelSano);
            Controls.Add(panelSano);
            Controls.Add(labelInfectado);
            Controls.Add(panelInfectado);
            Controls.Add(labelEstados);
            Controls.Add(labelTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Plague Inc";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelTitulo;
        private Label labelEstados;
        private Panel panelInfectado;
        private Label labelInfectado;
        private Panel panelSano;
        private Label labelSano;
        private Label labelRecuperado;
        private Panel panelRecuperado;
        private Label labelMuerto;
        private Panel panelMuerto;
        private Panel panelPrincipal;
        private Label labelTextoTurno;
        private Label labelTurno;
        private Label labelInicio;
        private Label labelCantidadSano;
        private Label labelCantidadInfectado;
        private Label labelCantidadRecuperado;
        private Label labelCantidadMuerto;
    }
}
