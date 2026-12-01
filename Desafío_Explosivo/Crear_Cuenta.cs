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
    public partial class Crear_Cuenta : Form
    {
        // Instancia de la clase de gestión de base de datos.
        GestionBD gestion = new GestionBD();

        // Constructor de la clase Crear_Cuenta.
        public Crear_Cuenta()
        {
            InitializeComponent();
        }

        // Evento que se ejecuta al hacer clic en el botón "Regresar".
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            // Mostrar el formulario de inicio de sesión.
            Login login = new Login();
            login.Show();

            // Ocultar el formulario actual.
            this.Hide();
        }

        // Evento que se ejecuta al hacer clic en el botón "Crear".
        private void btnCrear_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que los campos no estén vacíos.
                if (string.IsNullOrEmpty(txtApodo.Text) || txtApodo.Text == "Apodo" ||
                    string.IsNullOrEmpty(txtClave.Text) || txtClave.Text == "Contraseña" ||
                    string.IsNullOrEmpty(txtClave2.Text) || txtClave2.Text == "Confirmar Contraseña")
                {
                    MessageBox.Show("Por favor, complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Verificar que las contraseñas coincidan.
                if (txtClave.Text != txtClave2.Text)
                {
                    MessageBox.Show("Las contraseñas no coinciden. Por favor, vuelva a ingresarlas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Verificar si el apodo ya existe en la base de datos.
                if (gestion.ApodoExiste(txtApodo.Text))
                {
                    MessageBox.Show("El apodo ya está en uso. Por favor, elija otro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Crear el objeto Usuario.
                Usuario usuario = new Usuario
                {
                    NombreUsuario1 = txtApodo.Text,
                    Clave = txtClave.Text,
                    Comclave = txtClave2.Text
                };

                // Intentar crear la cuenta.
                if (gestion.CrearCuenta(usuario) >= 1)
                {
                    MessageBox.Show("Usuario creado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mostrar el formulario de inicio de sesión.
                    Login login = new Login();
                    login.Show();

                    // Cerrar el formulario actual.
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo crear el usuario. Inténtelo nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Manejar cualquier excepción que pueda ocurrir.
                MessageBox.Show("Ocurrió un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento que se ejecuta al hacer clic en el campo de texto "Apodo".
        private void txtApodo_Click(object sender, EventArgs e)
        {
            // Limpiar el campo de texto
            txtApodo.Text = string.Empty;
        }
        
        // Evento que se ejecuta al dejar el campo de texto "Apodo".
        private void txtApodo_Leave(object sender, EventArgs e)
        {
            // Restaurar el texto por defecto si el campo está vacío.
            if (string.IsNullOrEmpty(txtApodo.Text))
                txtApodo.Text = "Apodo";
        }

        // Evento que se ejecuta al hacer clic en el campo de texto "Clave".
        private void txtClave_Click(object sender, EventArgs e)
        {
            // Limpiar el campo de texto.
            txtClave.Text = string.Empty;
        }

        // Evento que se ejecuta al dejar el campo de texto "Clave".
        private void txtClave_Leave(object sender, EventArgs e)
        {
            // Restaurar el texto por defecto si el campo está vacío.
            if (string.IsNullOrEmpty(txtClave.Text))
                txtClave.Text = "Contraseña";
        }

        // Evento que se ejecuta al hacer clic en el campo de texto "Confirmar Contraseña".
        private void txtClave2_Click(object sender, EventArgs e)
        {
            // Limpiar el campo de texto.
            txtClave2.Text = string.Empty;
        }

        // Evento que se ejecuta al dejar el campo de texto "Confirmar Contraseña".
        private void txtClave2_Leave(object sender, EventArgs e)
        {
            // Restaurar el texto por defecto si el campo está vacío
            if (string.IsNullOrEmpty(txtClave2.Text))
                txtClave2.Text = "Confirmar Contraseña";
        }
    }
}