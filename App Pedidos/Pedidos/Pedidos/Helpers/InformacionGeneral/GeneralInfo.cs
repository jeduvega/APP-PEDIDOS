using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Helpers.InformacionGeneral
{
    public static class GeneralInfo
    {
        public static string GetDia(int dia)
        {
            var diaSemana = dia == 1 ? "Lunes" :
                            dia == 2 ? "Martes" :
                            dia == 3 ? "Miercoles" :
                            dia == 4 ? "Jueves" :
                            dia == 5 ? "Viernes" :
                            dia == 6 ? "Sabado" : "Domingo";

            return diaSemana;
        }
    }
}
