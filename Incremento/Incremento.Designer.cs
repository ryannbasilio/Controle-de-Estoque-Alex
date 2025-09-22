namespace Controle_de_Estoque
{
    partial class Incremento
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
            groupBox1 = new GroupBox();
            btnExcluir = new Button();
            btnConcluir = new Button();
            rdbntDecremento = new RadioButton();
            rdbtnIncremento = new RadioButton();
            lblQuantidade = new Label();
            lblNome = new Label();
            txtQuantidade = new TextBox();
            txtNome = new TextBox();
            btnVoltar = new Button();
            btnProximo = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnExcluir);
            groupBox1.Controls.Add(btnConcluir);
            groupBox1.Controls.Add(rdbntDecremento);
            groupBox1.Controls.Add(rdbtnIncremento);
            groupBox1.Controls.Add(lblQuantidade);
            groupBox1.Controls.Add(lblNome);
            groupBox1.Controls.Add(txtQuantidade);
            groupBox1.Controls.Add(txtNome);
            groupBox1.Location = new Point(86, 33);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(620, 316);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // btnExcluir
            // 
            btnExcluir.FlatStyle = FlatStyle.System;
            btnExcluir.Location = new Point(461, 259);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(135, 37);
            btnExcluir.TabIndex = 23;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnConcluir
            // 
            btnConcluir.FlatStyle = FlatStyle.System;
            btnConcluir.Location = new Point(304, 259);
            btnConcluir.Name = "btnConcluir";
            btnConcluir.Size = new Size(135, 37);
            btnConcluir.TabIndex = 22;
            btnConcluir.Text = "Concluir";
            btnConcluir.UseVisualStyleBackColor = true;
            btnConcluir.Click += btnConcluir_Click;
            // 
            // rdbntDecremento
            // 
            rdbntDecremento.AutoSize = true;
            rdbntDecremento.Location = new Point(395, 201);
            rdbntDecremento.Name = "rdbntDecremento";
            rdbntDecremento.Size = new Size(116, 24);
            rdbntDecremento.TabIndex = 21;
            rdbntDecremento.TabStop = true;
            rdbntDecremento.Text = "Decremento ";
            rdbntDecremento.UseVisualStyleBackColor = true;
            // 
            // rdbtnIncremento
            // 
            rdbtnIncremento.AutoSize = true;
            rdbtnIncremento.Location = new Point(128, 201);
            rdbtnIncremento.Name = "rdbtnIncremento";
            rdbtnIncremento.Size = new Size(105, 24);
            rdbtnIncremento.TabIndex = 20;
            rdbtnIncremento.TabStop = true;
            rdbtnIncremento.Text = "Incremento";
            rdbtnIncremento.UseVisualStyleBackColor = true;
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Location = new Point(104, 129);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(90, 20);
            lblQuantidade.TabIndex = 18;
            lblQuantidade.Text = "Quantidade:";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(105, 70);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(53, 20);
            lblNome.TabIndex = 17;
            lblNome.Text = "Nome:";
            // 
            // txtQuantidade
            // 
            txtQuantidade.BorderStyle = BorderStyle.FixedSingle;
            txtQuantidade.Location = new Point(200, 127);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(124, 27);
            txtQuantidade.TabIndex = 16;
            // 
            // txtNome
            // 
            txtNome.BorderStyle = BorderStyle.FixedSingle;
            txtNome.Location = new Point(200, 67);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(265, 27);
            txtNome.TabIndex = 14;
            // 
            // btnVoltar
            // 
            btnVoltar.FlatStyle = FlatStyle.System;
            btnVoltar.Location = new Point(499, 389);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(128, 38);
            btnVoltar.TabIndex = 17;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // btnProximo
            // 
            btnProximo.FlatStyle = FlatStyle.System;
            btnProximo.Location = new Point(645, 389);
            btnProximo.Name = "btnProximo";
            btnProximo.Size = new Size(128, 38);
            btnProximo.TabIndex = 18;
            btnProximo.Text = "Próxima Tela";
            btnProximo.UseVisualStyleBackColor = true;
            btnProximo.Click += btnProximo_Click;
            // 
            // Incremento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 459);
            Controls.Add(btnProximo);
            Controls.Add(btnVoltar);
            Controls.Add(groupBox1);
            Name = "Incremento";
            Text = "Form_Incremento";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private RadioButton rdbntDecremento;
        private RadioButton rdbtnIncremento;
        private Label lblQuantidade;
        private Label lblNome;
        private TextBox txtQuantidade;
        private TextBox txtNome;
        private Button btnExcluir;
        private Button btnConcluir;
        private Button btnVoltar;
        private Button btnProximo;
    }
}