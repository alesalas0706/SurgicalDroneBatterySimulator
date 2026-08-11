namespace ExamenFinal_BateriaDron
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
            txtCargaCantidad = new TextBox();
            btnConsumir = new Button();
            btnRecargar = new Button();
            lblCargarDisplay = new Label();
            SuspendLayout();
            // 
            // txtCargaCantidad
            // 
            txtCargaCantidad.Location = new Point(264, 187);
            txtCargaCantidad.Name = "txtCargaCantidad";
            txtCargaCantidad.Size = new Size(267, 27);
            txtCargaCantidad.TabIndex = 0;
            // 
            // btnConsumir
            // 
            btnConsumir.Location = new Point(232, 229);
            btnConsumir.Name = "btnConsumir";
            btnConsumir.Size = new Size(156, 29);
            btnConsumir.TabIndex = 1;
            btnConsumir.Text = "Consumir Energía";
            btnConsumir.UseVisualStyleBackColor = true;
            btnConsumir.Click += btnConsumir_Click;
            // 
            // btnRecargar
            // 
            btnRecargar.Location = new Point(410, 229);
            btnRecargar.Name = "btnRecargar";
            btnRecargar.Size = new Size(156, 29);
            btnRecargar.TabIndex = 2;
            btnRecargar.Text = "Recargar Batería";
            btnRecargar.UseVisualStyleBackColor = true;
            btnRecargar.Click += btnRecargar_Click;
            // 
            // lblCargarDisplay
            // 
            lblCargarDisplay.AutoSize = true;
            lblCargarDisplay.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCargarDisplay.Location = new Point(317, 86);
            lblCargarDisplay.Name = "lblCargarDisplay";
            lblCargarDisplay.Size = new Size(158, 46);
            lblCargarDisplay.TabIndex = 3;
            lblCargarDisplay.Text = "100.00%";
            lblCargarDisplay.Click += lblCargarDisplay_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblCargarDisplay);
            Controls.Add(btnRecargar);
            Controls.Add(btnConsumir);
            Controls.Add(txtCargaCantidad);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCargaCantidad;
        private Button btnConsumir;
        private Button btnRecargar;
        private Label lblCargarDisplay;
    }
}
