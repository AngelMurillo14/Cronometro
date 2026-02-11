namespace Cronometro
{
    public partial class frmCronometro : Form
    {
        int Segundo = 00;
        int Minuto = 00;
        int Hora = 00;

        public frmCronometro()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            tmrCronometro.Start();


        }

        private void tmrCronometro_Tick(object sender, EventArgs e)
        {
            Segundo++;
            if (Segundo == 60)
            {
                Segundo = 0;
                Minuto++;

            }
            if (Minuto == 60)
            {

                Minuto = 0;
                Hora++;
            }
            lblCronometro.Text = Hora.ToString("00") + ":" + Minuto.ToString("00") + ":" + Segundo.ToString("00");
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            tmrCronometro.Stop();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            Segundo = 0;
            Minuto = 0;
            Hora = 0;
            lblCronometro.Text = ("00:00:00");
        }
    }
}
