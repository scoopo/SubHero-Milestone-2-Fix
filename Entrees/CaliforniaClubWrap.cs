using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data
{
    /// <summary>
    /// A class representing a California Club Wrap
    /// </summary>
    public class CaliforniaClubWrap
    {
        /// <summary>
        /// Name of the wrap
        /// </summary>
        public string Name { get; } = "California Club Wrap";

        /// <summary>
        /// Description of the wrap
        /// </summary>
        public string Description { get; } = "A fresh wrap with turkey, bacon, avocado, and vegetables";

        /// <summary>
        /// If the wrap has turkey
        /// </summary>
        public bool Turkey { get; set; } = true;

        /// <summary>
        /// If the wrap has bacon
        /// </summary>
        public bool Bacon { get; set; } = true;

        /// <summary>
        /// If the wrap has avocado
        /// </summary>
        public bool Avocado { get; set; } = true;

        /// <summary>
        /// If the wrap has Swiss cheese
        /// </summary>
        public bool SwissCheese { get; set; } = true;

        /// <summary>
        /// If the wrap has mayonnaise
        /// </summary>
        public bool Mayo { get; set; } = true;

        /// <summary>
        /// If the wrap has sprouts
        /// </summary>
        public bool Sprouts { get; set; } = true;

        /// <summary>
        /// If the wrap has tomato
        /// </summary>
        public bool Tomato { get; set; } = true;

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
        private SizeType _size = SizeType.Medium;

        public decimal Price
        {
            get
            {
                decimal basePrice = 9.49m;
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
                uint baseCals = Bread switch
                {
                    BreadType.Wrap => 220,
                    BreadType.Wheat => 250,
                    BreadType.Sourdough => 250,
                    BreadType.Hoagie => 290,
                    _ => 220
                };

                uint ingredientCals = 0;
                if (Turkey) ingredientCals += 80;
                if (Bacon) ingredientCals += 150;
                if (Avocado) ingredientCals += 130;
                if (SwissCheese) ingredientCals += 100;
                if (Mayo) ingredientCals += 90;
                if (Sprouts) ingredientCals += 10;
                if (Tomato) ingredientCals += 15;

                uint totalCals = baseCals + ingredientCals;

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
        /// Special preparation instruction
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
                if (!Turkey) info.Add("Hold Turkey");
                if (!Bacon) info.Add("Hold Bacon");
                if (!Avocado) info.Add("Hold Avocado");
                if (!SwissCheese) info.Add("Hold Swiss Cheese");
                if (!Mayo) info.Add("Hold Mayo");
                if (!Sprouts) info.Add("Hold Sprouts");
                if (!Tomato) info.Add("Hold Tomato");
                return info;
            }
        }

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
