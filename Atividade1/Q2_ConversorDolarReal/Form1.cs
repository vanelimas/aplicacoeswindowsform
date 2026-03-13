namespace Q2_ConversorDolarReal
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            double Cotacao, Dolar, Real;
            Cotacao = Convert.ToDouble(txtCotacao.Text);
            Dolar = Convert.ToDouble(txtDolares.Text);
            Real = Dolar * Cotacao;
            lblResultado.Text = ($"O Valor convertido é R${Real}");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtCotacao.Clear();
            txtDolares.Clear();
            lblResultado.Text = "";
            txtCotacao.Focus();

        }
    }
}
