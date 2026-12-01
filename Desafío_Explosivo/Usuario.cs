using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafío_Explosivo
{
    internal class Usuario
    {
        // Atributos privados de la clase Usuario.
        private string NombreUsuario;
        private string clave;
        private string comclave;

        // Propiedades públicas para acceder a los atributos privados.
        public string NombreUsuario1
        {
            get => NombreUsuario;
            set => NombreUsuario = value; // Establecer el valor de NombreUsuario.
        }
        public string Clave
        {
            get => clave;
            set => clave = value;
        }
        public string Comclave
        {
            get => comclave; 
            set => comclave = value; 
        }
        // Constructor por defecto.
        public Usuario() { }

        // Constructor con parámetros para inicializar los atributos
        public Usuario(string nombreUsuario, string clave, string comclave)
        {
            this.NombreUsuario = nombreUsuario; 
            this.clave = clave; 
            this.comclave = comclave; 
        }
    }
}