namespace Assignment4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);
            #endregion

            #region Q02
            //int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            //Console.WriteLine(shelfCopies[1,0]); 
            #endregion

            #region Q03
            //PrintWelcomeMessage();
            #endregion

            #region Q04
            //PrintBookTitle("Clean Code");
            #endregion

            #region Q05
            //int pages = 400;
            //AddBonusPages(pages);
            //Console.WriteLine(pages);
            //Expect to print 400 without change , because you sent a value type passing by value
            #endregion

            #region Q06
            double[] prices = { 25.5, 40.0 };
            ApplyDiscount(prices);
            Console.WriteLine(prices[0]);
            //Expect that index 0 will be subtracted by 5 ,
            //because you sent a refrece type passing by value
            #endregion

            #region Q07
            int pages = 400;
            AddBonusPagesByRef(ref pages);
            Console.WriteLine(pages);
            //Expect to change the page value , because you sent a value type passing by ref
            #endregion

            #region Q08
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);
            #endregion

            #region Q09
            Console.WriteLine(TryGetPrice("clean code" , out double price)? $"Price : {price}" : "");
            #endregion

            #region Q10
            PrintBookInfo("clean code");
            PrintBookInfo("clean code" , 500);
            #endregion

            #region Q11
            PrintBookInfo(pages: 600, title: "clean code");
            #endregion

            #region Q12
            PrintAllTitles("clean code1", "clean code2", "clean code3");
            #endregion
        }
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        static void PrintBookTitle(string title) 
        {
            Console.WriteLine($"Book Title : {title}");
        }
        static void AddBonusPages(int pages)
        {
            pages += 50;
        }
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }
        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "clean code")
            {
                price = 25.5;
                return true;
            }
            price = 0;
            return false;
        }
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Book Title : {title} , Pages : {pages}");
        }
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
    }
}
