using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data
{
    public class Lemonade
    {
        /// <summary>
        /// Name of the drink
        /// </summary>
        public string Name { get; } = "Lemonade";

        /// <summary>
        /// Description of the drink
        /// </summary>
        public string Description { get; } = "Refreshing lemonade, available plain or strawberry flavored";

        /// <summary>
        /// If the drink includes ice
        /// </summary>
        public bool Ice { get; set; } = true;

        /// <summary>
        /// If the drink has strawberry flavor added
        /// </summary>
        public bool Strawberry { get; set; } = false;

        /// <summary>
        /// size of the lemonade
        /// </summary>
        public SizeType Size { get; set; } = SizeType.Medium;

        /// <summary>
        /// price of the lemonade
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal basePrice = 2.99m; // Medium price
                return Size switch
                {
                    SizeType.Small => basePrice - 0.25m,
                    SizeType.Medium => basePrice,
                    SizeType.Large => basePrice + 0.50m,
                    _ => basePrice
                };
            }
        }

        /// <summary>
        /// Total calories of the lemonade, based on size and flavor selection
        /// </summary>
        public uint Calories
        {
            get
            {
                uint baseCalories = 120;
                if (Strawberry) baseCalories += 40;
                return Size switch
                {
                    SizeType.Small => (uint)(baseCalories * 0.8),
                    SizeType.Medium => baseCalories,
                    SizeType.Large => (uint)(baseCalories * 1.6),
                    _ => baseCalories
                };
            }
        }

        /// <summary>
        /// Special instructions for preparing the lemonade
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                info.Add(Size.ToString());
                if (!Ice) info.Add("No Ice");
                if (Strawberry) info.Add("Add Strawberry Flavor");
                return info;
            }
        }
    }
}
