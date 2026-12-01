using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Desafío_Explosivo
{
    // Clase parcial Login que hereda de Form.
    public partial class Login : Form
    {
        // Instancia de la clase GestionBD para manejar la lógica de la base de datos.
        GestionBD gestionBD = new GestionBD();

        // Clase estática UsuarioSesion para almacenar información del usuario durante la sesión.
        public static class UsuarioSesion
        {
            public static string NombreUsuario { get; set; }
            public static int Nivel { get; set; }
        }

        // Constructor de la clase Login.
        public Login()
        {
            // Inicializa los componentes del formulario.
            InitializeComponent();
        }

        // Evento que se ejecuta al hacer clic en el botón de iniciar sesión.
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            // Verifica que los campos de texto no estén vacíos.
            if ((!string.IsNullOrEmpty(txtApodo.Text)) && (!string.IsNullOrEmpty(txtClave.Text)))
            {
                string apodo = txtApodo.Text; 
                string clave = txtClave.Text; 

                // Llama al método Login de gestionBD para validar las credenciales del usuario.
                if (gestionBD.Login(apodo, clave))
                {
                    // Muestra un mensaje de usuario válido
                    MessageBox.Show("Usuario Válido", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Establece el nombre de usuario y nivel en la clase estática UsuarioSesion.
                    UsuarioSesion.NombreUsuario = apodo;
                    UsuarioSesion.Nivel = 1; // Por ejemplo, nivel fácil.

                    // Crea una instancia del formulario Menu y lo muestra.
                    Menu menu = new Menu();
                    menu.Show();

                    // Oculta el formulario de login.
                    this.Hide();
                }
                else
                {
                    // Muestra un mensaje de usuario no válido.
                    MessageBox.Show("Usuario no Válido", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Muestra un mensaje de advertencia si algún campo está vacío.
                MessageBox.Show("No deje campos sin llenar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnCrear_Click(object sender, EventArgs e)
        {
            // Crea una instancia del formulario Crear_Cuenta y lo muestra.
            Crear_Cuenta crear = new Crear_Cuenta();
            crear.Show();

            // Oculta el formulario de login.
            this.Hide();
        }
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            // Crea una instancia del formulario Menu y lo muestra.
            Menu menu = new Menu();
            menu.Show();

            // Oculta el formulario de login.
            this.Hide();
        }
        private void txtApodo_Click(object sender, EventArgs e)
        {
            // Limpia el texto del campo Apodo.
            txtApodo.Text = string.Empty;
        }
        private void txtApodo_Leave(object sender, EventArgs e)
        {
            // Si el campo Apodo está vacío, se establece el texto "Apodo".
            if (string.IsNullOrEmpty(txtApodo.Text))
                txtApodo.Text = "Apodo";
        }
        private void txtClave_Leave(object sender, EventArgs e)
        {
            // Si el campo Clave está vacío, se establece el texto "Contraseña".
            if (string.IsNullOrEmpty(txtClave.Text))
                txtClave.Text = "Contraseña";
        }
        private void txtClave_Click(object sender, EventArgs e)
        {
            // Limpia el texto del campo Clave.
            txtClave.Text = string.Empty;
        }
    }
}