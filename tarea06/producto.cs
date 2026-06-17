using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MaquinaExpendedoraGUI
{
    public class Producto
    {
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Existencia { get; set; }

        public Producto(string nombre, decimal precio, int existencia)
        {
            Nombre = nombre;
            Precio = precio;
            Existencia = existencia;
        }

        public decimal Comprar(int cantidad)
        {
            if (cantidad <= 0)
                throw new Exception("La cantidad debe ser mayor a cero.");

            if (cantidad > Existencia)
                throw new Exception("No hay suficiente producto en existencia.");

            Existencia -= cantidad;
            return Precio * cantidad;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
