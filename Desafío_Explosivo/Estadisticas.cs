using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desafío_Explosivo
{
    public partial class Estadisticas : Form
    {
        private GestionBD gestionBD = new GestionBD();

        // Atributos.
        private string nombreUsuario;  
        private int victorias;  
        private int derrotas;  
        private int? mejorTiempoFacil;  
        private int? mejorTiempoMedio;  
        private int? mejorTiempoDificil;

        // Propiedades.
        public string NombreUsuario { get => nombreUsuario; set => nombreUsuario = value; }
        public int Victorias { get => victorias; set => victorias = value; }
        public int Derrotas { get => derrotas; set => derrotas = value; }
        public int? MejorTiempoFacil { get => mejorTiempoFacil; set => mejorTiempoFacil = value; }
        public int? MejorTiempoMedio { get => mejorTiempoMedio; set => mejorTiempoMedio = value; }
        public int? MejorTiempoDificil { get => mejorTiempoDificil; set => mejorTiempoDificil = value; }

        // Constructor de la clase Estadisticas. Inicializa el formulario y carga las estadísticas del usuario.
        public Estadisticas(string nombreUsuario)
        {
            InitializeComponent();
            CargarEstadisticas(nombreUsuario);
        }

        // Carga las estadísticas del usuario desde la base de datos y las muestra en el formulario.
        private void CargarEstadisticas(string nombreUsuario)
        {
            var estadisticas = gestionBD.ObtenerEstadisticas(nombreUsuario);

            if (estadisticas != null)
            {
                // Mostrar estadísticas en los labels del formulario.
                lblApodo.Text = "Apodo: " + estadisticas.NombreUsuario;
                lblWin.Text = "Victorias: " + estadisticas.Victorias.ToString();
                lblLose.Text = "Derrotas: " + estadisticas.Derrotas.ToString();
                lblFacil.Text = "Fácil: " + (estadisticas.MejorTiempoFacil.HasValue ? estadisticas.MejorTiempoFacil.Value.ToString() + " segundos" : "N/A");
                lblMedio.Text = "Medio: " + (estadisticas.MejorTiempoMedio.HasValue ? estadisticas.MejorTiempoMedio.Value.ToString() + " segundos" : "N/A");
                lblDificil.Text = "Difícil: " + (estadisticas.MejorTiempoDificil.HasValue ? estadisticas.MejorTiempoDificil.Value.ToString() + " segundos" : "N/A");
            }
            else
            {
                // Mostrar mensaje si no se encuentran estadísticas.
                MessageBox.Show("No se encontraron estadísticas para el usuario.");
            }
        }


        // Evento que se ejecuta al hacer clic en el botón de regresar. Muestra el menú principal y oculta el formulario actual.
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }
    }

    // Clase que representa las estadísticas de un usuario.
    public class EstadisticasData
    {
        public string NombreUsuario { get; set; }  
        public int Victorias { get; set; }  
        public int Derrotas { get; set; }  
        public int? MejorTiempoFacil { get; set; }  
        public int? MejorTiempoMedio { get; set; }  
        public int? MejorTiempoDificil { get; set; }  
    }
}