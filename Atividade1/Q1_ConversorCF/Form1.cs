namespace Q1_ConversorCF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            double Celsius = Convert.ToDouble(txtCelsius.Text);
            double Fahrenheit = (Celsius * 9 / 5) + 32;
            lblResultado.Text = ($"Temperatura em fahrenheit é {Fahrenheit}:");
        }
    }
}
