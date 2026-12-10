using System;
using System.Collections.Generic;
class CustomerQueue
{
    static void Main()
    {
        Queue<string> customers=new Queue<string>();
        customers.Enqueue("Rahul");
        customers.Enqueue("priya");
        customers.Enqueue("Amit");
        Console.WriteLine("Total customers in queue: "+customers.Count);
        foreach(string customer in customers)
        {
            Console.WriteLine(customer);
        }
        Console.WriteLine("\nServing customer: ");
        string servedCustomer=customers.Dequeue();
        Console.WriteLine(servedCustomer+" has been served.");
        Console.WriteLine("\nNext Customer");
        if(customers.Count>0)
        {
            Console.WriteLine(customers.Peek()+" is next in line.");
        }
        Console.WriteLine("\nRemaing customers in queue: "+customers.Count);
        foreach(string customer in customers)
        {
            Console.WriteLine(customer);
        }
    }
}