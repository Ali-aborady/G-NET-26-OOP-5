using OOP5.interface_file;
using System.Diagnostics.Contracts;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using System.Threading.Channels;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;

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

            #region Question 2

            // Look at the following code and answer the questions below: 
            //interface IEnglishSpeaker
            //{
            //void Greet();
            //}

            //interface IArabicSpeaker
            //{
            //void Greet();
            //}

            //class Translator : IEnglishSpeaker, IArabicSpeaker
            //{
            //    public void Greet()
            //    {
            //        Console.WriteLine("Hello / Ahlan");
            //    }
            //}

            //==========================================================================================================================================

            //a) What is the problem with this design? Both interfaces have a method called Greet() 
            //    how does the class handle it currently?

            //In this design, both IEnglishSpeaker and IArabicSpeaker interfaces have a method called Greet().
            //Since both interfaces have the same method signature, the Translator class can implement the Greet() method only once
            //which will handle both interfaces.However, it becomes unclear how to differentiate between the two Greet() methods for
            //different languages(English and Arabic) without adding logic inside the method.

            //==========================================================================================================================================

            //b) How would you fix this so IEnglishSpeaker.Greet() says "Hello" and IArabicSpeaker.Greet() says "Ahlan" ?
            //    What is this technique called ?

            // You can use explicit interface implementation to solve this.This means you implement the interface methods separately for each interface:


            //class Translator : IEnglishSpeaker, IArabicSpeaker
            //        {
            //            void IEnglishSpeaker.Greet()
            //            {
            //                Console.WriteLine("Hello");
            //            }

            //            void IArabicSpeaker.Greet()
            //            {
            //                Console.WriteLine("Ahlan");
            //            }
            //        }


            // This technique is called "explicit interface implementation" With this, the methods are specifically tied to their respective interfaces
            // and can be called accordingly.

            //==========================================================================================================================================

            //c) After applying your fix, can you call Greet() directly on a Translator object(e.g., translator.Greet()) ?

            // No, you cannot call "Greet()" directly on a `Translator` object anymore because the method is explicitly implemented for the interfaces.
            // You need to cast the "Translator" object to the appropriate interface to call the "Greet()" method.

            //Translator translator = new Translator();

            //        ((IEnglishSpeaker) translator).Greet();  // Output: Hello
            //        ((IArabicSpeaker) translator).Greet();   // Output: Ahlan

            //        Translator : IEnglishSpeaker, IArabicSpeaker
            //        {
            //          void IEnglishSpeaker.Greet()
            //        {
            //            Console.WriteLine("Hello");
            //        }

            //        void IArabicSpeaker.Greet()
            //        {
            //            Console.WriteLine("Ahlan");
            //        }
            //    }

            // Shallow Copy: A shallow copy creates a new object but does not create copies of objects referenced by the original object's fields. Instead,
            // it copies references to those objects. This means changes to mutable objects in the shallow copy will reflect in the original object and vice versa.

            #endregion

            #region Question 3
            //Explain the difference between a shallow copy and a deep copy.When would you use each one? What is the risk of using a shallow copy when the object has reference - type fields ?

            // Deep Copy: A deep copy creates a new object and also recursively copies all objects referenced by the original object.This ensures that the copied object is fully independent of the original.

            // When to use:

            //Shallow Copy: Useful when you don't need to copy objects that the original object references (e.g., immutable objects or if the references are not going to be modified).
            // Deep Copy: Required when you need full independence between the original and copied objects, such as when an object contains references to other objects that may be modified.

            //Risk with Shallow Copy: 

            //If the object has reference - type fields, changes made to those referenced objects in the copied object will affect the original object, which could lead to unintended side effects.

            #endregion

            #region Question 4
            //Look at the following code and determine the output. Explain why.

            //==========================================================================================================================================

            //class Department { public string Name; }
            //  class Employee
            //  {
            //      public string Title;
            //      public Department Dept;
            //      public Employee ShallowCopy() => (Employee)this.MemberwiseClone();
            //  }

            //   var e1 = new Employee { Title = "Dev", Dept = new Department { Name = "IT" } };
            //   var e2 = e1.ShallowCopy();
            //   e2.Title = "QA";
            //   e2.Dept.Name = "Testing";

            //   Console.WriteLine($"{e1.Title} - {e1.Dept.Name}");
            //   Console.WriteLine($"{e2.Title} - {e2.Dept.Name}");

            //==========================================================================================================================================

            //Output:
            //    Dev - Testing
            //    QA - Testing

            //Explanation:

            //Since "ShallowCopy()" uses "MemberwiseClone()", it creates a new "Employee" object, but the "Dept" field is a reference to the same "Department"
            //object in both "e1" and "e2". So, when you change "Dept.Name" through "e2", it also changes in "e1" because both "e1" and "e2" point to the same "Department" object.However, the "Title" field is a value type(string), so it is copied,
            //and changing "e2.Title" doesn't affect "e1.Title".

            #endregion

            #region Part 02 Practical (Extending the Movie Ticket Booking System)

            //// a. Create a Cinema and open it
            //var cinema = new Cinema();
            //Console.WriteLine("=== Cinema Opened ===");

            //// b. Create one of each ticket type with hardcoded data and book them
            //var standardTicket = new Ticket { MovieName = "Inception", TicketType = "Standard" };
            //var vipTicket = new Ticket { MovieName = "Avengers", TicketType = "VIP" };
            //var imaxTicket = new Ticket { MovieName = "Dune", TicketType = "IMAX" };

            //standardTicket.Book();
            //vipTicket.Book();
            //imaxTicket.Book();

            //cinema.AddTicket(standardTicket);
            //cinema.AddTicket(vipTicket);
            //cinema.AddTicket(imaxTicket);

            //// c. Print all tickets
            //Console.WriteLine("--- All Tickets ---");
            //cinema.PrintAllTickets();

            //// d. Clone a VIP ticket, change the clone's movie name, and print both
            //var clonedTicket = (Ticket)vipTicket.Clone();
            //clonedTicket.MovieName = "Interstellar";

            //Console.WriteLine("\\n--- Clone Test ---");
            //Console.WriteLine("Original:");
            //vipTicket.PrintDetails();
            //Console.WriteLine("Clone:");
            //clonedTicket.PrintDetails();

            //// e. Cancel one ticket and reprint it
            //standardTicket.Cancel();
            //Console.WriteLine("\\n--- After Cancellation ---");
            //standardTicket.PrintDetails();

            //// f. Use the utility method to print an array of printable tickets
            //var tickets = new IPrintable[] { standardTicket, vipTicket, imaxTicket };
            //Console.WriteLine("\\n--- BookingHelper.PrintAll ---");
            //BookingHelper.PrintAll(tickets);

            //// g. Close the Cinema
            //Console.WriteLine("\\n=== Cinema Closed ===");

            #endregion
        }
    }
}
