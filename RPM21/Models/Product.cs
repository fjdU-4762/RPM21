using System.Collections.Generic;

namespace RPM21.Models
{
        public partial class Product
        {
            public Product()
            {
                WarehouseProducts = new HashSet<WarehouseProduct>();
            }

            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public string Manufacturer { get; set; }
            public string ImagePath { get; set; }

            public virtual ICollection<WarehouseProduct> WarehouseProducts { get; set; }
        }
    }