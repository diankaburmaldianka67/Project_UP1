using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_UP
{
    public class ProductService
    {
        public ObservableCollection<Product> Products { get; }

        public ProductService()
        {
            Products = new ObservableCollection<Product>();
        }

        public void Add(Product product)
        {
            Products.Add(product);
        }

        public void Remove(Product product)
        {
            Products.Remove(product);
        }
    }
}

