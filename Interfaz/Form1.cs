using Logica;

namespace Interfaz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            //Utilización del método principal de la clase lógica
            LLogica logica = new LLogica();
            logica.metodoLogica(panelPrincipal, Controls, labelInicio, labelTurno, labelCantidadSano, labelCantidadInfectado, labelCantidadRecuperado, labelCantidadMuerto);
        }
    }
}
