using SubHero.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Menu
{
    /// <summary>
    /// A class representing a fountain drink
    /// </summary>
    public class FountainDrink
    {
        /// <summary>
        /// Name of the fountain drink
        /// </summary>
        public string Name { get; } = "Fountain Drink";

        /// <summary>
        /// Description of the fountain drink
        /// </summary>
        public string Description { get; } = "Standard soda from the fountain";

        /// <summary>
        /// flavor of the soda
        /// </summary>
        public SodaType Flavor { get; set; } = SodaType.Coke;

        /// <summary>
        /// size of the drink
        /// </summary>
        public SizeType Size { get; set; } = SizeType.Medium;

        /// <summary>
        /// If the drink includes ice
        /// </summary>
        public bool Ice { get; set; } = true;

        /// <summary>
        /// price of the fountain drink
        /// </summary>
        public decimal Price
        {
            get
            {
                return Size switch
                {
                    SizeType.Small => 1.75m,
                    SizeType.Medium => 2.00m,
                    SizeType.Large => 2.50m,
                    _ => 2.00m
                };
            }
        }

        /// <summary>
        /// calories of the drink
        /// </summary>
        public uint Calories
        {
            get
            {
                uint ounces = Size switch
                {
                    SizeType.Small => 16,
                    SizeType.Medium => 20,
                    SizeType.Large => 32,
                    _ => 20
                };

                uint caloriesPerOunce = Flavor switch
                {
                    SodaType.Coke => 12,
                    SodaType.CokeZero => 0,
                    SodaType.DrPepper => 13,
                    SodaType.OrangeFanta => 13,
                    SodaType.MountainDew => 14,
                    _ => 12
                };

                return ounces * caloriesPerOunce;
            }
        }

        /// <summary>
        /// preparation information for the fountain drink
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                info.Add(Size.ToString());
                
                string flavorName = Flavor switch
                {
                    SodaType.Coke => "Coke",
                    SodaType.CokeZero => "Coke Zero",
                    SodaType.DrPepper => "Dr. Pepper",
                    SodaType.OrangeFanta => "Orange Fanta",
                    SodaType.MountainDew => "Mountain Dew",
                    _ => "Coke"
                };
                info.Add(flavorName);

                if (!Ice) info.Add("Hold Ice");

                return info;
            }
        }
    }
}
