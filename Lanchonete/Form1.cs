using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lanchonete
{
    public partial class Form1 : Form
    {
        // RA do aluno: 04723-007
        const string RA = "04723-007";
        const int PENULTIMO_DIGITO_RA = 0;
        const int ULTIMO_DIGITO_RA = 7;

        // valores dos adicionais
        const decimal VALOR_REFRIGERANTE = 5;
        const decimal VALOR_BATATA = 8 + PENULTIMO_DIGITO_RA;   // 8 + penúltimo dígito

        // preços na mesma ordem do ComboBox: X-Burger, X-Salada, X-Bacon
        decimal[] precos = { 15, 20, 25 };

        CultureInfo pt = new CultureInfo("pt-BR");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // mostra o RA e as regras individuais na tela
            chkBatata.Text = "Batata frita - " + VALOR_BATATA.ToString("C2", pt);
            rdBtnPix.Text = "PIX (" + (5 + ULTIMO_DIGITO_RA) + "% de desconto)";
            lblRegras.Text = "RA utilizado: " + RA + "\n" +
                "Batata frita: R$ 8,00 + penúltimo dígito (" + PENULTIMO_DIGITO_RA + ") = " + VALOR_BATATA.ToString("C2", pt) + "\n" +
                "PIX: 5% + último dígito (" + ULTIMO_DIGITO_RA + ") = " + (5 + ULTIMO_DIGITO_RA) + "% de desconto";
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // ---------- validações ----------
            string nome = txtBxNome.Text.Trim();
            if (nome == "")
            {
                MessageBox.Show("Informe o nome do cliente.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBxNome.Focus();
                return;
            }

            if (cmbProduto.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um produto.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProduto.Focus();
                return;
            }

            int quantidade;
            if (!int.TryParse(txtBxQuantidade.Text, out quantidade) || quantidade <= 0)
            {
                MessageBox.Show("Informe uma quantidade válida (número inteiro maior que zero).", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBxQuantidade.Focus();
                return;
            }

            if (!rdBtnPix.Checked && !rdBtnDinheiro.Checked && !rdBtnCartao.Checked)
            {
                MessageBox.Show("Selecione a forma de pagamento.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ---------- cálculo do pedido ----------
            decimal valorUnitario = precos[cmbProduto.SelectedIndex];
            decimal subtotal = valorUnitario * quantidade;

            // adicionais (cobrados uma vez só, não multiplica pela quantidade)
            if (chkRefrigerante.Checked)
            {
                subtotal = subtotal + VALOR_REFRIGERANTE;
            }
            if (chkBatata.Checked)
            {
                subtotal = subtotal + VALOR_BATATA;
            }

            // desconto: só PIX tem (5% + último dígito do RA)
            decimal percentualDesconto = 0;
            if (rdBtnPix.Checked)
            {
                percentualDesconto = 5 + ULTIMO_DIGITO_RA;
            }

            decimal desconto = subtotal * (percentualDesconto / 100);
            decimal total = subtotal - desconto;

            // ---------- resultado ----------
            txtBxResultado.Text =
                "Cliente: " + nome + Environment.NewLine +
                "Subtotal: " + subtotal.ToString("C2", pt) + Environment.NewLine +
                "Desconto (" + percentualDesconto + "%): " + desconto.ToString("C2", pt) + Environment.NewLine +
                "Valor final: " + total.ToString("C2", pt);
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtBxNome.Text = "";
            cmbProduto.SelectedIndex = -1;
            txtBxQuantidade.Text = "";
            chkRefrigerante.Checked = false;
            chkBatata.Checked = false;
            rdBtnPix.Checked = false;
            rdBtnDinheiro.Checked = false;
            rdBtnCartao.Checked = false;
            txtBxResultado.Text = "";
            txtBxNome.Focus();
        }
    }
}
