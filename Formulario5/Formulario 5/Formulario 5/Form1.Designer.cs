namespace Formulario_5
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
            mtxtNumero = new MaskedTextBox();
            btnVerificarPrimo = new Button();
            SuspendLayout();
            // 
            // mtxtNumero
            // 
            mtxtNumero.Location = new Point(146, 103);
            mtxtNumero.Margin = new Padding(3, 4, 3, 4);
            mtxtNumero.Mask = "00000";
            mtxtNumero.Name = "mtxtNumero";
            mtxtNumero.Size = new Size(166, 27);
            mtxtNumero.TabIndex = 0;
            // 
            // btnVerificarPrimo
            // 
            btnVerificarPrimo.Location = new Point(160, 192);
            btnVerificarPrimo.Margin = new Padding(3, 4, 3, 4);
            btnVerificarPrimo.Name = "btnVerificarPrimo";
            btnVerificarPrimo.Size = new Size(153, 31);
            btnVerificarPrimo.TabIndex = 1;
            btnVerificarPrimo.Text = "Verificar si es Primo";
            btnVerificarPrimo.UseVisualStyleBackColor = true;
            btnVerificarPrimo.Click += btnVerificarPrimo_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(558, 600);
            Controls.Add(btnVerificarPrimo);
            Controls.Add(mtxtNumero);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaskedTextBox mtxtNumero;
        private Button btnVerificarPrimo;
    }
}
