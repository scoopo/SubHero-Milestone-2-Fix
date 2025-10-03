using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data
{

    /// <summary>
    /// A class representing an apple side item
    /// </summary>
    public class Apple
    {
        /// <summary>
        /// Name of the side item
        /// </summary>
        public string Name { get; } = "Apple";

        /// <summary>
        /// Description of the side item
        /// </summary>
        public string Description { get; } = "A crisp, fresh apple";

        /// <summary>
        /// Price of the apple
        /// </summary>
        public decimal Price { get; } = 1.49m;

        /// <summary>
        /// Calories of the apple
        /// </summary>
        public uint Calories { get; } = 95;

        /// <summary>
        /// Special instructions for preparing the apple
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                
                return new List<string>();
            }
        }
    }
}
