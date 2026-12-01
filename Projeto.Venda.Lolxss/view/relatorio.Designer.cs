namespace Projeto.Venda.Lolxss.view
{
    partial class relatorio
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
            mes = new TextBox();
            ano = new TextBox();
            gerarrelatorio = new Button();
            lblmes = new Label();
            lblano = new Label();
            SuspendLayout();
            // 
            // mes
            // 
            mes.Location = new Point(197, 129);
            mes.Name = "mes";
            mes.Size = new Size(68, 23);
            mes.TabIndex = 0;
            // 
            // ano
            // 
            ano.Location = new Point(401, 129);
            ano.Name = "ano";
            ano.Size = new Size(77, 23);
            ano.TabIndex = 1;
            // 
            // gerarrelatorio
            // 
            gerarrelatorio.Location = new Point(288, 187);
            gerarrelatorio.Name = "gerarrelatorio";
            gerarrelatorio.Size = new Size(75, 23);
            gerarrelatorio.TabIndex = 2;
            gerarrelatorio.Text = "gerar";
            gerarrelatorio.UseVisualStyleBackColor = true;
            gerarrelatorio.Click += gerarrelatorio_Click;
            // 
            // lblmes
            // 
            lblmes.AutoSize = true;
            lblmes.Location = new Point(224, 137);
            lblmes.Name = "lblmes";
            lblmes.Size = new Size(10, 15);
            lblmes.TabIndex = 3;
            lblmes.Text = ".";
            // 
            // lblano
            // 
            lblano.AutoSize = true;
            lblano.Location = new Point(434, 137);
            lblano.Name = "lblano";
            lblano.Size = new Size(10, 15);
            lblano.TabIndex = 4;
            lblano.Text = ".";
            // 
            // relatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblano);
            Controls.Add(lblmes);
            Controls.Add(gerarrelatorio);
            Controls.Add(ano);
            Controls.Add(mes);
            Name = "relatorio";
            Text = "relatorio";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox mes;
        private TextBox ano;
        private Button gerarrelatorio;
        private Label lblmes;
        private Label lblano;
    }
}