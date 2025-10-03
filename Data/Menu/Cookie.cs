using SubHero.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Menu
{
    /// <summary>
    /// A class representing cookies
    /// </summary>
    public class Cookies
    {
        /// <summary>
        /// Name of the cookies
        /// </summary>
        public string Name { get; } = "Cookies";

        /// <summary>
        /// Description of the cookies
        /// </summary>
        public string Description { get; } = "Freshly baked cookies in a variety of flavors";

        /// <summary>
        /// flavor of the cookies
        /// </summary>
        public CookieType Flavor { get; set; } = CookieType.ChocolateChip;

        private uint _cookieCount = 2;

        /// <summary>
        /// number of cookies
        /// </summary>
        public uint CookieCount
        {
            get => _cookieCount;
            set
            {
                if (value >= 2 && value <= 6)
                {
                    _cookieCount = value;
                }
            }
        }

        /// <summary>
        /// price of the cookies
        /// </summary>
        public decimal Price
        {
            get
            {
                uint pairs = CookieCount / 2;
                uint extra = CookieCount % 2;
                return (pairs * 3.00m) + (extra * 1.75m);
            }
        }

        /// <summary>
        /// calories of the cookies
        /// </summary>
        public uint Calories
        {
            get
            {
                uint caloriesPerCookie = Flavor switch
                {
                    CookieType.ChocolateChip => 180,
                    CookieType.OatmealRaisin => 150,
                    CookieType.Sugar => 160,
                    CookieType.PeanutButter => 190,
                    _ => 180
                };

                return CookieCount * caloriesPerCookie;
            }
        }

        /// <summary>
        /// preparation information for the cookies
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                string flavorName = Flavor switch
                {
                    CookieType.ChocolateChip => "Chocolate Chip",
                    CookieType.OatmealRaisin => "Oatmeal Raisin",
                    CookieType.Sugar => "Sugar",
                    CookieType.PeanutButter => "Peanut Butter",
                    _ => "Chocolate Chip"
                };

                return new List<string> { $"{CookieCount} {flavorName} Cookies" };
            }
        }
    }
}