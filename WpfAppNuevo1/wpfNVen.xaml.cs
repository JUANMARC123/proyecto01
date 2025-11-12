using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;

namespace WpfAppNuevo1
{
    /// <summary>
    /// Lógica de interacción para wpfNVen.xaml
    /// </summary>
    public partial class wpfNVen : Window
    {
        private readonly string rutaArchLogin = "c:\\mvj\\loginUsrs.txt";
        public wpfNVen()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {

            if (txtNombre.Text == "" || txtAP.Text == "" || txtAM.Text == "" 
                || txtCelular.Text == "" || txtFNacimiento.Text == "" || txtPasword.Password == "")
            {
                int pausa = 100;
                lblMensaje.Content = "Debe llenar TODOS los campos_ :(";
                
                Console.Beep(440, 500); Thread.Sleep(pausa); // A
                Console.Beep(440, 500); Thread.Sleep(pausa); // A
                Console.Beep(440, 500); Thread.Sleep(pausa); // A
                Console.Beep(349, 350); Thread.Sleep(pausa); // F
                Console.Beep(440, 500); Thread.Sleep(pausa); // A
                Console.Beep(349, 350); Thread.Sleep(pausa); // F
                Console.Beep(440, 500); Thread.Sleep(pausa); // A
            }
            else
            {
                

                string letterPattern = @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ]+$";
                string numericPattern = @"^[0-9]{8,}$"; // mínimo 8 dígitos

                // Determinar qué campo es incorrecto
                string invalidField = null;

                switch (true)
                {
                    case bool _ when !Regex.IsMatch(txtNombre.Text, letterPattern):
                        invalidField = "Nombre";
                        break;
                    case bool _ when !Regex.IsMatch(txtAP.Text, letterPattern):
                        invalidField = "Apellido Paterno";
                        break;
                    case bool _ when !Regex.IsMatch(txtAM.Text, letterPattern):
                        invalidField = "Apellido Materno";
                        break;
                    case bool _ when !Regex.IsMatch(txtCelular.Text, numericPattern):
                        invalidField = "Celular";
                        break;
                }

                if (invalidField != null)
                {
                    lblMensaje.Foreground = Brushes.Red;

                    switch (invalidField)
                    {
                        case "Nombre":
                            lblMensaje.Content = "El formato del Nombre es incorrecto.";
                            txtNombre.Focus();
                            break;
                        case "Apellido Paterno":
                            lblMensaje.Content = "El formato del Apellido Paterno es incorrecto.";
                            txtAP.Focus();
                            break;
                        case "Apellido Materno":
                            lblMensaje.Content = "El formato del Apellido Materno es incorrecto.";
                            txtAM.Focus();
                            break;
                        case "Celular":
                            lblMensaje.Content = "El número de celular debe contener al menos 8 dígitos.";
                            txtCelular.Focus();
                            break;
                    }

                    return;
                }

                // Crear correo institucional
                string correo = $"{txtNombre.Text.ToLower()[0]}{txtAP.Text.ToLower()}{txtAM.Text.ToLower()[0]}@univalle.edu";

                // Crear el texto de datos (legible)
               
                string datos = txtNombre.Text + ", " +
                  txtAP.Text + ", " + txtAM.Text + "," +
                   txtCelular.Text + "," +
                   txtFNacimiento.Text + ","
                   + correo + "," + txtPasword.Password + "\n" +
                    "---------------------------------------------\n";

                // Crear carpeta si no existe
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(rutaArchLogin));

                // Guardar datos en el archivo
                File.AppendAllText(rutaArchLogin, datos, Encoding.UTF8);

                // Mostrar mensaje de bienvenida
                lblMensaje.Foreground = Brushes.Green;
                lblMensaje.Content = $"Bienvenido/a {txtNombre.Text.ToLower()} {txtAP.Text.ToLower()} {txtAM.Text.ToLower()}! :)";

                // Abrir ventana principal
                wpfwinpeincipal principal = new wpfwinpeincipal();
                principal.Show();
                this.Close();


            }


        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtNombre.Text = "";
            txtCorreo.Text = "";
            txtPasword.Password = "";
            txtFNacimiento.Text = "";
            txtCelular.Text = "";
            txtAM.Text = "";
            txtAP.Text = "";

        }
    }
}
