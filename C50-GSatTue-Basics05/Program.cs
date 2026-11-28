namespace C50_GSatTue_Basics05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1

            //Book book = new Book();
            //Console.WriteLine(book.password);

            // compiler gives error, because you cannot access private members outside its own class 

            #endregion

            #region Question 2

            //Book book=new Book();
            //Console.WriteLine(book.copiesInStock);

            // yes,beacause you can access internal members in the same project of the class.

            #endregion

            #region Question 3

            //Book book = new Book();
            //book.Title = "C# Basics";
            //Console.WriteLine(book.Title);

            #endregion

            #region Question 4

            //Book book = new Book();
            //book.genre = Genre.Science;
            //Console.WriteLine(book.genre);

            #endregion

            #region Question 5

            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);


            #endregion

            #region Question 6

            //int genreNumber = 1;
            //Console.WriteLine((Genre)genreNumber);

            #endregion

            #region Question 7

            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());

            #endregion

            #region Question 8

            //string genreText = "Science";
            //Genre genre=Enum.Parse<Genre>(genreText);
            //Console.WriteLine(genre);

            #endregion

            #region Question 9

            //string genreText = "Mystery";  

            //bool isparsed=Enum.TryParse<Genre>(genreText, out Genre genre);

            //if(isparsed)
            //    Console.WriteLine(genre);
            //else
            //    Console.WriteLine("Unknown genre");

            #endregion
        }
    }
}
