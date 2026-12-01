using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Desafío_Explosivo.Login;

namespace Desafío_Explosivo
{
    public partial class CampoJuego : Form
    {
        // Lista para almacenar las casillas del juego
        List<Casilla> Casillas = new List<Casilla>();

        // Instancia de la clase GestionBD para manejar la base de datos
        private GestionBD gestionBD = new GestionBD();

        // Variables para el tiempo y el número total de bombas en el juego
        int Tiempo = 0;
        int TotalBombas;

        // Contador de banderas restantes 
        private int banderasRestantes;
        private string nombreUsuario; // Atributo para almacenar el nombre de usuario

        // Propiedad para obtener y establecer el número de banderas restantes
        public int BanderasRestantes
        {
            get { return banderasRestantes; }
            set
            {
                banderasRestantes = value;
                ActualizarBanderasRestantes();
            }
        }

        // Método para establecer el nombre de usuario
        public void SetNombreUsuario(string nombreUsuario)
        {
            this.nombreUsuario = nombreUsuario;
        }

        // Constructor de la clase CampoJuego que recibe el nivel del juego
        public CampoJuego(int nivel)
        {
            InitializeComponent();

            string textoNivel = "";
            Color colorTexto = Color.Black;

            // Configuración del juego según el nivel seleccionado
            switch (nivel)
            {
                case 1:
                    TotalBombas = 4;
                    CargarCasillas("Coordenadas");
                    textoNivel = "Fácil";
                    colorTexto = Color.LimeGreen;
                    break;
                case 2:
                    TotalBombas = 5;
                    CargarCasillas("CoordenadasM");
                    textoNivel = "Medio";
                    colorTexto = Color.Orange;
                    break;
                case 3:
                    TotalBombas = 7;
                    CargarCasillas("CoordenadasD");
                    textoNivel = "Difícil";
                    colorTexto = Color.Red;
                    break;
                default:
                    throw new ArgumentException("Nivel no soportado");
            }

            // Configuración de la etiqueta de nivel
            lblNivel.Text = textoNivel;
            lblNivel.ForeColor = colorTexto;

            // Configuración de las banderas restantes
            BanderasRestantes = TotalBombas;
            lblCbomb.Text = BanderasRestantes.ToString();

            // Colocación de bombas aleatoriamente y cálculo de bombas cercanas
            ColocarBombasAleatoriamente();
            CalcularBombasCercanas();
        }

        // Método para actualizar el contador de banderas restantes
        public void ActualizarBanderasRestantes()
        {
            lblCbomb.Text = BanderasRestantes.ToString();
        }

        // Evento Tick del temporizador del juego
        private void TimerJuego_Tick(object sender, EventArgs e)
        {
            Tiempo++;
            lblTiempo.Text = "Tiempo : " + Tiempo.ToString();
        }

        // Método para cargar las casillas del juego desde los recursos según el nivel
        public void CargarCasillas(string recursoCoordenadas)
        {
            try
            {
                string coordenadas = null;

                // Obtención de las coordenadas del recurso según el nivel
                if (recursoCoordenadas == "Coordenadas")
                {
                    coordenadas = Properties.Resources.Coordenadas;
                }
                else if (recursoCoordenadas == "CoordenadasM")
                {
                    coordenadas = Properties.Resources.CoordenadasM;
                }
                else if (recursoCoordenadas == "CoordenadasD")
                {
                    coordenadas = Properties.Resources.CoordenadasD;
                }
                else
                {
                    throw new ArgumentException("Recurso de coordenadas no válido");
                }

                // División y procesamiento de las coordenadas
                string[] arr = coordenadas.Split('\n');
                foreach (string s in arr)
                {
                    string[] coords = s.Trim().Split(';');
                    int x = int.Parse(coords[0]);
                    int y = int.Parse(coords[1]);

                    // Creación de la casilla y adición al formulario
                    Casilla casilla = new Casilla(x, y);
                    Casillas.Add(casilla);
                    this.Controls.Add(casilla.ImagenObjeto);
                }
            }
            catch (Exception ex) { }
        }

        // Método para colocar las bombas aleatoriamente en el campo de juego
        public void ColocarBombasAleatoriamente()
        {
            Random rand = new Random();
            int bombasColocadas = 0;

            while (bombasColocadas < TotalBombas)
            {
                int index = rand.Next(Casillas.Count);
                if (!Casillas[index].EsBomba)
                {
                    Casillas[index].EsBomba = true;
                    bombasColocadas++;
                }
            }
        }

        // Método para calcular el número de bombas cercanas a cada casilla
        public void CalcularBombasCercanas()
        {
            foreach (var casilla in Casillas)
            {
                if (casilla.EsBomba) continue;

                int bombasCercanas = 0;
                var vecinos = ObtenerVecinos(casilla);

                foreach (var vecino in vecinos)
                {
                    if (vecino.EsBomba)
                    {
                        bombasCercanas++;
                    }
                }

                casilla.BombasCercanas = bombasCercanas;
            }
        }

        // Método para obtener los vecinos de una casilla dada
        public List<Casilla> ObtenerVecinos(Casilla casilla)
        {
            List<Casilla> vecinos = new List<Casilla>();

            int[] dx = { -1, 0, 1, -1, 1, -1, 0, 1 };
            int[] dy = { -1, -1, -1, 0, 0, 1, 1, 1 };

            int totalCasillas = Casillas.Count;
            int raizTotalCasillas = (int)Math.Sqrt(totalCasillas);

            int fila = Casillas.IndexOf(casilla) / raizTotalCasillas;
            int columna = Casillas.IndexOf(casilla) % raizTotalCasillas;

            for (int i = 0; i < dx.Length; i++)
            {
                int vecinoFila = fila + dx[i];
                int vecinoColumna = columna + dy[i];

                if (vecinoFila >= 0 && vecinoFila < raizTotalCasillas && vecinoColumna >= 0 && vecinoColumna < raizTotalCasillas)
                {
                    int vecinoIndex = vecinoFila * raizTotalCasillas + vecinoColumna;
                    Casilla vecino = Casillas[vecinoIndex];
                    vecinos.Add(vecino);
                }
            }

            return vecinos;
        }

        // Método para verificar si se ha ganado o perdido el juego
        public void VerificarVictoria()
        {
            // Verificar si todas las bombas están marcadas con banderas y todas las casillas no bombas están reveladas
            bool todasBombasMarcadas = Casillas
                .Where(c => c.EsBomba)
                .All(c => c.Bandera);

            bool todasNoBombasReveladas = Casillas
                .Where(c => !c.EsBomba)
                .All(c => c.Revelada);

            // Mostrar mensaje y realizar acciones correspondientes según el resultado del juego
            if (todasBombasMarcadas && todasNoBombasReveladas)
            {
                TimerJuego.Stop();
                MessageBox.Show("¡Has ganado el juego!");
                ActualizarEstadisticas(true); // Llamar al método para actualizar estadísticas indicando que el jugador ganó
                MostrarMenu();
                return;
            }

            // Verificar si se ha revelado alguna casilla que es una bomba
            if (Casillas.Any(c => c.Revelada && c.EsBomba))
            {
                TimerJuego.Stop();
                MessageBox.Show("Has perdido el juego!");
                ActualizarEstadisticas(false); // Llamar al método para actualizar estadísticas indicando que el jugador perdió
                MostrarMenu();
                return;
            }
        }
        // Método para actualizar las estadísticas del jugador
        private void ActualizarEstadisticas(bool victoria)
        {
            string dificultad = "";
            if (UsuarioSesion.Nivel == 1)
            {
                dificultad = "Facil";
            }
            else if (UsuarioSesion.Nivel == 2)
            {
                dificultad = "Medio";
            }
            else if (UsuarioSesion.Nivel == 3)
            {
                dificultad = "Dificil";
            }

            // Actualizar las estadísticas en la base de datos
            int tiempo = victoria ? Tiempo : 0;
            gestionBD.ActualizarEstadisticas(UsuarioSesion.NombreUsuario, victoria, tiempo, dificultad);
        }

        // Método para mostrar el menú principal y cerrar el formulario de juego
        private void MostrarMenu()
        {
            Menu menu = new Menu();
            menu.Show();
            this.Close(); // Cerrar el formulario actual
        }
    }
}