using System;
using System.Collections.Generic;

class Product
{
    public int productId;
    public string productName;
    public double price;
    public int availableStock;

    public Product(int id, string name, double price, int stock)
    {
        this.productId = id;
        this.productName = name;
        this.price = price;
        this.availableStock = stock;
    }
}

class CartItem
{
    public int productId;
    public string productName;
    public double price;
    public int quantity;
    public double totalPrice;

    public CartItem(int id, string name, double price, int quantity)
    {
        this.productId = id;
        this.productName = name;
        this.price = price;
        this.quantity = quantity;
        this.totalPrice = price * quantity;
    }
}

class Program
{
    static List<Product> products = new List<Product>();
    static List<CartItem> cart = new List<CartItem>();

    // 1. Display Available Products
    static void displayProducts()
    {
        Console.WriteLine("\n========== AVAILABLE PRODUCTS ==========");
        Console.WriteLine("ID\tProduct\t\tPrice\tStock");

        foreach (Product p in products)
        {
            Console.WriteLine(
                $"{p.productId}\t{p.productName,-15}\t{p.price}\t{p.availableStock}");
        }
    }

    // 2. Add Product to Cart
    static void addProduct()
    {
        Console.Write("Enter Product ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter Quantity: ");
        int qty = int.Parse(Console.ReadLine());

        if (qty <= 0)
        {
            Console.WriteLine("Invalid quantity!");
            return;
        }

        foreach (Product p in products)
        {
            if (p.productId == id)
            {
                if (qty > p.availableStock)
                {
                    Console.WriteLine("Insufficient stock!");
                    return;
                }

                // Check if product already exists in cart
                foreach (CartItem c in cart)
                {
                    if (c.productId == id)
                    {
                        c.quantity += qty;
                        c.totalPrice = c.price * c.quantity;

                        p.availableStock -= qty;

                        Console.WriteLine("Product added successfully!");
                        return;
                    }
                }

                // Add new product to cart
                cart.Add(new CartItem(
                    p.productId,
                    p.productName,
                    p.price,
                    qty
                ));

                p.availableStock -= qty;

                Console.WriteLine(
                    p.productName + " added successfully!");

                return;
            }
        }

        Console.WriteLine("Product not found!");
    }

    // 3. View Shopping Cart
    static void viewCart()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Your shopping cart is empty!");
            return;
        }

        double grandTotal = 0;

        Console.WriteLine("\n========== MY SHOPPING CART ==========");
        Console.WriteLine("ID\tProduct\t\tPrice\tQty\tTotal");

        foreach (CartItem c in cart)
        {
            Console.WriteLine(
                $"{c.productId}\t{c.productName,-15}\t" +
                $"{c.price}\t{c.quantity}\t{c.totalPrice}");

            grandTotal += c.totalPrice;
        }

        Console.WriteLine("----------------------------------------");
        Console.WriteLine("Grand Total: Rs. " + grandTotal);
    }

    // 4. Update Product Quantity
    static void updateQuantity()
    {
        Console.Write("Enter Product ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter New Quantity: ");
        int newQty = int.Parse(Console.ReadLine());

        if (newQty == 0)
        {
            Console.WriteLine("Please use Remove Product option!");
            return;
        }

        if (newQty < 0)
        {
            Console.WriteLine("Invalid quantity!");
            return;
        }

        foreach (CartItem c in cart)
        {
            if (c.productId == id)
            {
                foreach (Product p in products)
                {
                    if (p.productId == id)
                    {
                        int difference = newQty - c.quantity;

                        if (difference > p.availableStock)
                        {
                            Console.WriteLine("Insufficient stock!");
                            return;
                        }

                        p.availableStock -= difference;

                        c.quantity = newQty;
                        c.totalPrice = c.price * c.quantity;

                        Console.WriteLine(
                            "Cart quantity updated successfully!");

                        return;
                    }
                }
            }
        }

        Console.WriteLine("Product not found in cart!");
    }

    // 5. Remove Product from Cart
    static void removeProduct()
    {
        Console.Write("Enter Product ID: ");
        int id = int.Parse(Console.ReadLine());

        for (int i = 0; i < cart.Count; i++)
        {
            if (cart[i].productId == id)
            {
                foreach (Product p in products)
                {
                    if (p.productId == id)
                    {
                        // Return quantity to available stock
                        p.availableStock += cart[i].quantity;
                        break;
                    }
                }

                Console.WriteLine(
                    cart[i].productName + " removed successfully!");

                cart.RemoveAt(i);

                return;
            }
        }

        Console.WriteLine("Product not found in cart!");
    }

    // 6. Search Product
    static void searchProduct()
    {
        Console.Write("Enter Product Name or ID: ");
        string search = Console.ReadLine();

        foreach (Product p in products)
        {
            if (p.productId.ToString() == search ||
                p.productName.ToLower() == search.ToLower())
            {
                Console.WriteLine("\nProduct Found!");
                Console.WriteLine("Product ID: " + p.productId);
                Console.WriteLine("Product Name: " + p.productName);
                Console.WriteLine("Price: " + p.price);
                Console.WriteLine("Available Stock: " + p.availableStock);

                return;
            }
        }

        Console.WriteLine("Product not found!");
    }

    // 7. Generate Final Bill
    static void generateBill()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Your shopping cart is empty!");
            return;
        }

        double grandTotal = 0;
        double discountPercentage = 0;

        Console.WriteLine("\n========== FINAL INVOICE ==========");
        Console.WriteLine("ID\tProduct\t\tPrice\tQty\tTotal");

        foreach (CartItem c in cart)
        {
            Console.WriteLine(
                $"{c.productId}\t{c.productName,-15}\t" +
                $"{c.price}\t{c.quantity}\t{c.totalPrice}");

            grandTotal += c.totalPrice;
        }

        // Calculate discount percentage
        if (grandTotal >= 50000)
        {
            discountPercentage = 15;
        }
        else if (grandTotal >= 10000)
        {
            discountPercentage = 10;
        }
        else if (grandTotal >= 5000)
        {
            discountPercentage = 5;
        }
        else
        {
            discountPercentage = 0;
        }

        double discount = grandTotal * discountPercentage / 100;
        double finalAmount = grandTotal - discount;

        Console.WriteLine("----------------------------------------");
        Console.WriteLine("Grand Total: Rs. " + grandTotal);

        Console.WriteLine(
            $"Discount ({discountPercentage}%): Rs. {discount}");

        Console.WriteLine("----------------------------------------");
        Console.WriteLine("Final Payable Amount: Rs. " + finalAmount);
        Console.WriteLine("Thank you for shopping!");

        // Clear cart after purchase
        cart.Clear();
    }

    // Main Method
    public static void Main()
    {
        // Initialize available products
        products.Add(new Product(101, "Laptop", 55000, 10));
        products.Add(new Product(102, "Mouse", 500, 25));
        products.Add(new Product(103, "Keyboard", 1200, 15));
        products.Add(new Product(104, "Monitor", 12000, 8));
        products.Add(new Product(105, "Headphones", 2000, 20));

        while (true)
        {
            Console.WriteLine("\n========== ONLINE SHOPPING CART ==========");
            Console.WriteLine("1. Display Available Products");
            Console.WriteLine("2. Add Product to Cart");
            Console.WriteLine("3. View Shopping Cart");
            Console.WriteLine("4. Update Product Quantity");
            Console.WriteLine("5. Remove Product from Cart");
            Console.WriteLine("6. Search Product");
            Console.WriteLine("7. Generate Final Bill");
            Console.WriteLine("8. Exit");

            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    displayProducts();
                    break;

                case 2:
                    addProduct();
                    break;

                case 3:
                    viewCart();
                    break;

                case 4:
                    updateQuantity();
                    break;

                case 5:
                    removeProduct();
                    break;

                case 6:
                    searchProduct();
                    break;

                case 7:
                    generateBill();
                    break;

                case 8:
                    Console.WriteLine(
                        "Thank you for visiting our shopping application!");

                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}