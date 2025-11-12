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
using System.Collections.ObjectModel;

namespace WpfAppNuevo1
{
    /// <summary>
    /// Lógica de interacción para Datablinding.xaml
    /// </summary>
    public partial class Datablinding : Window
    {
        public ObservableCollection<Producto> ListaProductos { get; set; }
        public Producto productoSel { get; set; }

        public Datablinding()
        {
            InitializeComponent();

          
            ListaProductos = new ObservableCollection<Producto>
            {
                new Producto("Refrigerador", 5300),
                new Producto("Smart TV", 10000),
                new Producto("Lavadora", 8900)
            };

            
            DataContext = this;
            lstBProductos.ItemsSource = ListaProductos;

        }

        

        private void btnRegresar2_Click(object sender, RoutedEventArgs e)
        {
            string Nombre = txtNomProd.Text;
            double Precio = double.Parse(txtPrecioProd.Text);
            if (Precio > 0 && Nombre != "")
            {
                ListaProductos.Add(new Producto(Nombre, Precio));
                txtNomProd.Clear();
                txtPrecioProd.Clear();

            }
            else
            {
                MessageBox.Show("error en el ingreso de datos ;)");
            }
        }
      
        private void btnBorrar_Click(object sender, RoutedEventArgs e)
        {
            ListaProductos.Remove(productoSel);
            txtNomProd.Clear();
            txtPrecioProd.Clear();
        }

        private void lstBProductos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (productoSel != null)
            {
                txtNomProd.Text = productoSel.Nombre;
                txtPrecioProd.Text = productoSel.Precio.ToString();
            }
        }

        //private void btnBorrar_Click(object sender, RoutedEventArgs e)
        //{

        //}
        //private void btnBorrar_Click(object sender, RoutedEventArgs e)
        //{
        //    ListaProductos.Remove(productoSel);
        //    txtNomProd.Clear();
        //    txtNomPrecio.Clear();
        //    nantalla
        //    Dejar de compartir
        // }
    }
}
