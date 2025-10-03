using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data
{
    /// <summary>
    /// A class representing a veggie sandwich
    /// </summary>
    public class VeggieSandwich
    {
        /// <summary>
        /// Name of the sandwich
        /// </summary>
        public string Name { get; } = "Veggie Sandwich";

        /// <summary>
        /// Description of the sandwich
        /// </summary>
        public string Description { get; } = "A vegetarian sandwich with cheeses, avocado, veggies, and chipotle mayo";

        /// <summary>
        /// If the sandwich has provolone cheese
        /// </summary>
        public bool ProvoloneCheese { get; set; } = true;

        /// <summary>
        /// If the sandwich has cream cheese
        /// </summary>
        public bool CreamCheese { get; set; } = true;

        /// <summary>
        /// If the sandwich has avocado
        /// </summary>
        public bool Avocado { get; set; } = true;

        /// <summary>
        /// If the sandwich has lettuce
        /// </summary>
        public bool Lettuce { get; set; } = true;

        /// <summary>
        /// If the sandwich has tomato
        /// </summary>
        public bool Tomato { get; set; } = true;

        /// <summary>
        /// If the sandwich has cucumber
        /// </summary>
        public bool Cucumber { get; set; } = true;

        /// <summary>
        /// If the sandwich has chipotle mayo
        /// </summary>
        public bool ChipotleMayo { get; set; } = true;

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
        private BreadType _bread = BreadType.Sourdough;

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
                return Size switch
                {
                    SizeType.Small => basePrice - 3.00m,
                    SizeType.Medium => basePrice,
                    SizeType.Large => basePrice + 2.00m,
                    _ => basePrice
                };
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
                if (ProvoloneCheese) ingredientCals += 100;
                if (CreamCheese) ingredientCals += 150;
                if (Avocado) ingredientCals += 160;
                if (Lettuce) ingredientCals += 5;
                if (Tomato) ingredientCals += 10;
                if (Cucumber) ingredientCals += 10;
                if (ChipotleMayo) ingredientCals += 90;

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
        /// Special instructions for preparing the sandwich (e.g., "Hold Tomato")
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
                if (Bread != BreadType.Sourdough)
                {
                    string breadName = Bread switch
                    {
                        BreadType.Wheat => "Wheat Bread",
                        BreadType.Hoagie => "Hoagie",
                        BreadType.Wrap => "Wrap",
                        _ => "Sourdough Bread"
                    };
                    info.Add($"Use {breadName}");
                }
                
                if (!ProvoloneCheese) info.Add("Hold Provolone Cheese");
                if (!CreamCheese) info.Add("Hold Cream Cheese");
                if (!Avocado) info.Add("Hold Avocado");
                if (!Lettuce) info.Add("Hold Lettuce");
                if (!Tomato) info.Add("Hold Tomato");
                if (!Cucumber) info.Add("Hold Cucumber");
                if (!ChipotleMayo) info.Add("Hold Chipotle Mayo");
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
