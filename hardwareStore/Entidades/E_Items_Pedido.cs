using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hardwareStore.Entidades
{
    public class E_Items_Pedido
    {
        public int id_pedido { get; set; }
        public int item_id { get; set; }
        public int id_producto { get; set; }
        public double cantidad { get; set; }
        public double precio { get; set; }
    }
}
