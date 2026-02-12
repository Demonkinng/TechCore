using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hardwareStore.Entidades
{
    public class E_Empleados
    {
        public int id_empleado { get; set; }
        public string nombre { get; set; }
        public string email { get; set; }
        public string telefono { get; set; }
        public DateTime fecha_contratacion { get; set; }
        public int almacen { get; set; }
    }
}
