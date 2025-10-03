using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data
{
    /// <summary>
    /// A class representing an iced tea drink
    /// </summary>
    public class IcedTea
    {
        /// <summary>
        /// Name of the drink
        /// </summary>
        public string Name { get; } = "Iced Tea";

        /// <summary>
        /// Description of the drink
        /// </summary>
        public string Description { get; } = "Fresh brewed iced tea, sweetened or unsweetened";

        /// <summary>
        /// If the drink includes ice
        /// </summary>
        public bool Ice { get; set; } = true;

        /// <summary>
        /// If the iced tea is sweetened
        /// </summary>
        public bool Sweetened { get; set; } = false;

        /// <summary>
        /// size of the iced tea
        /// </summary>
        public SizeType Size { get; set; } = SizeType.Medium;

        /// <summary>
        /// price of the iced tea
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal basePrice = 2.49m; // Medium price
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
        /// Total calories of the iced tea, based on size and whether it is sweetened
        /// </summary>
        public uint Calories
        {
            get
            {
                uint baseCalories = Sweetened ? 90u : 0u;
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
        /// Special instructions for preparing the iced tea 
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                info.Add(Size.ToString());
                if (!Ice) info.Add("No Ice");
                if (Sweetened) info.Add("Sweetened");
                else info.Add("Unsweetened");
                return info;
            }
        }
    }
}

