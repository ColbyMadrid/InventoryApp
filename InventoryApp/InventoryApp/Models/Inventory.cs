using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace InventoryApp.Models
{
    public static class Inventory
    {
        public static BindingList<Part> AllParts = new BindingList<Part>();
        public static BindingList<Product> Products = new BindingList<Product>();


        public static void AddPart(Part part)
        {
            Inventory.AllParts.Add(part);
        }

        public static void AddProduct(Product product)
        {
            Inventory.Products.Add(product);
        }

        public static Part LookupPart(int partID)
        {
            foreach (Part part in AllParts)
            {
                if (part.PartID == partID)
                {
                    return part;
                }
            }
            return null;
        }

        public static Product LookupProduct(int productID)
        {
            foreach (Product product in Products)
            {
                if (product.ProductID == productID)
                {
                    return product;
                }
            }
            return null;
        }

        public static void UpdatePart(int PartID, Part newPart)
        {
            for (int i = 0; i < AllParts.Count; i++)
            {
                if (AllParts[i].PartID == PartID)
                {
                    AllParts[i] = newPart;
                    break;
                }
            }
        }

        public static void UpdateProduct(int ProductID, Product newProduct)
        {
            for (int i = 0; i < Products.Count; i++)
            {
                if (Products[i].ProductID == ProductID)
                {
                    Products[i] = newProduct;
                    break;
                }
            }
        }

        public static bool DeletePart(Part part)
        {
            return AllParts.Remove(part);
        }

        public static bool RemoveProduct (int productID)
        {
            for (int i = 0; i < Products.Count; i++)
            {
                if (Products[i].ProductID == productID)
                {
                    Products.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
    }
}
