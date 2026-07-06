using System;

namespace ConsoleApp1
{
    class Product
    {
        string name;
        string description;
        int price;
        int qty;

        public void setProductDetail(string name, string description, int price)
        {
            this.name = name;
            this.description = description;
            this.price = price;
            this.qty = 100;
        }

        public string getDetail()
        {
            return "Product name: " + this.name +
                   "\nProduct description: " + this.description +
                   "\nProduct price: " + this.price +
                   "\nProduct Qty: " + this.qty;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Product p = new Product();

            p.setProductDetail("iphone 17", "pro max", 2000);

            Console.WriteLine(p.getDetail());

            Console.ReadLine();
        }
    }
}