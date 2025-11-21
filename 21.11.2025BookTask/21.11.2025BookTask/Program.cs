using _21._11._2025BookTask;

public class Program
{
    public static void Main(string[] args)
    {
        Book book1 = new Book("A", "43273565", "AAA");
        Book book2 = new Book("B", "9780451", "BBB");
        Book book3 = new Book("C", "0610084", "CCC");

        Library library = new Library();

        library.AddBook(book1);
        library.AddBook(book2);
        library.AddBook(book3);

        library.BorrowBook("9780451");

        Console.WriteLine("----------------------------------------------------------------------");

        library.BorrowBook("9780451");

        Console.WriteLine("----------------------------------------------------------------------");

        library.BorrowBook("239844832445");

        Console.WriteLine("----------------------------------------------------------------------");

        library.ReturnBook("9780451");

        Console.WriteLine("----------------------------------------------------------------------");

        library.BorrowBook("9780451");
    }
}