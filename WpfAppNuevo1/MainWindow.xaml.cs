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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Text.RegularExpressions;

namespace WpfAppNuevo1
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
        
    {
        private readonly string rutaArchLogin = "c:\\mvj\\loginUsrs.txt";
        public MainWindow()
        {
            InitializeComponent();
        }

        //private void btnAceptar_Click(object sender, RoutedEventArgs e)
        //{
        //    string correo = txtCorreo.Text;
        //    string contra = txtPasword.Password;

        //    if (correo == "" || contra == "")
        //    {
        //        lblMensaje.Foreground = Brushes.Red;
        //        lblMensaje.Content = "¡Debe llenar TODOS los campos!";
        //    }
        //    else
        //    {
        //        try
        //        {
        //            if (!File.Exists(rutaArchLogin))
        //            {
        //                lblMensaje.Foreground = Brushes.Red;
        //                lblMensaje.Content = "La ruta o el archivo no existen!!";
        //                return;
        //            }
        //            else
        //            {
        //                var contenidoArch = File.ReadAllLines(rutaArchLogin);
        //                bool encontrad = false;
        //                foreach (var linea in contenidoArch)
        //                {
        //                    var partes = linea.Split(',');
        //                    if (correo.Equals(partes[3]) && contra.Equals(partes[4]))
        //                    {
        //                        encontrad = true;
        //                        wpfwinpeincipal winP = new wpfwinpeincipal();
        //                        winP.Show();
        //                        this.Close();
        //                    }
        //                    else
        //                    {
        //                        lblMensaje.Foreground = Brushes.Red;
        //                        lblMensaje.Content = "Usuario no autorizado... posible impostor!";
        //                    }
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine("ERROR: " + ex.Message);
        //        }

        //    }


        //}
        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string contra = txtPasword.Password.Trim();

            // Validar campos vacíos
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contra))
            {
                lblMensaje.Foreground = Brushes.Red;
                lblMensaje.Content = "¡Debe llenar TODOS los campos!";
                return;
            }

            // Validar que el archivo exista
            if (!File.Exists(rutaArchLogin))
            {
                lblMensaje.Foreground = Brushes.Red;
                lblMensaje.Content = "La ruta o el archivo no existen!!";
                return;
            }

            try
            {
                // Leer todas las líneas y buscar coincidencia
                bool encontrado = File.ReadLines(rutaArchLogin)
                    .Any(linea =>
                    {
                        var partes = linea.Split(',');
                // Validar que tenga suficientes partes
                if (partes.Length >= 5)
                            return correo.Equals(partes[3], StringComparison.OrdinalIgnoreCase)
                                   && contra.Equals(partes[4]);
                        return false;
                    });

                if (encontrado)
                {
                    // Usuario encontrado: abrir ventana principal
                    wpfwinpeincipal winP = new wpfwinpeincipal();
                    winP.Show();
                    this.Close();
                }
                else
                {
                    lblMensaje.Foreground = Brushes.Red;
                    lblMensaje.Content = "Usuario no autorizado... posible impostor!";
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Foreground = Brushes.Red;
                lblMensaje.Content = "Ocurrió un error: " + ex.Message;
                Console.WriteLine("ERROR: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {

            txtCorreo.Text = "";
            txtPasword.Password = "";


        }

        private void btnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            wpfNVen winSignUp = new wpfNVen();
            winSignUp.Show();
            this.Close();

        }

        private void txtCorreo_LostFocus(object sender, RoutedEventArgs e)
        {
            string emailPattern = "^[a-zA-Z0-9._%$]{3,}@[a-zA-Z0-9._-]{3,}.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(txtCorreo.Text, emailPattern))
            {
                lblMensaje.Foreground = Brushes.Red;
                lblMensaje.Content = "Correo no válido";
                txtCorreo.Text = "";
            }
        }
        private void pwdBContra_LostFocus(object sender, RoutedEventArgs e)
        {
            string pwdPattern = "^[a-zA-Z0-9.#]{8,}$";
            if (!Regex.IsMatch(txtPasword.Password, pwdPattern))
            {
                lblMensaje.Foreground = Brushes.Red;
                lblMensaje.Content = "Contraseña no válido";
                txtPasword.Password = "";
            }
        }
    }
}
