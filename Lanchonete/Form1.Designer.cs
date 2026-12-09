
namespace Lanchonete
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtBxNome = new System.Windows.Forms.TextBox();
            this.lblProduto = new System.Windows.Forms.Label();
            this.cmbProduto = new System.Windows.Forms.ComboBox();
            this.lblQuantidade = new System.Windows.Forms.Label();
            this.txtBxQuantidade = new System.Windows.Forms.TextBox();
            this.grpBxAdicionais = new System.Windows.Forms.GroupBox();
            this.chkBatata = new System.Windows.Forms.CheckBox();
            this.chkRefrigerante = new System.Windows.Forms.CheckBox();
            this.grpBxPagamento = new System.Windows.Forms.GroupBox();
            this.rdBtnCartao = new System.Windows.Forms.RadioButton();
            this.rdBtnDinheiro = new System.Windows.Forms.RadioButton();
            this.rdBtnPix = new System.Windows.Forms.RadioButton();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.txtBxResultado = new System.Windows.Forms.TextBox();
            this.lblRegras = new System.Windows.Forms.Label();
            this.grpBxAdicionais.SuspendLayout();
            this.grpBxPagamento.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(250, 26);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Lanchonete - Pedidos";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(20, 63);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(88, 13);
            this.lblNome.TabIndex = 1;
            this.lblNome.Text = "Nome do cliente:";
            // 
            // txtBxNome
            // 
            this.txtBxNome.Location = new System.Drawing.Point(140, 60);
            this.txtBxNome.Name = "txtBxNome";
            this.txtBxNome.Size = new System.Drawing.Size(300, 20);
            this.txtBxNome.TabIndex = 2;
            // 
            // lblProduto
            // 
            this.lblProduto.AutoSize = true;
            this.lblProduto.Location = new System.Drawing.Point(20, 103);
            this.lblProduto.Name = "lblProduto";
            this.lblProduto.Size = new System.Drawing.Size(47, 13);
            this.lblProduto.TabIndex = 3;
            this.lblProduto.Text = "Produto:";
            // 
            // cmbProduto
            // 
            this.cmbProduto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduto.FormattingEnabled = true;
            this.cmbProduto.Items.AddRange(new object[] {
            "X-Burger - R$ 15,00",
            "X-Salada - R$ 20,00",
            "X-Bacon - R$ 25,00"});
            this.cmbProduto.Location = new System.Drawing.Point(140, 100);
            this.cmbProduto.Name = "cmbProduto";
            this.cmbProduto.Size = new System.Drawing.Size(300, 21);
            this.cmbProduto.TabIndex = 4;
            // 
            // lblQuantidade
            // 
            this.lblQuantidade.AutoSize = true;
            this.lblQuantidade.Location = new System.Drawing.Point(20, 143);
            this.lblQuantidade.Name = "lblQuantidade";
            this.lblQuantidade.Size = new System.Drawing.Size(65, 13);
            this.lblQuantidade.TabIndex = 5;
            this.lblQuantidade.Text = "Quantidade:";
            // 
            // txtBxQuantidade
            // 
            this.txtBxQuantidade.Location = new System.Drawing.Point(140, 140);
            this.txtBxQuantidade.Name = "txtBxQuantidade";
            this.txtBxQuantidade.Size = new System.Drawing.Size(80, 20);
            this.txtBxQuantidade.TabIndex = 6;
            // 
            // grpBxAdicionais
            // 
            this.grpBxAdicionais.Controls.Add(this.chkBatata);
            this.grpBxAdicionais.Controls.Add(this.chkRefrigerante);
            this.grpBxAdicionais.Location = new System.Drawing.Point(20, 180);
            this.grpBxAdicionais.Name = "grpBxAdicionais";
            this.grpBxAdicionais.Size = new System.Drawing.Size(280, 100);
            this.grpBxAdicionais.TabIndex = 7;
            this.grpBxAdicionais.TabStop = false;
            this.grpBxAdicionais.Text = "Adicionais";
            // 
            // chkBatata
            // 
            this.chkBatata.AutoSize = true;
            this.chkBatata.Location = new System.Drawing.Point(15, 60);
            this.chkBatata.Name = "chkBatata";
            this.chkBatata.Size = new System.Drawing.Size(100, 17);
            this.chkBatata.TabIndex = 1;
            this.chkBatata.Text = "Batata frita";
            this.chkBatata.UseVisualStyleBackColor = true;
            // 
            // chkRefrigerante
            // 
            this.chkRefrigerante.AutoSize = true;
            this.chkRefrigerante.Location = new System.Drawing.Point(15, 30);
            this.chkRefrigerante.Name = "chkRefrigerante";
            this.chkRefrigerante.Size = new System.Drawing.Size(150, 17);
            this.chkRefrigerante.TabIndex = 0;
            this.chkRefrigerante.Text = "Refrigerante - R$ 5,00";
            this.chkRefrigerante.UseVisualStyleBackColor = true;
            // 
            // grpBxPagamento
            // 
            this.grpBxPagamento.Controls.Add(this.rdBtnCartao);
            this.grpBxPagamento.Controls.Add(this.rdBtnDinheiro);
            this.grpBxPagamento.Controls.Add(this.rdBtnPix);
            this.grpBxPagamento.Location = new System.Drawing.Point(320, 180);
            this.grpBxPagamento.Name = "grpBxPagamento";
            this.grpBxPagamento.Size = new System.Drawing.Size(300, 100);
            this.grpBxPagamento.TabIndex = 8;
            this.grpBxPagamento.TabStop = false;
            this.grpBxPagamento.Text = "Forma de pagamento";
            // 
            // rdBtnCartao
            // 
            this.rdBtnCartao.AutoSize = true;
            this.rdBtnCartao.Location = new System.Drawing.Point(15, 72);
            this.rdBtnCartao.Name = "rdBtnCartao";
            this.rdBtnCartao.Size = new System.Drawing.Size(120, 17);
            this.rdBtnCartao.TabIndex = 2;
            this.rdBtnCartao.TabStop = true;
            this.rdBtnCartao.Text = "Cartão (sem desconto)";
            this.rdBtnCartao.UseVisualStyleBackColor = true;
            // 
            // rdBtnDinheiro
            // 
            this.rdBtnDinheiro.AutoSize = true;
            this.rdBtnDinheiro.Location = new System.Drawing.Point(15, 47);
            this.rdBtnDinheiro.Name = "rdBtnDinheiro";
            this.rdBtnDinheiro.Size = new System.Drawing.Size(130, 17);
            this.rdBtnDinheiro.TabIndex = 1;
            this.rdBtnDinheiro.TabStop = true;
            this.rdBtnDinheiro.Text = "Dinheiro (sem desconto)";
            this.rdBtnDinheiro.UseVisualStyleBackColor = true;
            // 
            // rdBtnPix
            // 
            this.rdBtnPix.AutoSize = true;
            this.rdBtnPix.Location = new System.Drawing.Point(15, 22);
            this.rdBtnPix.Name = "rdBtnPix";
            this.rdBtnPix.Size = new System.Drawing.Size(100, 17);
            this.rdBtnPix.TabIndex = 0;
            this.rdBtnPix.TabStop = true;
            this.rdBtnPix.Text = "PIX (12% de desconto)";
            this.rdBtnPix.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(20, 295);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(160, 38);
            this.btnCalcular.TabIndex = 9;
            this.btnCalcular.Text = "Calcular Pedido";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(200, 295);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(120, 38);
            this.btnLimpar.TabIndex = 10;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(20, 348);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(58, 13);
            this.lblResultado.TabIndex = 11;
            this.lblResultado.Text = "Resultado:";
            // 
            // txtBxResultado
            // 
            this.txtBxResultado.Location = new System.Drawing.Point(20, 366);
            this.txtBxResultado.Multiline = true;
            this.txtBxResultado.Name = "txtBxResultado";
            this.txtBxResultado.ReadOnly = true;
            this.txtBxResultado.Size = new System.Drawing.Size(600, 100);
            this.txtBxResultado.TabIndex = 12;
            // 
            // lblRegras
            // 
            this.lblRegras.Location = new System.Drawing.Point(20, 478);
            this.lblRegras.Name = "lblRegras";
            this.lblRegras.Size = new System.Drawing.Size(600, 50);
            this.lblRegras.TabIndex = 13;
            this.lblRegras.Text = "label1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 540);
            this.Controls.Add(this.lblRegras);
            this.Controls.Add(this.txtBxResultado);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.grpBxPagamento);
            this.Controls.Add(this.grpBxAdicionais);
            this.Controls.Add(this.txtBxQuantidade);
            this.Controls.Add(this.lblQuantidade);
            this.Controls.Add(this.cmbProduto);
            this.Controls.Add(this.lblProduto);
            this.Controls.Add(this.txtBxNome);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lanchonete";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpBxAdicionais.ResumeLayout(false);
            this.grpBxAdicionais.PerformLayout();
            this.grpBxPagamento.ResumeLayout(false);
            this.grpBxPagamento.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtBxNome;
        private System.Windows.Forms.Label lblProduto;
        private System.Windows.Forms.ComboBox cmbProduto;
        private System.Windows.Forms.Label lblQuantidade;
        private System.Windows.Forms.TextBox txtBxQuantidade;
        private System.Windows.Forms.GroupBox grpBxAdicionais;
        private System.Windows.Forms.CheckBox chkBatata;
        private System.Windows.Forms.CheckBox chkRefrigerante;
        private System.Windows.Forms.GroupBox grpBxPagamento;
        private System.Windows.Forms.RadioButton rdBtnCartao;
        private System.Windows.Forms.RadioButton rdBtnDinheiro;
        private System.Windows.Forms.RadioButton rdBtnPix;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.TextBox txtBxResultado;
        private System.Windows.Forms.Label lblRegras;
    }
}
