using SubHero.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Menu
{
    public class Sandwich
    {
        public SizeType Size { get; set; } = SizeType.Medium;   
        public BreadType Bread { get; set; }                    
    }
}
