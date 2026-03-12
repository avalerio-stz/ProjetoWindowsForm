namespace WinFormsImc
{
    public partial class FormImc : Form
    {
        //Variaveis Global
        float imc = 0;

        public FormImc()
        {
            InitializeComponent();
        }

        private float CalculoImc(float peso, float altura)
        {

            //peso = float.Parse(txtPeso.Text);
            //altura = float.Parse(txtAltura.Text);

            imc = peso / (altura * altura);

            return imc;
        }

        private void btnImc_Click(object sender, EventArgs e)
        {

            float peso;
            float altura;

            if (!float.TryParse(txtPeso.Text, out peso))
            {
                MessageBox.Show("Digite um peso válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!float.TryParse(txtAltura.Text, out altura))
            {
                MessageBox.Show("Digite uma altura válida.","Erro",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }


            CalculoImc(float.Parse(txtPeso.Text), float.Parse(txtAltura.Text));

            string estado;

            switch (imc)
                {
                case >= 40:
                    estado = "Obesidade grau 3";
                    break;

                case >= 35:
                    estado = "Obesidade grau 2";
                    break;

                case >= 30:
                    estado = "Obesidade grau 1";
                    break;

                case >= 25:
                    estado = "Levemente acima do peso";
                    break;

                case >= 18:
                    estado = "Peso ideal";
                    break;

                default:
                    estado = "Abaixo do peso";
                    break;

            }



            MessageBox.Show($"IMC: {imc:F2} \nGrau: {estado}", "IMC", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
    }
}
