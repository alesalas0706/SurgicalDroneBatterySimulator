namespace ExamenFinal_BateriaDron
{
    public partial class Form1 : Form
    {

        private BateriaDron miDron;


        public Form1()
        {
            InitializeComponent();
            //La batería arranca en 100%,0.
            miDron = new BateriaDron();
            SincronizarPantalla();
        }

        //Método que sincroniza lo que muestra la pantalla. 
        private void SincronizarPantalla()
        {

            double carga = miDron.ObtenerCarga();

            lblCargarDisplay.Text = carga.ToString("F1") + "%";


            //La interfaz de usuario debe cambiar el color del texto del label, en base al estado de la batería. 
            if (carga < 20.0)
            {
                //Si la carga baja de 20% se cambia a rojo.
                lblCargarDisplay.ForeColor = Color.DarkRed;
                this.BackColor = Color.Moccasin;
            }
            else
            {
                //Si la carga es mayor o igual a 20% vuelve a su estado original. 
                lblCargarDisplay.ForeColor = Color.Black;
                this.BackColor = SystemColors.Control;
            }
        }

        private void btnConsumir_Click(object sender, EventArgs e)
        {

            double cantidad;

            if (!double.TryParse(txtCargaCantidad.Text, out cantidad)) //Verifica si el valor es válido.
            {
                MessageBox.Show("Debe de ingresar un valor que sea válido.", "ERROR: Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                bool exito = miDron.ConsumirEnergia(cantidad);

                if (!exito)
                {
                    //Mensaje como el profesor lo solicita. 
                    MessageBox.Show("¡Alerta! No hay suficiente carga en la batería para completar este vuelo de emergencia.", "Peligro: Batería Agotada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                else
                {
                    SincronizarPantalla();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btnRecargar_Click(object sender, EventArgs e)
        {
            double cantidad;

            if (!double.TryParse(txtCargaCantidad.Text, out cantidad)) //Verifica si el valor es válido.
            {
                MessageBox.Show("Por favor, debe de ingresar un valor que sea válido.", "EROR: Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {

                //No pasa de 100%
                miDron.RecargarBateria(cantidad);

                SincronizarPantalla();
            }
            catch (ArgumentException ex)
            {

                MessageBox.Show(ex.Message, "VALOR INVÁLIDO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void lblCargarDisplay_Click(object sender, EventArgs e)
        {

        }
    }
}
