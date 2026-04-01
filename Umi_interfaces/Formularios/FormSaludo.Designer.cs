namespace Umi_interfaces.Formularios
{
    partial class FormSaludo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSaludo));
            btnSaludar = new Button();
            label1 = new Label();
            txtNombre = new TextBox();
            btnRegresar = new Button();
            SuspendLayout();
            // 
            // btnSaludar
            // 
            btnSaludar.Font = new Font("Segoe UI Variable Text Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaludar.Location = new Point(136, 221);
            btnSaludar.Name = "btnSaludar";
            btnSaludar.Size = new Size(125, 64);
            btnSaludar.TabIndex = 0;
            btnSaludar.Text = "Saludar!";
            btnSaludar.UseVisualStyleBackColor = true;
            btnSaludar.Click += btnSaludar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(70, 63);
            label1.Name = "label1";
            label1.Size = new Size(271, 27);
            label1.TabIndex = 1;
            label1.Text = "Ingresa tu nombre completo";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(104, 136);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(185, 23);
            txtNombre.TabIndex = 2;
            // 
            // btnRegresar
            // 
            btnRegresar.Font = new Font("Segoe UI Variable Text Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegresar.Location = new Point(136, 333);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(125, 64);
            btnRegresar.TabIndex = 3;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // FormSaludo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(425, 463);
            Controls.Add(btnRegresar);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(btnSaludar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormSaludo";
            Text = "Saludo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSaludar;
        private Label label1;
        private TextBox txtNombre;
        private Button btnRegresar;
    }
}