using System.Diagnostics.Contracts;
using static System.Net.Mime.MediaTypeNames;

namespace OOP5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //What is an interface in C#? Why do we use interfaces instead of depending on concrete classes directly? Mention at least three benefits of using interfaces ?

            // An interface in C# is a contract that defines a set of methods (and properties, events, or indexers) that a class must implement. It doesn't provide any method implementations, only their signatures.
            // Classes or structs that implement the interface must provide implementations for all its members.

            // Benefits of using interfaces:**

            //1. Loose Coupling:** Interfaces help decouple classes, as they define contracts without enforcing how the methods should be implemented.This allows flexibility and easier maintenance of code.
            //2. Polymorphism:** Interfaces enable polymorphism, allowing you to treat different classes that implement the same interface as if they were the same type.
            //3. Multiple Inheritance:** In C#, a class can implement multiple interfaces, thus allowing it to inherit multiple behaviors, unlike class inheritance which is limited to a single base class.

            #endregion
        }
    }
}
