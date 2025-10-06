// See https://aka.ms/new-console-template for more information
class Book
{
    string Title;
    string Author;
    string ISBN;

    public Book(string bookTitle, string bookAuthor, string bookISBN)
    {
        Title = bookTitle;
        Author = bookAuthor;
        ISBN = bookISBN;
    }

    void DisplayInfo()
    {
        Console.WriteLine($"Book title: {Title}");
        Console.WriteLine($"Book Author: {Author}");
        Console.WriteLine($"Book ISBN: {ISBN}");
        Console.WriteLine();
    }
    static void Main(string[] args)
    {
        //Create a new instance (object) of the Book class
        //Note how the object name differs from the class name
        Book book = new Book("C# for beginners", "Bill Gates", "12345678");
   
        //This is another book object.
        //Note that the object name is 'book1' and not 'book'
        Book book1 = new Book("C# Methods and classes", "Microsoft", "55667778");

        //Output the book information to the console window
        book.DisplayInfo();
        book1.DisplayInfo();

    }
}
