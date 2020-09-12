using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Pedidos.Model.AppModels.Enums;

namespace Pedidos.Model.AppModels
{
    public class DiasDeSemana
    {
        public bool Lunes { get; set; }
        public bool Martes { get; set; }
        public bool Miercoles { get; set; }
        public bool Jueves { get; set; }
        public bool Viernes { get; set; }
        public bool Sabado { get; set; }
        public bool Domingo { get; set; }

        public static DiasDeSemana SetFilter(List<DiaDeLaSemana> actualDay)
        {
            if (!actualDay.Any())
            {
                return new DiasDeSemana
                {
                    Lunes = true,
                    Martes = true,
                    Miercoles = true,
                    Jueves = true,
                    Viernes = true,
                    Sabado = true,
                    Domingo = true,
                };
            }

            var diasRuta = new DiasDeSemana
            {
                Lunes = actualDay.Contains(DiaDeLaSemana.Lunes),
                Martes = actualDay.Contains(DiaDeLaSemana.Martes),
                Miercoles = actualDay.Contains(DiaDeLaSemana.Miercoles),
                Jueves = actualDay.Contains(DiaDeLaSemana.Jueves),
                Viernes = actualDay.Contains(DiaDeLaSemana.Viernes),
                Sabado = actualDay.Contains(DiaDeLaSemana.Sabado),
                Domingo = actualDay.Contains(DiaDeLaSemana.Domingo),
            };


            return diasRuta;
        }

        public static DiaDeLaSemana ConvertirDay(DayOfWeek dia)
        {
            switch ((int)dia)
            {
                case 0:
                    return DiaDeLaSemana.Domingo;
                case 1:
                    return DiaDeLaSemana.Lunes;
                case 2:
                    return DiaDeLaSemana.Martes;
                case 3:
                    return DiaDeLaSemana.Miercoles;
                case 4:
                    return DiaDeLaSemana.Jueves;
                case 5:
                    return DiaDeLaSemana.Viernes;
                case 6:
                    return DiaDeLaSemana.Sabado;
            }

            return 0;
        }

        public static string ConvertToJson(DiasDeSemana dias)
        {
            return JsonConvert.SerializeObject(dias);
        }
    }
}
