using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneosFutbolApp.Models
{
    public class Partido
    {
        public int IdPartido { get; set; }
        public DateTime Fecha { get; set; }
        public string Hora { get; set; }
        public int IdLocal { get; set; }
        public int IdVisitante { get; set; }
        public int GolesLocal { get; set; }
        public int GolesVisitante { get; set; }
    }
}
