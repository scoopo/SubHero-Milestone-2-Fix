using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data
{
    /// <summary>
    /// A class representing a side salad item
    /// </summary>
    public class SideSalad
    {
        /// <summary>
        /// Name of the side item
        /// </summary>
        public string Name { get; } = "Side Salad";

        /// <summary>
        /// Description of the side item
        /// </summary>
        public string Description { get; } = "A light side salad with feta, cucumber, tomato, red onion, and ranch dressing";

        /// <summary>
        /// If the salad has feta cheese
        /// </summary>
        public bool FetaCheese { get; set; } = true;

        /// <summary>
        /// If the salad has tomato
        /// </summary>
        public bool Tomato { get; set; } = true;

        /// <summary>
        /// If the salad has cucumber
        /// </summary>
        public bool Cucumber { get; set; } = true;

        /// <summary>
        /// If the salad has red onion
        /// </summary>
        public bool RedOnion { get; set; } = true;

        /// <summary>
        /// If the salad has ranch dressing
        /// </summary>
        public bool RanchDressing { get; set; } = true;

        /// <summary>
        /// Price of the side salad
        /// </summary>
        public decimal Price { get; } = 4.99m;

        /// <summary>
        /// Total calories of the salad, based on included ingredients
        /// </summary>
        public uint Calories
        {
            get
            {
                uint cals = 0;
                if (FetaCheese) cals += 75;
                if (Tomato) cals += 10;
                if (Cucumber) cals += 10;
                if (RedOnion) cals += 5;
                if (RanchDressing) cals += 140;
                return cals;
            }
        }

        /// <summary>
        /// Special instructions for preparing the side salad (e.g., "Hold Tomato")
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                if (!FetaCheese) info.Add("Hold Feta Cheese");
                if (!Tomato) info.Add("Hold Tomato");
                if (!Cucumber) info.Add("Hold Cucumber");
                if (!RedOnion) info.Add("Hold Red Onion");
                if (!RanchDressing) info.Add("Hold Ranch Dressing");
                return info;
            }
        }
    }
}
