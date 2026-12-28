using System;
using System.Collections.Generic;
using ConsoleApp2.Models;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            Category category = new Category();
            category.Id = 1;
            category.Name = "Electronics";

            Product product = new Product();
            product.Id = 1;
            product.Name = "Mouse";
            product.Category = category;
            product.Price = 25m;

            Item item = new Item();
            item.Id = 1;
            item.Product = product;
            item.Count = 2;

            List<Item> items = new List<Item>();
            items.Add(item);

            Order order = new Order();
            order.Id = 1;
            order.Items = items;

            decimal total = 0m;
            foreach (Item current in order.Items)
            {
                total = total + current.Product.Price * current.Count;
            }
            order.TotalAmount = total;

            Console.WriteLine(order.Id);
            Console.WriteLine(order.TotalAmount);
        }
    }
}
