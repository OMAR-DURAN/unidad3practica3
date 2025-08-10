namespace Formulario4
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
            txtPalabra = new TextBox();
            btnVerificar = new Button();
            SuspendLayout();
            // 
            // txtPalabra
            // 
            txtPalabra.Location = new Point(181, 106);
            txtPalabra.Margin = new Padding(3, 4, 3, 4);
            txtPalabra.Name = "txtPalabra";
            txtPalabra.Size = new Size(114, 27);
            txtPalabra.TabIndex = 0;
            // 
            // btnVerificar
            // 
            btnVerificar.Location = new Point(181, 170);
            btnVerificar.Margin = new Padding(3, 4, 3, 4);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(86, 31);
            btnVerificar.TabIndex = 1;
            btnVerificar.Text = "Verificar Palíndromo";
            btnVerificar.UseVisualStyleBackColor = true;
            btnVerificar.Click += btnVerificar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 600);
            Controls.Add(btnVerificar);
            Controls.Add(txtPalabra);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPalabra;
        private Button btnVerificar;
    }
}
