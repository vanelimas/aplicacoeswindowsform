namespace Q4_TabuadaTradicional
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            int Numero;
            Numero = Convert.ToInt32(txtNumero.Text);
            for (int i = 0; i <= 10; i++)
            {
                lstTabuada.Items.Add($"{Numero} x {i} = {Numero * i}");
            }

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNumero.Clear();
            lstTabuada.Items.Clear();
            txtNumero.Focus();
        }
    }
}
