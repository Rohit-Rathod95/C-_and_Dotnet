using System;
using System.Collections.Generic;
class UndoOperation
{
    public static void Main()
    {
        Stack<string> operations=new Stack<string>();
        operations.Push("Type 'Hello'");
        operations.Push("Type 'World'");
        operations.Push("Delete 'World'");
        Console.WriteLine("Total operations in stack: "+operations.Count);
        foreach(string operation in operations)
        {
            Console.WriteLine(operation);
        }
        Console.WriteLine("\nUndoing last operation: ");
        string undoneOperation=operations.Pop();
        Console.WriteLine(undoneOperation+" has been undone.");
        Console.WriteLine("\nNext Operation");
        if(operations.Count>0)
        {
            Console.WriteLine(operations.Peek()+" is next to undo.");
        }
        Console.WriteLine("\nRemaining operations in stack: "+operations.Count);
        foreach(string operation in operations)
        {
            Console.WriteLine(operation);
        }
    }
}