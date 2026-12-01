using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desafío_Explosivo
{  
    // Representa una casilla en el juego de campo minado.
    public class Casilla : recursos
    {
        private bool esBomba;          // Indica si la casilla es una bomba.
        private int bombasCercanas;    // Número de bombas cercanas a esta casilla.
        private bool revelada;         // Indica si la casilla ha sido revelada.
        private bool bandera;          // Indica si la casilla tiene una bandera.
        internal bool Enabled;         // Estado habilitado de la casilla.

        // Propiedad para acceder y modificar si la casilla es una bomba y lo mismo para el resto.
        public bool EsBomba { get => esBomba; set => esBomba = value; }
        public int BombasCercanas { get => bombasCercanas; set => bombasCercanas = value; }
        public bool Revelada { get => revelada; set => revelada = value; }
        public bool Bandera { get => bandera; set => bandera = value; }
        public int X { get; }
        public int Y { get; }
        public Point Location { get; internal set; }
        public int Width { get; internal set; }
        public int Height { get; internal set; }

        // Constructor de la clase Casilla.
        public Casilla(int x, int y) : base("Casilla_Sin_Abrir", x, y, 50, 50)
        {
            X = x;
            Y = y;
            esBomba = false;
            bombasCercanas = 0;
            revelada = false;
            bandera = false;
            ImagenObjeto.MouseUp += logicaclicks;
        }

        // Lógica para manejar los clics del ratón en la casilla.
        private void logicaclicks(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Revelar();
            }
            else if (e.Button == MouseButtons.Right)
            {
                MarcarConBandera();
            }
        }

        // Revela la casilla. Si es una bomba, muestra la imagen de la bomba. Si no, muestra el número de bombas cercanas o una casilla vacía.
        public void Revelar()
        {
            if (revelada || bandera) return;

            revelada = true;
            if (esBomba)
            {
                ImagenObjeto.Image = (Image)Properties.Resources.ResourceManager.GetObject("Bomba_Abierta");

                CampoJuego juego = Application.OpenForms.OfType<CampoJuego>().FirstOrDefault();
                juego?.VerificarVictoria();
            }
            else
            {
                if (bombasCercanas > 0)
                {
                    // Mostrar el número correspondiente de bombas cercanas
                    switch (bombasCercanas)
                    {
                        case 1:
                            ImagenObjeto.Image = (Image)Properties.Resources.ResourceManager.GetObject("1_Abierto");
                            break;
                        case 2:
                            ImagenObjeto.Image = (Image)Properties.Resources.ResourceManager.GetObject("2_Abierto");
                            break;
                        case 3:
                            ImagenObjeto.Image = (Image)Properties.Resources.ResourceManager.GetObject("3_Abierto");
                            break;
                        default:
                            ImagenObjeto.Image = (Image)Properties.Resources.ResourceManager.GetObject("X_Abierto");
                            break;
                    }
                }
                else
                {
                    ImagenObjeto.Image = (Image)Properties.Resources.ResourceManager.GetObject("Casilla_Abierta");
                    RevelarVecinos(); // Revelar vecinos si no hay bombas cercanas
                }
            }
        }

        // Revela las casillas vecinas si no hay bombas cercanas.
        private void RevelarVecinos()
        {
            CampoJuego juego = Application.OpenForms.OfType<CampoJuego>().FirstOrDefault();
            foreach (var vecino in juego.ObtenerVecinos(this))
            {
                if (!vecino.Revelada && !vecino.EsBomba)
                {
                    vecino.Revelar();
                }
            }
        }

        // Marca la casilla con una bandera o quita la bandera si ya está marcada y no supera el max de banderas definidas.
        private void MarcarConBandera()
        {
            CampoJuego juego = Application.OpenForms.OfType<CampoJuego>().FirstOrDefault();
            if (revelada || juego == null) return;

            // Si el jugador está colocando una bandera
            if (!bandera && juego.BanderasRestantes > 0)
            {
                bandera = true;
                ImagenObjeto.Image = (Image)Properties.Resources.ResourceManager.GetObject("bandera");
                juego.BanderasRestantes--;
            }
            // Si el jugador está quitando una bandera
            else if (bandera)
            {
                bandera = false;
                ImagenObjeto.Image = (Image)Properties.Resources.ResourceManager.GetObject("Casilla_Sin_Abrir");
                juego.BanderasRestantes++;
            }

            // Actualizar el label de banderas restantes
            juego.ActualizarBanderasRestantes();

            // Verificar victoria después de cada cambio
            juego.VerificarVictoria();
        }
    }
}