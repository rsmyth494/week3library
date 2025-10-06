// See https://aka.ms/new-console-template for more information
using week3library;
class Program
{
    
    static void Main(string[] args)
    {
        //Create a new instance (object) of the Book class
        //Note how the object name differs from the class name
        Book book = new Book("C# for beginners", "Bill Gates", "12345678");
        //This is another book object.
        //Note that the object name is 'book1' and not 'book'
        Book book1 = new Book("C# Methods and classes", "Microsoft", "55667778");
        Console.WriteLine("Currently available books");
        //Output the book information to the console window
        book.DisplayInfo();
        book1.DisplayInfo();

        //Create new instances of the member class
        //These are created using the Member constructor in the Member class
        Member member = new Member(1, "John Smith", "1 High Street", 0790090090);
        Member member1 = new Member(2, "Mary Jones", "102 Garden Road", 0790345666);

        Console.WriteLine("Current library members");
        member.DisplayInfo();
        member1.DisplayInfo();
    }
}
