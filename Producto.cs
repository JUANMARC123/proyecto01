using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppNuevo1
{
    public class Producto
    {

        public string Nombre { get; set; }
        public double Precio { get; set; }

        public Producto()
        {
            Nombre = "No definido";
            Precio = 0;
        }

 
        public Producto(string nom, double prc)
        {
            Nombre = nom;
            Precio = prc;
        }

        public string VerDatos()
        {
            return Nombre + " " + Precio.ToString();
        }
    }
}
