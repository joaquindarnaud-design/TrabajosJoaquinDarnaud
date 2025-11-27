namespace Tp4EntitiFramework
{
    partial class FrmDatosCiudadano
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
            btnGuardar = new Button();
            label2 = new Label();
            label1 = new Label();
            txtNombre = new TextBox();
            dtpNacimiento = new DateTimePicker();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(25, 91);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(266, 56);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 8;
            label2.Text = "Nacimiento";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(131, 16);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 7;
            label1.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(25, 13);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 5;
            // 
            // dtpNacimiento
            // 
            dtpNacimiento.CustomFormat = "\"dd/mm/yy\"";
            dtpNacimiento.Location = new Point(25, 50);
            dtpNacimiento.Margin = new Padding(2);
            dtpNacimiento.Name = "dtpNacimiento";
            dtpNacimiento.Size = new Size(236, 23);
            dtpNacimiento.TabIndex = 25;
            // 
            // FrmDatosCiudadano
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(350, 129);
            Controls.Add(dtpNacimiento);
            Controls.Add(btnGuardar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNombre);
            Name = "FrmDatosCiudadano";
            Text = "FrmDatosCiudadano";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Label label2;
        private Label label1;
        private TextBox txtNombre;
        private DateTimePicker dtpNacimiento;
    }
}