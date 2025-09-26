using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ControleEstoqueWinForms;

namespace ControleEstoqueWinForm
{
    public partial class FormCadastro : Form
    {
        public Produto ProdutoCriado { get; private set; }

        public FormCadastro()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do produto.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProdutoCriado = new Produto
            {
                Nome = txtNome.Text.Trim(),
                Preco = numPreco.Value,
                Quantidade = (int)numQuantidade.Value
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}