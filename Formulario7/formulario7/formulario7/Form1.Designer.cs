namespace formulario7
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
            label1 = new Label();
            txtInicio = new TextBox();
            label2 = new Label();
            txtFin = new TextBox();
            btnGenerar = new Button();
            listBoxPrimos = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(126, 32);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "Inicio";
            // 
            // txtInicio
            // 
            txtInicio.Location = new Point(126, 70);
            txtInicio.Margin = new Padding(3, 4, 3, 4);
            txtInicio.Name = "txtInicio";
            txtInicio.Size = new Size(114, 27);
            txtInicio.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(124, 131);
            label2.Name = "label2";
            label2.Size = new Size(31, 20);
            label2.TabIndex = 2;
            label2.Text = "Fin:";
            // 
            // txtFin
            // 
            txtFin.Location = new Point(126, 178);
            txtFin.Margin = new Padding(3, 4, 3, 4);
            txtFin.Name = "txtFin";
            txtFin.Size = new Size(114, 27);
            txtFin.TabIndex = 3;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(136, 255);
            btnGenerar.Margin = new Padding(3, 4, 3, 4);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(86, 31);
            btnGenerar.TabIndex = 4;
            btnGenerar.Text = "Generar primos";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // listBoxPrimos
            // 
            listBoxPrimos.FormattingEnabled = true;
            listBoxPrimos.Location = new Point(103, 339);
            listBoxPrimos.Margin = new Padding(3, 4, 3, 4);
            listBoxPrimos.Name = "listBoxPrimos";
            listBoxPrimos.Size = new Size(137, 144);
            listBoxPrimos.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(459, 600);
            Controls.Add(listBoxPrimos);
            Controls.Add(btnGenerar);
            Controls.Add(txtFin);
            Controls.Add(label2);
            Controls.Add(txtInicio);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtInicio;
        private Label label2;
        private TextBox txtFin;
        private Button btnGenerar;
        private ListBox listBoxPrimos;
    }
}
