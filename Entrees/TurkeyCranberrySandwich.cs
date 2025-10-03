using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data
{
    /// <summary>
    /// A class representing a turkey cranberry sandwich
    /// </summary>
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// A class representing a Turkey Cranberry Sandwich
    /// </summary>
    public class TurkeyCranberrySandwich
    {
        /// <summary>
        /// Name of the sandwich
        /// </summary>
        public string Name { get; } = "Turkey Cranberry Sandwich";

        /// <summary>
        /// Description of the sandwich
        /// </summary>
        public string Description { get; } = "A festive sandwich with turkey, cranberry sauce, and cream cheese";

        /// <summary>
        /// If the sandwich has turkey
        /// </summary>
        public bool Turkey { get; set; } = true;

        /// <summary>
        /// If the sandwich has cranberry sauce
        /// </summary>
        public bool CranberrySauce { get; set; } = true;

        /// <summary>
        /// If the sandwich has cream cheese
        /// </summary>
        public bool CreamCheese { get; set; } = true;

        /// <summary>
        /// If the sandwich has red onion
        /// </summary>
        public bool RedOnion { get; set; } = true;

        /// <summary>
        /// If the sandwich has provolone cheese
        /// </summary>
        public bool ProvoloneCheese { get; set; } = false;

        /// <summary>
        /// gets the bread type of the sandwich
        /// </summary>
        public BreadType Bread
        {
            get => _bread;
            set
            {
                if (CanUseBreadType(value))
                {
                    _bread = value;
                }
            }
        }
        private BreadType _bread = BreadType.Wheat;

        /// <summary>
        /// size of the sandwich
        /// </summary>
        public SizeType Size
        {
            get => _size;
            set
            {
                bool isValid = Bread switch
                {
                    BreadType.Wrap => value == SizeType.Medium,
                    BreadType.Wheat => value == SizeType.Small || value == SizeType.Medium,
                    BreadType.Sourdough => value == SizeType.Small || value == SizeType.Medium,
                    BreadType.Hoagie => true,
                    _ => false
                };
                if (isValid)
                {
                    _size = value;
                }
            }
        }
        /// <summary>
        /// sets variable to the size of the sandwich
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// price of the sandwich
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal basePrice = 8.49m; // Medium price
                decimal price = Size switch
                {
                    SizeType.Small => basePrice - 3.00m,
                    SizeType.Medium => basePrice,
                    SizeType.Large => basePrice + 2.00m,
                    _ => basePrice
                };
                if (CreamCheese && ProvoloneCheese) price += 1.00m;
                return price;
            }
        }

        /// <summary>
        /// Total calories of the sandwich, based on included ingredients, bread type, and size
        /// </summary>
        public uint Calories
        {
            get
            {
                // Base calories based on bread type
                uint baseCals = Bread switch
                {
                    BreadType.Wrap => 220,
                    BreadType.Wheat => 250,
                    BreadType.Sourdough => 250,
                    BreadType.Hoagie => 290,
                    _ => 250
                };

                // Add ingredient calories
                uint ingredientCals = 0;
                if (Turkey) ingredientCals += 80;
                if (CranberrySauce) ingredientCals += 120;
                if (CreamCheese) ingredientCals += 150;
                if (RedOnion) ingredientCals += 5;
                if (ProvoloneCheese) ingredientCals += 80;

                uint totalCals = baseCals + ingredientCals;

                // Apply size scaling
                return Size switch
                {
                    SizeType.Small => totalCals / 2,
                    SizeType.Medium => totalCals,
                    SizeType.Large => (uint)(totalCals * 1.5),
                    _ => totalCals
                };
            }
        }

        /// <summary>
        /// Special preparation instructions (e.g., "Hold Turkey", "Add Provolone Cheese")
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                
                // Add size if not a wrap
                if (Bread != BreadType.Wrap)
                {
                    info.Add(Size.ToString());
                }
                
                // Add bread type if not default
                if (Bread != BreadType.Wheat)
                {
                    string breadName = Bread switch
                    {
                        BreadType.Sourdough => "Sourdough Bread",
                        BreadType.Hoagie => "Hoagie",
                        BreadType.Wrap => "Wrap",
                        _ => "Wheat Bread"
                    };
                    info.Add($"Use {breadName}");
                }
                
                if (!Turkey) info.Add("Hold Turkey");
                if (!CranberrySauce) info.Add("Hold Cranberry Sauce");
                if (!CreamCheese) info.Add("Hold Cream Cheese");
                if (!RedOnion) info.Add("Hold Red Onion");
                if (!ProvoloneCheese) info.Add("Hold Provolone Cheese");
                if (ProvoloneCheese) info.Add("Add Provolone Cheese");
                return info;
            }
        }

        /// <summary>
        /// checks if certian sizes can use certian breads
        /// </summary>
        /// <param name="breadType">checks if bread type can be used</param>
        /// <returns>if the size of the sandwich can be used with that bread as a bool</returns>
        private bool CanUseBreadType(BreadType breadType)
        {
            return breadType switch
            {
                BreadType.Wrap => Size == SizeType.Medium,
                BreadType.Wheat => Size == SizeType.Small || Size == SizeType.Medium,
                BreadType.Sourdough => Size == SizeType.Small || Size == SizeType.Medium,
                BreadType.Hoagie => true,
                _ => false
            };
        }

    }
}
