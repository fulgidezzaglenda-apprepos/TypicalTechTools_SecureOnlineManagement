using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Linq;
using System.Threading.Tasks;

namespace TypicalTechTools.Models
{
    public class Product
    {
        public int Id { get; set; }
        public int ProductCode { get; set; }

        [StringLength(maximumLength: 100, MinimumLength = 2)]
        public string ProductName { get; set; }

        [Range(0,999)]
        public double ProductPrice { get; set; }

        [StringLength(maximumLength:500, MinimumLength = 20)]
        public string ProductDescription { get; set; }

        public DateTime DateCreated { get; set; }

        /// <summary>
        /// Return a CSV formatted string of the a comment object
        /// </summary>
        /// <returns></returns>
        public string ToCSVString()
        {
            return $"{ProductCode},{ProductName},{ProductPrice},{ProductDescription}";
        }
    }
}
