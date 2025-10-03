using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data
{
    public class ItalianSub
    {
        /// <summary>
        /// Name of the sandwich
        /// </summary>
        public string Name { get; } = "Italian Sub";

        /// <summary>
        /// Description of the sandwich
        /// </summary>
        public string Description { get; } = "A hearty sub with salami, pepperoni, ham, cheeses, and veggies";

        /// <summary>
        /// If the sandwich has salami
        /// </summary>
        public bool Salami { get; set; } = true;

        /// <summary>
        /// If the sandwich has pepperoni
        /// </summary>
        public bool Pepperoni { get; set; } = true;

        /// <summary>
        /// If the sandwich has ham
        /// </summary>
        public bool Ham { get; set; } = true;

        /// <summary>
        /// If the sandwich has provolone cheese
        /// </summary>
        public bool ProvoloneCheese { get; set; } = true;

        /// <summary>
        /// If the sandwich has cheddar cheese
        /// </summary>
        public bool CheddarCheese { get; set; } = true;

        /// <summary>
        /// If the sandwich has lettuce
        /// </summary>
        public bool Lettuce { get; set; } = true;

        /// <summary>
        /// If the sandwich has tomato
        /// </summary>
        public bool Tomato { get; set; } = true;

        /// <summary>
        /// If the sandwich has Italian dressing
        /// </summary>
        public bool ItalianDressing { get; set; } = true;

        /// <summary>
        /// If the sandwich has roasted red peppers
        /// </summary>
        public bool RoastedRedPeppers { get; set; } = true;

        /// <summary>
        /// gets the bread type of the sub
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
        private BreadType _bread = BreadType.Hoagie;

        /// <summary>
        /// size of the sub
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
        /// sets variable to the size of the sub
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// price of the sub
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal basePrice = 9.99m; // Medium price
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
                    _ => 290
                };

                // Add ingredient calories
                uint ingredientCals = 0;
                if (Salami) ingredientCals += 150;
                if (Pepperoni) ingredientCals += 150;
                if (Ham) ingredientCals += 120;
                if (ProvoloneCheese) ingredientCals += 100;
                if (CheddarCheese) ingredientCals += 110;
                if (Lettuce) ingredientCals += 5;
                if (Tomato) ingredientCals += 10;
                if (ItalianDressing) ingredientCals += 80;
                if (RoastedRedPeppers) ingredientCals += 20;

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
        /// Special instructions for preparing the sandwich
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
                if (Bread != BreadType.Hoagie)
                {
                    string breadName = Bread switch
                    {
                        BreadType.Wheat => "Wheat Bread",
                        BreadType.Sourdough => "Sourdough Bread",
                        BreadType.Wrap => "Wrap",
                        _ => "Hoagie"
                    };
                    info.Add($"Use {breadName}");
                }
                
                if (!Salami) info.Add("Hold Salami");
                if (!Pepperoni) info.Add("Hold Pepperoni");
                if (!Ham) info.Add("Hold Ham");
                if (!ProvoloneCheese) info.Add("Hold Provolone Cheese");
                if (!CheddarCheese) info.Add("Hold Cheddar Cheese");
                if (!Lettuce) info.Add("Hold Lettuce");
                if (!Tomato) info.Add("Hold Tomato");
                if (!ItalianDressing) info.Add("Hold Italian Dressing");
                if (!RoastedRedPeppers) info.Add("Hold Roasted Red Peppers");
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
