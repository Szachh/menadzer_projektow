using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lista_projektow
{
    public class Project
    {
        public String Title { get; set; }
        public String Technology { get; set; }
        public int Difficulty { get; set; }
        public String Status { get; set; }
        public Color StatusColor => Status switch
        {
            "Ukończony" => Colors.Green,
            "W trakcie" => Colors.Orange,
            _ => Colors.Red
        };
    }
}
