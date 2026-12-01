using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desafío_Explosivo
{
    // La clase `recursos` representa un recurso gráfico, encapsulando las propiedades y métodos necesarios para manejar su imagen y posición.
    public class recursos
    {
        // Atributos protegidos que almacenan las coordenadas del recurso.
        protected int posy;
        protected int posx;
        PictureBox imagenObjeto;
        protected string nombreRecurso;

        // Propiedades
        public int Posx { get => posx; }
        public int Posy { get => posy; }
        public PictureBox ImagenObjeto { get => imagenObjeto; set => imagenObjeto = value; } 

        // Constructor por defecto de la clase `recursos`.
        public recursos() { }

        // Constructor de la clase `recursos` que inicializa los atributos con los respectivos valores.
        public recursos(string nombre, int x, int y, int w, int h)
        {
            nombreRecurso = nombre;
            posx = x;
            posy = y;
            imagenObjeto = new PictureBox
            {
                Width = w,
                Height = h,
                Location = new Point(x, y),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent
            };
            ImagenObjeto.Image = (Image)Properties.Resources.ResourceManager.GetObject(nombreRecurso);
        }

        // Establece una nueva posición para el recurso.
        public void SetPos(int x, int y)
        {
            posx = x;
            posy = y;
            imagenObjeto.Location = new Point(x, y);
        }

        // Obtiene un rectángulo que representa los límites del PictureBox del recurso.
        public virtual Rectangle GetRectangulo()
        {
            return imagenObjeto.Bounds;
        }
    }
}