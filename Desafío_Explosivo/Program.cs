using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desafío_Explosivo
{
    /// <summary>
    /// Clase principal del programa que contiene el punto de entrada de la aplicación.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Habilita los estilos visuales para la aplicación, lo que permite que los controles 
            // tengan la apariencia y comportamiento visual de la versión actual del sistema operativo.
            Application.EnableVisualStyles();

            // Establece que el motor de renderizado de texto compatible con GDI+ no se utilice
            // por defecto para la aplicación. Es decir, utilizará el renderizado de texto compatible con GDI en su lugar.
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicia la aplicación y abre el formulario principal, que en este caso es el menú.
            Application.Run(new Menu());
        }
    }
}
