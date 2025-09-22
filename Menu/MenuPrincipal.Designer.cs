namespace Controle_de_Estoque
{
    partial class MenuPrincipal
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
            gpbCadastrarProduto = new GroupBox();
            lblTipoDeProduto = new Label();
            txtTipoDeProduto = new TextBox();
            rdbBloqueado = new RadioButton();
            rdbLiberado = new RadioButton();
            lblStatus = new Label();
            btnCancelar = new Button();
            lblPreco = new Label();
            lblQuantidade = new Label();
            lblNome = new Label();
            txtPreco = new TextBox();
            txtQuantidade = new TextBox();
            txtNome = new TextBox();
            btnAdicionar = new Button();
            btnProximo = new Button();
            gpbCadastrarProduto.SuspendLayout();
            SuspendLayout();
            // 
            // gpbCadastrarProduto
            // 
            gpbCadastrarProduto.Controls.Add(lblTipoDeProduto);
            gpbCadastrarProduto.Controls.Add(txtTipoDeProduto);
            gpbCadastrarProduto.Controls.Add(rdbBloqueado);
            gpbCadastrarProduto.Controls.Add(rdbLiberado);
            gpbCadastrarProduto.Controls.Add(lblStatus);
            gpbCadastrarProduto.Controls.Add(btnCancelar);
            gpbCadastrarProduto.Controls.Add(lblPreco);
            gpbCadastrarProduto.Controls.Add(lblQuantidade);
            gpbCadastrarProduto.Controls.Add(lblNome);
            gpbCadastrarProduto.Controls.Add(txtPreco);
            gpbCadastrarProduto.Controls.Add(txtQuantidade);
            gpbCadastrarProduto.Controls.Add(txtNome);
            gpbCadastrarProduto.Controls.Add(btnAdicionar);
            gpbCadastrarProduto.Location = new Point(93, 47);
            gpbCadastrarProduto.Name = "gpbCadastrarProduto";
            gpbCadastrarProduto.Size = new Size(703, 291);
            gpbCadastrarProduto.TabIndex = 0;
            gpbCadastrarProduto.TabStop = false;
            gpbCadastrarProduto.Text = "Cadastrar Produto";
            // 
            // lblTipoDeProduto
            // 
            lblTipoDeProduto.AutoSize = true;
            lblTipoDeProduto.Location = new Point(31, 196);
            lblTipoDeProduto.Name = "lblTipoDeProduto";
            lblTipoDeProduto.Size = new Size(121, 20);
            lblTipoDeProduto.TabIndex = 14;
            lblTipoDeProduto.Text = "Tipo do Produto:";
            // 
            // txtTipoDeProduto
            // 
            txtTipoDeProduto.BorderStyle = BorderStyle.FixedSingle;
            txtTipoDeProduto.Location = new Point(158, 196);
            txtTipoDeProduto.Name = "txtTipoDeProduto";
            txtTipoDeProduto.Size = new Size(154, 27);
            txtTipoDeProduto.TabIndex = 13;
            // 
            // rdbBloqueado
            // 
            rdbBloqueado.AutoSize = true;
            rdbBloqueado.Location = new Point(533, 134);
            rdbBloqueado.Name = "rdbBloqueado";
            rdbBloqueado.Size = new Size(103, 24);
            rdbBloqueado.TabIndex = 12;
            rdbBloqueado.TabStop = true;
            rdbBloqueado.Text = "Bloqueado";
            rdbBloqueado.UseVisualStyleBackColor = true;
            // 
            // rdbLiberado
            // 
            rdbLiberado.AutoSize = true;
            rdbLiberado.Location = new Point(428, 134);
            rdbLiberado.Name = "rdbLiberado";
            rdbLiberado.Size = new Size(89, 24);
            rdbLiberado.TabIndex = 11;
            rdbLiberado.TabStop = true;
            rdbLiberado.Text = "Liberado";
            rdbLiberado.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(498, 102);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(52, 20);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Status:";
            // 
            // btnCancelar
            // 
            btnCancelar.FlatStyle = FlatStyle.System;
            btnCancelar.Location = new Point(569, 232);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Location = new Point(34, 149);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(49, 20);
            lblPreco.TabIndex = 5;
            lblPreco.Text = "Preço:";
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Location = new Point(34, 104);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(90, 20);
            lblQuantidade.TabIndex = 4;
            lblQuantidade.Text = "Quantidade:";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(34, 55);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(53, 20);
            lblNome.TabIndex = 3;
            lblNome.Text = "Nome:";
            // 
            // txtPreco
            // 
            txtPreco.BorderStyle = BorderStyle.FixedSingle;
            txtPreco.Location = new Point(129, 146);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(140, 27);
            txtPreco.TabIndex = 2;
            // 
            // txtQuantidade
            // 
            txtQuantidade.BorderStyle = BorderStyle.FixedSingle;
            txtQuantidade.Location = new Point(129, 101);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(85, 27);
            txtQuantidade.TabIndex = 1;
            // 
            // txtNome
            // 
            txtNome.BorderStyle = BorderStyle.FixedSingle;
            txtNome.Location = new Point(129, 52);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(265, 27);
            txtNome.TabIndex = 0;
            // 
            // btnAdicionar
            // 
            btnAdicionar.FlatStyle = FlatStyle.System;
            btnAdicionar.Location = new Point(454, 232);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(94, 29);
            btnAdicionar.TabIndex = 6;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // btnProximo
            // 
            btnProximo.FlatStyle = FlatStyle.System;
            btnProximo.Location = new Point(712, 383);
            btnProximo.Name = "btnProximo";
            btnProximo.Size = new Size(128, 38);
            btnProximo.TabIndex = 7;
            btnProximo.Text = "Próxima Tela";
            btnProximo.UseVisualStyleBackColor = true;
            btnProximo.Click += btnProximo_Click;
            // 
            // MenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(886, 458);
            Controls.Add(btnProximo);
            Controls.Add(gpbCadastrarProduto);
            Name = "MenuPrincipal";
            Text = "Form_MenuPrincipal";
            gpbCadastrarProduto.ResumeLayout(false);
            gpbCadastrarProduto.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gpbCadastrarProduto;
        private Label lblPreco;
        private Label lblQuantidade;
        private Label lblNome;
        private TextBox txtPreco;
        private TextBox txtQuantidade;
        private TextBox txtNome;
        private Button btnCancelar;
        private Button btnAdicionar;
        private RadioButton rdbBloqueado;
        private RadioButton rdbLiberado;
        private Label lblStatus;
        private Label lblTipoDeProduto;
        private TextBox txtTipoDeProduto;
        private Button btnProximo;
    }
}
