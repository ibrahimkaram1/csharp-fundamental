using System;

namespace Inventory_Management_System
{
    internal class Program
    {
        private static int NumberProduct = 50;
        static int ProductCount = 0;

        private static string[,] ProductName = new string[NumberProduct,4];

        static void Main(string[] args)
        {
            Console.Title = "Inventory Management System";

            Console.WriteLine("\t\t\t\t=====================================================");
            Console.WriteLine("\t\t\t\t==== Welcome to the Inventory Management System =====");
            Console.WriteLine("\t\t\t\t=====================================================");
        
            PrintOptions();
            while (true)
            {     
                
            
              string option = Console.ReadLine();
              switch (option)
              {
                case "1":
                        AddProduct();
                        PrintOptions();
                    break;
                case "2":
                    ViewProducts();
                    PrintOptions();
                        break;
                case "3":
                    UpdateProduct();
                    PrintOptions();
                        break;
                case "4":
                    DeleteProduct();
                    PrintOptions();
                        break;
                case "5":
                    Console.WriteLine("Exiting the application.");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid option selected. Please try again.");
                        Environment.Exit(0);
                        break;
              }
        }   }
        private static void PrintOptions()
        {
            Console.WriteLine("1. Add Products");
            Console.WriteLine("2. View Products");
            Console.WriteLine("3. Update Products");
            Console.WriteLine("4. Delete Products");
            Console.WriteLine("5. Exit");
            Console.Write("Please select an option: ");
        }
        private static void AddProduct()
        {
            Console.WriteLine(" Please Enter The product Details.");

            Console.Write("Product ID: ");
            string productId = Console.ReadLine();
            ProductName[ProductCount, 0] = productId;

            Console.Write("Product Name: ");
            string productName = Console.ReadLine();
            ProductName[ProductCount, 1] = productName;


            

            Console.Write("Product Price: ");
            string productPrice = Console.ReadLine();
            ProductName[ProductCount, 2] = productPrice;

            Console.Write("Product Quantity: ");
            string productQuantity = Console.ReadLine();
            ProductName[ProductCount, 3] = productQuantity;
            ++ProductCount;

            Console.WriteLine("Product added successfully!");
            Console.WriteLine(
                "=======================================================================");

        } 
        private static void ViewProducts()
        {

            Console.WriteLine("=======================================================================");
            Console.WriteLine("Product ID\tProduct Name\tProduct Price\tProduct Quantity ");
            Console.WriteLine("=======================================================================");
            for (int i = 0; i < ProductCount; i++)
                {
                Console.WriteLine($"{ProductName[i, 0]}\t\t{ProductName[i, 1]}\t\t{ProductName[i, 2]}\t\t{ProductName[i, 3]}");
            }
            Console.WriteLine("=======================================================================");


        }
        private static void UpdateProduct()
        {
            Console.WriteLine(
                "=======================================================================");

            Console.Write("Enter the Product ID to update: ");

            string productId = Console.ReadLine();
            bool productFound = false;
            ProductName[ProductCount, 0] = productId;
          
            for (int i = 0; i < ProductCount; i++)
                {
                if (ProductName[i, 0] == productId)
                {
                    Console.WriteLine("Product found. Please enter the new details.");
                    Console.Write("New Product Name: ");
                    ProductName[i, 1] = Console.ReadLine();
                    Console.Write("New Product Price: ");
                    ProductName[i, 2] = Console.ReadLine();
                    Console.Write("New Product Quantity: ");
                    ProductName[i, 3] = Console.ReadLine();
                    productFound = true;
                    break;
                }
            }

        }
        private static void DeleteProduct()
        {
            Console.WriteLine("=======================================================================");
            Console.Write("Enter the Product ID to delete: ");
            string productId = Console.ReadLine();
            bool productFound = false;

            ProductName[ProductCount, 0] = productId;
            for (int i = 0; i < ProductCount; i++)
            {
                if (ProductName[i, 0] == productId)
                {
                    productFound = true;
                    for (int j = i; j < ProductCount - 1; j++)
                    {
                        ProductName[j, 0] = ProductName[j + 1, 0];
                        ProductName[j, 1] = ProductName[j + 1, 1];
                        ProductName[j, 2] = ProductName[j + 1, 2];
                        ProductName[j, 3] = ProductName[j + 1, 3];
                    }
                    --ProductCount;
                    Console.WriteLine("Product deleted successfully!");
                    Console.WriteLine("=======================================================================");
                    break;
                }
            }

        }
    }
}
