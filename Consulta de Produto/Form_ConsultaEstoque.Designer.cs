namespace Controle_de_Estoque.Consulta_de_Produto
{
    partial class Form_ConsultaEstoque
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
            dgvConsulta = new DataGridView();
            gpbConsultaEstoque = new GroupBox();
            lblTipoProduto = new Label();
            txtTipoProduto = new TextBox();
            btnLimpar = new Button();
            btnFiltrar = new Button();
            chkStatus = new CheckBox();
            lblPreco = new Label();
            lblQuantidade = new Label();
            lblNome = new Label();
            lblCodigo = new Label();
            txtPreco = new TextBox();
            txtQuantidade = new TextBox();
            txtNome = new TextBox();
            txtCodigo = new TextBox();
            btnVoltar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvConsulta).BeginInit();
            gpbConsultaEstoque.SuspendLayout();
            SuspendLayout();
            // 
            // dgvConsulta
            // 
            dgvConsulta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsulta.Location = new Point(150, 221);
            dgvConsulta.Name = "dgvConsulta";
            dgvConsulta.RowHeadersWidth = 51;
            dgvConsulta.ScrollBars = ScrollBars.Vertical;
            dgvConsulta.Size = new Size(802, 266);
            dgvConsulta.TabIndex = 0;
            // 
            // gpbConsultaEstoque
            // 
            gpbConsultaEstoque.Controls.Add(lblTipoProduto);
            gpbConsultaEstoque.Controls.Add(txtTipoProduto);
            gpbConsultaEstoque.Controls.Add(btnLimpar);
            gpbConsultaEstoque.Controls.Add(btnFiltrar);
            gpbConsultaEstoque.Controls.Add(chkStatus);
            gpbConsultaEstoque.Controls.Add(lblPreco);
            gpbConsultaEstoque.Controls.Add(lblQuantidade);
            gpbConsultaEstoque.Controls.Add(lblNome);
            gpbConsultaEstoque.Controls.Add(lblCodigo);
            gpbConsultaEstoque.Controls.Add(txtPreco);
            gpbConsultaEstoque.Controls.Add(txtQuantidade);
            gpbConsultaEstoque.Controls.Add(txtNome);
            gpbConsultaEstoque.Controls.Add(txtCodigo);
            gpbConsultaEstoque.Location = new Point(165, 28);
            gpbConsultaEstoque.Name = "gpbConsultaEstoque";
            gpbConsultaEstoque.Size = new Size(768, 175);
            gpbConsultaEstoque.TabIndex = 1;
            gpbConsultaEstoque.TabStop = false;
            gpbConsultaEstoque.Text = "Consulta Estoque";
            // 
            // lblTipoProduto
            // 
            lblTipoProduto.AutoSize = true;
            lblTipoProduto.Location = new Point(375, 26);
            lblTipoProduto.Name = "lblTipoProduto";
            lblTipoProduto.Size = new Size(96, 20);
            lblTipoProduto.TabIndex = 12;
            lblTipoProduto.Text = "Tipo Produto";
            // 
            // txtTipoProduto
            // 
            txtTipoProduto.Location = new Point(375, 49);
            txtTipoProduto.Name = "txtTipoProduto";
            txtTipoProduto.Size = new Size(125, 27);
            txtTipoProduto.TabIndex = 11;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(654, 126);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(94, 29);
            btnLimpar.TabIndex = 10;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(532, 126);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(94, 29);
            btnFiltrar.TabIndex = 9;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // chkStatus
            // 
            chkStatus.AutoSize = true;
            chkStatus.CheckAlign = ContentAlignment.BottomCenter;
            chkStatus.Location = new Point(409, 100);
            chkStatus.Name = "chkStatus";
            chkStatus.RightToLeft = RightToLeft.Yes;
            chkStatus.Size = new Size(53, 41);
            chkStatus.TabIndex = 8;
            chkStatus.Text = "Status";
            chkStatus.TextAlign = ContentAlignment.MiddleCenter;
            chkStatus.UseVisualStyleBackColor = true;
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Location = new Point(220, 100);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(46, 20);
            lblPreco.TabIndex = 7;
            lblPreco.Text = "Preço";
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Location = new Point(220, 26);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(87, 20);
            lblQuantidade.TabIndex = 6;
            lblQuantidade.Text = "Quantidade";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(29, 100);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(50, 20);
            lblNome.TabIndex = 5;
            lblNome.Text = "Nome";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(29, 26);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(58, 20);
            lblCodigo.TabIndex = 4;
            lblCodigo.Text = "Código";
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(220, 126);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(125, 27);
            txtPreco.TabIndex = 3;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(220, 49);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(125, 27);
            txtQuantidade.TabIndex = 2;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(29, 126);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(125, 27);
            txtNome.TabIndex = 1;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(29, 49);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 0;
            // 
            // btnVoltar
            // 
            btnVoltar.FlatStyle = FlatStyle.System;
            btnVoltar.Location = new Point(948, 518);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(128, 38);
            btnVoltar.TabIndex = 18;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // Form_ConsultaEstoque
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1110, 584);
            Controls.Add(btnVoltar);
            Controls.Add(gpbConsultaEstoque);
            Controls.Add(dgvConsulta);
            Name = "Form_ConsultaEstoque";
            Text = "Consulta Estoque";
            Load += Form_ConsultaEstoque_Load;
            ((System.ComponentModel.ISupportInitialize)dgvConsulta).EndInit();
            gpbConsultaEstoque.ResumeLayout(false);
            gpbConsultaEstoque.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvConsulta;
        private GroupBox gpbConsultaEstoque;
        private Label lblPreco;
        private Label lblQuantidade;
        private Label lblNome;
        private Label lblCodigo;
        private TextBox txtPreco;
        private TextBox txtQuantidade;
        private TextBox txtNome;
        private TextBox txtCodigo;
        private Button btnFiltrar;
        private CheckBox chkStatus;
        private Button btnLimpar;
        private Label lblTipoProduto;
        private TextBox txtTipoProduto;
        private Button btnVoltar;
    }
}