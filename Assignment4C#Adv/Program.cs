namespace Assignment4C_Adv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
            {
                new Book("978-3-16-148410-0","Introduction to C#",new string[] { "John Doe", "Jane Smith" }, new DateTime(2022, 5, 12),49.99m),
                new Book("978-0-13-110362-7","Clean Code",new string[] { "Robert C. Martin" },new DateTime(2008, 8, 1),39.99m),
                new Book("978-0-321-93418-1","The Pragmatic Programmer", new string[] { "Andrew Hunt", "David Thomas" },new DateTime(2019, 10, 30),59.99m)
            };
            #region a. User Defined Delegate Datatype
            Console.WriteLine("-------------Authers Of Books-----------");
            //to get Auther
            foreach (var book in books)
            {
                AuthoursFuncDelegate<Book> authoursFunc;
                authoursFunc = BookFunctions.GetAuthors;
                string[] Authors = authoursFunc.Invoke(book);
                foreach (var Author in Authors)
                {
                    Console.WriteLine(Author);
                }
            }
            #endregion
            #region b. BCL Delegates
            Console.WriteLine("-------------Titls Of Books-----------");
            //to get titls
            Func<Book, string> func = BookFunctions.GetTitle;
            LibraryEngine.ProcessBooks(books, func);
            Console.WriteLine("-------------Price Of Books-----------");
            //to get price
            Func<Book, string> func2 = BookFunctions.GetPrice;
            LibraryEngine.ProcessBooks(books, func2);
            #endregion
            #region c. Anonymous Method (GetISBN)
            Console.WriteLine("-------------ISBN Of Books-----------");
            //to get Ispn
            for (int i = 0; i < books.Count; i++)
            {
                Func<Book, string> func3 = delegate (Book book) { return books[i].ISBN; };
                string result = func3.Invoke(books[i]);
                Console.WriteLine(result);
            }
            #endregion
            #region d. Lambda Expression (GetPublicationDate)
            Console.WriteLine("-------------PublicationDate Of Books-----------");
            //GetPublicationDate
            foreach (var item in books)
            {
                Func<Book, string> funcGetPublicationDate = (Book b) => b.PublicationDate.ToString();
                string result = funcGetPublicationDate(item);
                Console.WriteLine(result);
            }

            #endregion
            #region Printing Books Using ToString
            Console.WriteLine("-----------------------------------------");
            foreach (var item in books)
            {
                Console.WriteLine(item);
                Console.WriteLine();
            } 
            #endregion
        }
    }
}
