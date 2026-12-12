using System;
class program
{
    static void Main(string[] args)
    {
        //Q1
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices[1]);
        //Q2
        int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
        Console.WriteLine(shelfCopies[1, 0]);
        //Q3
        PrintWelcomeMessage();
        //Q4
        PrintBookTitle("Clean Code");
        //Q5
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages);
        //Q6
        double[] prices2 = { 25.5, 40.0 };
        ApplyDiscount(prices2);
        Console.WriteLine(prices2[0]);
        //Q7
        int pages2 = 400;
        AddBonusPagesByRef(ref pages2);
        Console.WriteLine(pages2);
        //Q8
        ReplaceArray(ref prices2);
        Console.WriteLine(prices2.Length);
        //Q9
        PrintBookInfo("Clean Code");
        PrintBookInfo("Clean Code", 250);
        //Q10
        PrintBookInfo(pages: 250, title: "C# Basics");
  }
   //Q3
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }
    //Q4
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }
    //Q5
    static void AddBonusPages(int pages)
    {
        pages += 50;
    }
    //Q6
    static void ApplyDiscount(double[] prices2)
    {
        prices2[0] -= 5;
    }
    //Q7
    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }
    //Q8
    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }
    //Q9
    static void PrintBookInfo(string title , int pages = 300)
    {
        Console.WriteLine("Title: " + title + ", pages:" + pages);
    }
}