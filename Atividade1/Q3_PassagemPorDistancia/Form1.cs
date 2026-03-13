namespace Q3_PassagemPorDistancia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double Distancia, Passagem;
            Distancia = Convert.ToDouble(txtDistancia.Text);
            if (Distancia <= 200)
            {
                Passagem = Distancia * 0.50;
            }
            else
            {
                Passagem = Distancia * 0.45;
            }
            lblResultado.Text = ($"O Preço Da Passagem Será R$:{Passagem}");

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtDistancia.Clear();
            lblResultado.Text = "";
            txtDistancia.Focus();
        }
    }
}
