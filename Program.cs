namespace Zadaniya
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book knijka1 = new Book();
            Book knijka2 = new Book("Война и мир", "Толстой", 1869, true);
            knijka2.PrintInfo();
            knijka1.PrintInfo();
        }
    }
}
