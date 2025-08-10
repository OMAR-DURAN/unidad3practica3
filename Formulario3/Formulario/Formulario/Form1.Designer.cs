namespace Formulario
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
            txtValorEntrada = new TextBox();
            cbUnidadEntrada = new ComboBox();
            cbUnidadSalida = new ComboBox();
            btnConvertir = new Button();
            txtValorSalida = new TextBox();
            SuspendLayout();
            // 
            // txtValorEntrada
            // 
            txtValorEntrada.Location = new Point(105, 69);
            txtValorEntrada.Margin = new Padding(3, 4, 3, 4);
            txtValorEntrada.Name = "txtValorEntrada";
            txtValorEntrada.Size = new Size(114, 27);
            txtValorEntrada.TabIndex = 0;
            txtValorEntrada.TextChanged += txtValorEntrada_TextChanged;
            // 
            // cbUnidadEntrada
            // 
            cbUnidadEntrada.FormattingEnabled = true;
            cbUnidadEntrada.Location = new Point(256, 69);
            cbUnidadEntrada.Margin = new Padding(3, 4, 3, 4);
            cbUnidadEntrada.Name = "cbUnidadEntrada";
            cbUnidadEntrada.Size = new Size(138, 28);
            cbUnidadEntrada.TabIndex = 1;
            // 
            // cbUnidadSalida
            // 
            cbUnidadSalida.FormattingEnabled = true;
            cbUnidadSalida.Location = new Point(425, 69);
            cbUnidadSalida.Margin = new Padding(3, 4, 3, 4);
            cbUnidadSalida.Name = "cbUnidadSalida";
            cbUnidadSalida.Size = new Size(138, 28);
            cbUnidadSalida.TabIndex = 2;
            // 
            // btnConvertir
            // 
            btnConvertir.Location = new Point(372, 137);
            btnConvertir.Margin = new Padding(3, 4, 3, 4);
            btnConvertir.Name = "btnConvertir";
            btnConvertir.Size = new Size(86, 31);
            btnConvertir.TabIndex = 3;
            btnConvertir.Text = "Convertir";
            btnConvertir.UseVisualStyleBackColor = true;
            btnConvertir.Click += btnConvertir_Click;
            // 
            // txtValorSalida
            // 
            txtValorSalida.Location = new Point(190, 137);
            txtValorSalida.Margin = new Padding(3, 4, 3, 4);
            txtValorSalida.Name = "txtValorSalida";
            txtValorSalida.ReadOnly = true;
            txtValorSalida.Size = new Size(114, 27);
            txtValorSalida.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 600);
            Controls.Add(txtValorSalida);
            Controls.Add(btnConvertir);
            Controls.Add(cbUnidadSalida);
            Controls.Add(cbUnidadEntrada);
            Controls.Add(txtValorEntrada);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtValorEntrada;
        private ComboBox cbUnidadEntrada;
        private ComboBox cbUnidadSalida;
        private Button btnConvertir;
        private TextBox txtValorSalida;
    }
}
