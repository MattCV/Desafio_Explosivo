using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Desafío_Explosivo.Login; // permite que los miembros estáticos de la clase especificada se puedan utilizar directamente sin tener que referirse a la clase.

namespace Desafío_Explosivo
{
    // Clase Menu que hereda de Form, representa la ventana principal del menú de la aplicación.
    public partial class Menu : Form
    {
        // Constructor de la clase Menu.
        public Menu()
        {
            InitializeComponent();
        }

        // Evento click del botón Iniciar Sesión. Abre la ventana de login y oculta la ventana de menú actual.
        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();

            this.Hide();
        }
        // Abre la ventana de campo de juego en el nivel guardado en UsuarioSesion.Nivel.  Establece el nombre de usuario y oculta la ventana de menú actual.
        private void btnFacil_Click(object sender, EventArgs e)
        {
            CampoJuego campoJuego = new CampoJuego(UsuarioSesion.Nivel);
            campoJuego.SetNombreUsuario(UsuarioSesion.NombreUsuario);
            campoJuego.Show();
            this.Hide();
        }

        // Abre la ventana de campo de juego en el nivel 2 (Medio).
        private void btnMedio_Click(object sender, EventArgs e)
        {
            CampoJuego campoJuego = new CampoJuego(2);
            campoJuego.Show();
            this.Hide();
        }

        // Abre la ventana de campo de juego en el nivel 3 (Difícil).
        private void btnDificil_Click(object sender, EventArgs e)
        {
            CampoJuego campoJuego = new CampoJuego(3);
            campoJuego.Show();
            this.Hide();
        }

        // Verifica si el usuario ha iniciado sesión. Si no ha iniciado sesión, muestra un mensaje de advertencia.
        // Si ha iniciado sesión, abre la ventana de estadísticas para el usuario actual.
        private void btnEst_Click(object sender, EventArgs e)
        {
            string nombreUsuario = UsuarioSesion.NombreUsuario; // Obtener el nombre de usuario actual.
            if (string.IsNullOrEmpty(nombreUsuario))
            {
                MessageBox.Show("Debe iniciar sesión primero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Estadisticas estadisticas = new Estadisticas(nombreUsuario);
            estadisticas.Show();
            this.Hide();
        }
    }
}
