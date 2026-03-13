namespace Q5_CadastroSimples
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Repositório repositório = new Repositório();

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            Pessoa Novapessoa = new Pessoa();
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtIdade.Text))
            {
                MessageBox.Show("Por Favor Preencha todos os Campos");
                return;
            }
            Novapessoa.Nome = txtNome.Text;
            Novapessoa.idade = txtIdade.Text;

            Repositório.Pessoacadastro.Add(Novapessoa);
            lstPessoas.Items.Add($"{Novapessoa.Nome} | {Novapessoa.idade}");




        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtIdade.Clear();
            txtNome.Clear();
            lstPessoas.Items.Clear();
            txtNome.Focus();
        }
    }
}
