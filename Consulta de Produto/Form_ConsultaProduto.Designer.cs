namespace Controle_de_Estoque.Consulta_de_Produto
{
    partial class Form_ConsultaProduto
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
            tableLayoutPanel1 = new TableLayoutPanel();
            label14 = new Label();
            label12 = new Label();
            label7 = new Label();
            label10 = new Label();
            label8 = new Label();
            label5 = new Label();
            label4 = new Label();
            fontDialog1 = new FontDialog();
            groupBox1 = new GroupBox();
            btnExcluir = new Button();
            btnConsultar = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            lblStatus = new Label();
            lblPreco = new Label();
            lblQuantidade = new Label();
            lblTipoDeProduto = new Label();
            lblNome = new Label();
            lblCodigo = new Label();
            lblU_M = new Label();
            tableLayoutPanel1.SuspendLayout();
            groupBox1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 7;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.2742167F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.5361862F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.8379192F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.8379192F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.8379192F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.8379192F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.8379192F));
            tableLayoutPanel1.Controls.Add(label14, 6, 0);
            tableLayoutPanel1.Controls.Add(label12, 5, 0);
            tableLayoutPanel1.Controls.Add(label7, 4, 0);
            tableLayoutPanel1.Controls.Add(label10, 3, 0);
            tableLayoutPanel1.Controls.Add(label8, 2, 0);
            tableLayoutPanel1.Controls.Add(label5, 1, 0);
            tableLayoutPanel1.Controls.Add(label4, 0, 0);
            tableLayoutPanel1.Location = new Point(70, 273);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.5829144F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.5829144F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.5829144F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.7504158F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.7504177F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.7504177F));
            tableLayoutPanel1.Size = new Size(977, 336);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Dock = DockStyle.Fill;
            label14.Location = new Point(851, 0);
            label14.Name = "label14";
            label14.Size = new Size(123, 55);
            label14.TabIndex = 12;
            label14.Text = "Status";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Dock = DockStyle.Fill;
            label12.Location = new Point(726, 0);
            label12.Name = "label12";
            label12.Size = new Size(119, 55);
            label12.TabIndex = 11;
            label12.Text = "Preço";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Location = new Point(601, 0);
            label7.Name = "label7";
            label7.Size = new Size(119, 55);
            label7.TabIndex = 10;
            label7.Text = "Qtde";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Dock = DockStyle.Fill;
            label10.Location = new Point(476, 0);
            label10.Name = "label10";
            label10.Size = new Size(119, 55);
            label10.TabIndex = 8;
            label10.Text = "Tipo do Produto";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Location = new Point(351, 0);
            label8.Name = "label8";
            label8.Size = new Size(119, 55);
            label8.TabIndex = 2;
            label8.Text = "U.M";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Location = new Point(122, 0);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.Yes;
            label5.Size = new Size(223, 55);
            label5.TabIndex = 1;
            label5.Text = "Nome";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(3, 0);
            label4.Name = "label4";
            label4.Size = new Size(113, 55);
            label4.TabIndex = 0;
            label4.Text = "Código";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnExcluir);
            groupBox1.Controls.Add(btnConsultar);
            groupBox1.Controls.Add(tableLayoutPanel2);
            groupBox1.Location = new Point(51, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1018, 243);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(902, 196);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(94, 29);
            btnExcluir.TabIndex = 7;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(790, 196);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(94, 29);
            btnConsultar.TabIndex = 6;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 7;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.0336914F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27.7978363F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.0336952F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.0336952F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.0336952F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.0336952F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.0336952F));
            tableLayoutPanel2.Controls.Add(lblStatus, 6, 0);
            tableLayoutPanel2.Controls.Add(lblPreco, 5, 0);
            tableLayoutPanel2.Controls.Add(lblQuantidade, 4, 0);
            tableLayoutPanel2.Controls.Add(lblTipoDeProduto, 3, 0);
            tableLayoutPanel2.Controls.Add(lblU_M, 2, 0);
            tableLayoutPanel2.Controls.Add(lblNome, 1, 0);
            tableLayoutPanel2.Controls.Add(lblCodigo, 0, 0);
            tableLayoutPanel2.Location = new Point(32, 42);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(932, 125);
            tableLayoutPanel2.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Location = new Point(822, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(107, 62);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Dock = DockStyle.Fill;
            lblPreco.Location = new Point(710, 0);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(106, 62);
            lblPreco.TabIndex = 10;
            lblPreco.Text = "Preço";
            lblPreco.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Dock = DockStyle.Fill;
            lblQuantidade.Location = new Point(598, 0);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(106, 62);
            lblQuantidade.TabIndex = 9;
            lblQuantidade.Text = "Qtde";
            lblQuantidade.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTipoDeProduto
            // 
            lblTipoDeProduto.AutoSize = true;
            lblTipoDeProduto.Dock = DockStyle.Fill;
            lblTipoDeProduto.Location = new Point(486, 0);
            lblTipoDeProduto.Name = "lblTipoDeProduto";
            lblTipoDeProduto.Size = new Size(106, 62);
            lblTipoDeProduto.TabIndex = 7;
            lblTipoDeProduto.Text = "Tipo do Produto";
            lblTipoDeProduto.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Dock = DockStyle.Fill;
            lblNome.Location = new Point(115, 0);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(253, 62);
            lblNome.TabIndex = 5;
            lblNome.Text = "Nome";
            lblNome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Dock = DockStyle.Fill;
            lblCodigo.Location = new Point(3, 0);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(106, 62);
            lblCodigo.TabIndex = 4;
            lblCodigo.Text = "Código";
            lblCodigo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblU_M
            // 
            lblU_M.AutoSize = true;
            lblU_M.Dock = DockStyle.Fill;
            lblU_M.Location = new Point(374, 0);
            lblU_M.Name = "lblU_M";
            lblU_M.Size = new Size(106, 62);
            lblU_M.TabIndex = 6;
            lblU_M.Text = "U.M.";
            lblU_M.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form_ConsultaProduto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1122, 672);
            Controls.Add(groupBox1);
            Controls.Add(tableLayoutPanel1);
            Name = "Form_ConsultaProduto";
            Text = "Form_ConsultaProduto";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label label8;
        private Label label5;
        private Label label4;
        private FontDialog fontDialog1;
        private GroupBox groupBox1;
        private Button btnExcluir;
        private Button btnConsultar;
        private TableLayoutPanel tableLayoutPanel2;
        private Label lblQuantidade;
        private Label lblTipoDeProduto;
        private Label lblNome;
        private Label lblCodigo;
        private Label label10;
        private Label label7;
        private Label label12;
        private Label lblPreco;
        private Label label14;
        private Label lblStatus;
        private Label lblU_M;
    }
}