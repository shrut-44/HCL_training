using System;
using System.Collections.Generic;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }

    public Product(int id, string name, double price, int stock)
    {
        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }

    public void Display()
    {
        Console.WriteLine($"{Id,-5} {Name,-20} {Price,-10:F2} {Stock}");
    }
}

class CartItem
{
    public Product Product { get; set; }
    public int Quantity { get; set; }

    public double GetTotal()
    {
        return Product.Price * Quantity;
    }

    public void Display()
    {
        Console.WriteLine($"{Product.Name,-20} {Quantity,-10} {Product.Price,-10:F2} {GetTotal():F2}");
    }
}

class ShoppingCart
{
    private List<CartItem> _items = new List<CartItem>();

    public void AddProduct(Product product, int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Quantity must be greater than zero.");
            return;
        }

        if (quantity > product.Stock)
        {
            Console.WriteLine("Not enough stock available.");
            return;
        }

        CartItem existingItem = _items.Find(item => item.Product.Id == product.Id);

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            _items.Add(new CartItem
            {
                Product = product,
                Quantity = quantity
            });
        }

        product.Stock -= quantity;
        Console.WriteLine("Product added to cart.");
    }

    public void RemoveProduct(int productId, int quantity)
    {
        CartItem item = _items.Find(cartItem => cartItem.Product.Id == productId);

        if (item == null)
        {
            Console.WriteLine("Product is not in the cart.");
            return;
        }

        if (quantity <= 0 || quantity > item.Quantity)
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }

        item.Quantity -= quantity;
        item.Product.Stock += quantity;

        if (item.Quantity == 0)
        {
            _items.Remove(item);
        }

        Console.WriteLine("Product removed from cart.");
    }

    public void DisplayCart()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Your cart is empty.");
            return;
        }

        Console.WriteLine("\nCart Items");
        Console.WriteLine($"{"Name",-20} {"Quantity",-10} {"Price",-10} {"Total"}");

        foreach (CartItem item in _items)
        {
            item.Display();
        }

        Console.WriteLine($"Grand Total: {GetGrandTotal():F2}");
    }

    public double GetGrandTotal()
    {
        double total = 0;

        foreach (CartItem item in _items)
        {
            total += item.GetTotal();
        }

        return total;
    }

    public void Checkout()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Your cart is empty.");
            return;
        }

        DisplayCart();
        Console.WriteLine("Order placed successfully.");
        _items.Clear();
    }
}

class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>
        {
            new Product(1, "Keyboard", 1200, 10),
            new Product(2, "Mouse", 600, 15),
            new Product(3, "Monitor", 8500, 5),
            new Product(4, "Headphones", 1800, 8),
            new Product(5, "USB Cable", 250, 20)
        };

        ShoppingCart cart = new ShoppingCart();
        int choice = 0;

        while (choice != 6)
        {
            Console.WriteLine("\n===== SHOPPING MENU =====");
            Console.WriteLine("1. View Products");
            Console.WriteLine("2. Add Product to Cart");
            Console.WriteLine("3. Remove Product from Cart");
            Console.WriteLine("4. View Cart");
            Console.WriteLine("5. Checkout");
            Console.WriteLine("6. Exit");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\nAvailable Products");
                    Console.WriteLine($"{"ID",-5} {"Name",-20} {"Price",-10} {"Stock"}");

                    foreach (Product product in products)
                    {
                        product.Display();
                    }
                    break;

                case 2:
                    Console.Write("Enter product ID: ");

                    if (!int.TryParse(Console.ReadLine(), out int addId))
                    {
                        Console.WriteLine("Invalid product ID.");
                        break;
                    }

                    Product selectedProduct = products.Find(product => product.Id == addId);

                    if (selectedProduct == null)
                    {
                        Console.WriteLine("Product not found.");
                        break;
                    }

                    Console.Write("Enter quantity: ");

                    if (!int.TryParse(Console.ReadLine(), out int addQuantity))
                    {
                        Console.WriteLine("Invalid quantity.");
                        break;
                    }

                    cart.AddProduct(selectedProduct, addQuantity);
                    break;

                case 3:
                    Console.Write("Enter product ID: ");

                    if (!int.TryParse(Console.ReadLine(), out int removeId))
                    {
                        Console.WriteLine("Invalid product ID.");
                        break;
                    }

                    Console.Write("Enter quantity to remove: ");

                    if (!int.TryParse(Console.ReadLine(), out int removeQuantity))
                    {
                        Console.WriteLine("Invalid quantity.");
                        break;
                    }

                    cart.RemoveProduct(removeId, removeQuantity);
                    break;

                case 4:
                    cart.DisplayCart();
                    break;

                case 5:
                    cart.Checkout();
                    break;

                case 6:
                    Console.WriteLine("Thank you for shopping.");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}
