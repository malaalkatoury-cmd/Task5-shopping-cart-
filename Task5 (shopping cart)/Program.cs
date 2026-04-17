// See https://aka.ms/new-console-template for more information
using System.Threading.Channels;
using Task5__shopping_cart_;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("              ********************Welcome to the Shopping Cart!********************");
        shoppingCart cart = new shoppingCart();
        while (true)
        {
            Console.WriteLine("Please choose number from 1 to 6:");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("");
            Console.WriteLine("1.Add Item \n2.View Cart \n3.Remove Item \n4.CheckOut \n5.Exit");
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }
            switch (choice)
            {
                case 1:                        // الإضافة
                   
                    Console.Write("Enter ID: ");
                    
                    int id = int.Parse(Console.ReadLine());
                    
                    Console.WriteLine("Enter the name of item");
                    
                    string name = Console.ReadLine();
                    
                    Console.WriteLine("Enter the price");
                    
                    double price = double.Parse(Console.ReadLine());
                    cart.addProduct(new product { Id = id, Name = name, Price = price });
                    
                   
                    break;

                case 2:                           //العرض
                    Console.WriteLine("-------the items in cart--------");
                    foreach (product item in cart)
                    {
                        Console.WriteLine($"the ID: {item.Id}    the name: {item.Name}   the price: {item.Price} " );
                    }
                  
                    break;

                case 3:            //الحذف
                    Console.WriteLine("Enter the ID of product you want to remove");
                    int IDRemoved = int.Parse(Console.ReadLine());
                    cart.removeProduct(IDRemoved);
                    break;

                case 4:                             //checkout
                    double totalPrice = 0;
                    foreach (product item in cart)
                    {
                        totalPrice = totalPrice + item.Price;
                    }
                        Console.WriteLine($"the total price is {totalPrice} ");
                    
                    break;
                case 5:
                    cart.undoLastAction();
                    break;
                case 6:                   // الخروج
                    Console.WriteLine("Thank you for using our system. Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }



    }
    }
}