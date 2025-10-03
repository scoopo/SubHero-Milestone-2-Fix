using SubHero.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Menu
{
    /// <summary>
    /// A class representing a chips side item
    /// </summary>
    public class Chips
    {
        /// <summary>
        /// Name of the chips
        /// </summary>
        public string Name { get; } = "Chips";

        /// <summary>
        /// Description of the chips
        /// </summary>
        public string Description { get; } = "Your favorite bags of crunchy deliciousness";

        /// <summary>
        /// flavor of the chips
        /// </summary>
        public ChipType Flavor { get; set; } = ChipType.Lays;

        /// <summary>
        /// price of the chips
        /// </summary>
        public decimal Price { get; } = 1.95m;

        /// <summary>
        /// calories of the chips
        /// </summary>
        public uint Calories
        {
            get
            {
                return Flavor switch
                {
                    ChipType.Lays => 240,
                    ChipType.Doritos => 250,
                    ChipType.Cheetos => 260,
                    ChipType.SunChips => 210,
                    ChipType.Pretzels => 180,
                    _ => 240
                };
            }
        }

        /// <summary>
        /// preparation information for the chips
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                return new List<string> { Flavor.ToString() };
            }
        }
    }
}
