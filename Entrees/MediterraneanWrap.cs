using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data
{
    /// <summary>
    /// A class representing a Mediterranean Wrap
    /// </summary>
    public class MediterraneanWrap
    {
        /// <summary>
        /// Name of the wrap
        /// </summary>
        public string Name { get; } = "Mediterranean Wrap";

        /// <summary>
        /// Description of the wrap
        /// </summary>
        public string Description { get; } = "A vegetarian wrap with hummus, feta, olives, and vegetables";

        /// <summary>
        /// If the wrap has hummus
        /// </summary>
        public bool Hummus { get; set; } = true;

        /// <summary>
        /// If the wrap has feta cheese
        /// </summary>
        public bool FetaCheese { get; set; } = true;

        /// <summary>
        /// If the wrap has kalamata olives
        /// </summary>
        public bool KalamataOlives { get; set; } = true;

        /// <summary>
        /// If the wrap has cucumber
        /// </summary>
        public bool Cucumber { get; set; } = true;

        /// <summary>
        /// If the wrap has tomato
        /// </summary>
        public bool Tomato { get; set; } = true;

        /// <summary>
        /// If the wrap has Italian dressing
        /// </summary>
        public bool ItalianDressing { get; set; } = true;

        /// <summary>
        /// If the wrap has roasted red peppers
        /// </summary>
        public bool RoastedRedPeppers { get; set; } = true;

        /// <summary>
        /// If the wrap has avocado
        /// </summary>
        public bool Avocado { get; set; } = false;

        /// <summary>
        /// gets the bread type of the wrap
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
        private BreadType _bread = BreadType.Wrap;

        /// <summary>
        /// size of the wrap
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
        /// sets variable to the size of the wrap
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// price of the wrap
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal basePrice = 8.99m; 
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
        /// Total calories of the wrap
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
                    _ => 220
                };

                // Add ingredient calories
                uint ingredientCals = 0;
                if (Hummus) ingredientCals += 100;
                if (FetaCheese) ingredientCals += 120;
                if (KalamataOlives) ingredientCals += 80;
                if (Cucumber) ingredientCals += 10;
                if (Tomato) ingredientCals += 15;
                if (ItalianDressing) ingredientCals += 90;
                if (RoastedRedPeppers) ingredientCals += 20;
                if (Avocado) ingredientCals += 130;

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
        /// Special preparation instructions (e.g., "Hold Tomato", "Add Avocado")
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                
                if (Bread != BreadType.Wrap)
                {
                    info.Add(Size.ToString());
                }
                
                if (Bread != BreadType.Wrap)
                {
                    string breadName = Bread switch
                    {
                        BreadType.Wheat => "Wheat Bread",
                        BreadType.Sourdough => "Sourdough Bread",
                        BreadType.Hoagie => "Hoagie",
                        _ => "Wrap"
                    };
                    info.Add($"Use {breadName}");
                }
                
                // Add ingredient modifications
                if (!Hummus) info.Add("Hold Hummus");
                if (!FetaCheese) info.Add("Hold Feta Cheese");
                if (!KalamataOlives) info.Add("Hold Kalamata Olives");
                if (!Cucumber) info.Add("Hold Cucumber");
                if (!Tomato) info.Add("Hold Tomato");
                if (!ItalianDressing) info.Add("Hold Italian Dressing");
                if (!RoastedRedPeppers) info.Add("Hold Roasted Red Peppers");
                if (Avocado) info.Add("Add Avocado");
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
