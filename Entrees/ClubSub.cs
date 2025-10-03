using SubHero.Data.Enums;

namespace SubHero.Data
{
    /// <summary>
    /// The definition of the ClubSub class
    /// </summary>
    public class ClubSub
    {
        /// <summary>
        /// The name of the ClubSub instance
        /// </summary>
        /// <remarks>
        /// This is an example of an get-only autoproperty with a default value
        /// </remarks>
        public string Name { get; } = "Club Sub";

        /// <summary>
        /// The description of this sandwich
        /// </summary>
        /// <remarks>
        /// This is also a get-only autoproperty, but it was declared using lambda syntax
        /// </remarks>
        public string Description => "Classic club sandwich stacked high";

        /// <summary>
        /// Whether this sandwich contains turkey
        /// </summary>
        public bool Turkey { get; set; } = true;

        /// <summary>
        /// Whether this sandwich contains ham
        /// </summary>
        public bool Ham { get; set; } = true;

        /// <summary>
        /// if the sandwich contains bacon
        /// </summary>
        public bool Bacon { get; set; } = true;
           /// <summary>
           /// if the sandwich has cheddar cheese
           /// </summary>
        public bool CheddarCheese { get; set; } = true;
        /// <summary>
        /// if the sandwich has chipotle mayo
        /// </summary>
        public bool ChipotleMayo { get; set; } = true;
        /// <summary>
        /// if the sandwich has chipotle lettuce
        /// </summary>
        public bool Lettuce { get; set; } = true;
        /// <summary>
        /// if the sandwich has chipotle tomato
        /// </summary>
        public bool Tomato { get; set; } = true;
        /// <summary>
        /// if the sandwich has chipotle red onion
        /// </summary>
        public bool RedOnion { get; set; } = true;
        /// <summary>
        /// if the sandwich has chipotle swiss cheese
        /// </summary>
        public bool SwissCheese { get; set; } = false;
        /// <summary>
        /// if the sandwich has chipotle Avocado
        /// </summary>
        public bool Avocado { get; set; } = false;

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
                decimal basePrice = 8.99m; // Medium price
                decimal cost = Size switch
                {
                    SizeType.Small => basePrice - 3.00m,
                    SizeType.Medium => basePrice,
                    SizeType.Large => basePrice + 2.00m,
                    _ => basePrice
                };

                if(CheddarCheese && SwissCheese)
                {
                    cost += 1.00m;
                }
                if (Avocado)
                {
                    cost += 1.00m;
                }

                return cost;
            }
        }

        /// <summary>
        /// The total number of calories in this sandwich based on bread type, size, and ingredients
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
                if (Turkey) ingredientCals += 80;
                if (Ham) ingredientCals += 80;
                if (Bacon) ingredientCals += 100;
                if (CheddarCheese) ingredientCals += 80;
                if (ChipotleMayo) ingredientCals += 100;
                if (Lettuce) ingredientCals += 5;
                if (Tomato) ingredientCals += 10;
                if (RedOnion) ingredientCals += 5;
                if (SwissCheese) ingredientCals += 80;
                if (Avocado) ingredientCals += 100;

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
        /// Information for the preparation of this sandwich
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                List<string> instructions = new();
                
                // Add size if not a wrap
                if (Bread != BreadType.Wrap)
                {
                    instructions.Add(Size.ToString());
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
                    instructions.Add($"Use {breadName}");
                }

                if (!Turkey) instructions.Add("Hold Turkey");
                if (!Ham) instructions.Add("Hold Ham");
                if (!Bacon) instructions.Add("Hold Bacon");
                if (!CheddarCheese) instructions.Add("Hold Cheddar Cheese");
                if (!ChipotleMayo) instructions.Add("Hold Chipotle Mayo");
                if (!Lettuce) instructions.Add("Hold Lettuce");
                if (!Tomato) instructions.Add("Hold Tomato");
                if (!RedOnion) instructions.Add("Hold Red Onion");
                if (SwissCheese) instructions.Add("Add Swiss Cheese");
                if (Avocado) instructions.Add("Add Avocado");

                return instructions;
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