using DataBasePractice.Context;
using DataBasePractice.Entities;

namespace DataBasePractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StepAcademyDB context = new StepAcademyDB();

            Category category1 = new Category() { CategoryName = "Elektornik" };
            Category category2 = new Category() { CategoryName = "Mebel" };

            Product product1 = new Product() { ProductName = "Iphone 17", Price = 7000, Category = category1 };
            Product product2 = new Product() { ProductName = "Samsung S23", Price = 2500, Category = category1 };
            Product product3 = new Product() { ProductName = "Xiaomi 13", Price = 2000, Category = category1 };
            Product product4 = new Product() { ProductName = "Huawei P60", Price = 2200, Category = category1 };
            Product product5 = new Product() { ProductName = "Kreslo", Price = 300, Category = category2 };


            Order order1 = new Order() { OrderName = "Order 1" };
            Order order2 = new Order() { OrderName = "Order 2" };
            Order order3 = new Order() { OrderName = "Order 3" };



            context.Products.AddRange(product1, product2, product3, product4, product5);
            context.Categories.AddRange(category1, category2);
            context.Orders.AddRange(order1, order2, order3);


            context.SaveChanges();


            void AddProduct(Product products)
            {
                context.Products.Add(products);
                context.SaveChanges();
            }

            void AddCategory(Category category)
            {
                context.Categories.Add(category);
                context.SaveChanges();

            }

            void AddOrder(Order order)
            {
                context.Orders.Add(order);
                context.SaveChanges();
            }

            vo
        }
    }
}
