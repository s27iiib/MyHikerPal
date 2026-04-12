using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assessment2526.Models
{
    public class SharedRoute
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Location> Coordinates { get; set; } = new List<Location>();
    }
}