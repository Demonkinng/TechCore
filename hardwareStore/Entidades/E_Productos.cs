using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hardwareStore.Entidades
{
    public class E_Productos
    {
        public int id_producto {  get; set; }
        public string nombre_producto { get; set; }
        public string descripcion { get; set; }
        public double costo { get; set; }
        public int categoria { get; set; }
    }
}
