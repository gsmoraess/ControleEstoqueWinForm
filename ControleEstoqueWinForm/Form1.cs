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
    public partial class Form1 : Form
    {
        private ProdutoDAO dao = new ProdutoDAO();

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load; // garante que o Load esteja registrado
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
            var lista = dao.Listar();
            dgvProdutos.DataSource = lista;
            // Ajustes visuais (opcional)
            if (dgvProdutos.Columns["Id"] != null)
                dgvProdutos.Columns["Id"].HeaderText = "ID";
            if (dgvProdutos.Columns["Nome"] != null)
                dgvProdutos.Columns["Nome"].HeaderText = "Nome";
            if (dgvProdutos.Columns["Preco"] != null)
                dgvProdutos.Columns["Preco"].HeaderText = "Preço";
            if (dgvProdutos.Columns["Quantidade"] != null)
                dgvProdutos.Columns["Quantidade"].HeaderText = "Quantidade";
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            using (var frm = new FormCadastro())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    dao.Criar(frm.ProdutoCriado);
                    CarregarProdutos();
                }
            }
        }

        private void btnIncrementar_Click(object sender, EventArgs e)
        {
            if (dgvProdutos.CurrentRow?.DataBoundItem is Produto prod)
            {
                dao.AlterarQuantidade(prod.Id, 1);
                CarregarProdutos();
            }
        }

        private void btnDecrementar_Click(object sender, EventArgs e)
        {
            if (dgvProdutos.CurrentRow?.DataBoundItem is Produto prod)
            {
                dao.AlterarQuantidade(prod.Id, -1);
                CarregarProdutos();
            }
        }
    }
}
