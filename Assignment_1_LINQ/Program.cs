using Assignment_1_LINQ.Data;
using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;
using System.Xml.Linq;

using static Assignment_1_LINQ.listGeneratorss;
namespace Assignment_1_LINQ
{

    using static listGeneratorss;
    internal class Program
    {
        static void Main(string[] args)
        {

            #region 1-LINQ - Restriction Operators

            //-------1------//

            //var result = from p in ProductList
            //             where p.UnitsInStock==0
            //             select p;






            //-----2------//

            //var result = ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3);
            //var result = from p in productlist
            //             where p.unitsinstock > 0 && p.unitprice > 3
            //             select p;





            //--------3------//

            //string[] Arr = { "zero", "one", "two", "three", "four",
            //     "five", "six", "seven", "eight", "nine" };

            //var result = from item in Arr.Select((name, index) => new { Digit = index, Name = name })
            //             where item.Name.Length < item.Digit
            //             select item.Digit;




            //foreach (var unit in result) 
            //    Console.WriteLine(unit);

            #endregion


            #region 2-LINQ - Element Operators

            //-------1-----//


            //var result = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);





            //-------2------//


            //var result = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);







            //-----3-----//

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };


            //var result = (from n in Arr
            //              where n > 5
            //              select n).Skip(1).FirstOrDefault();

            //Console.WriteLine(result);










            //foreach (var unit in result)
            //   Console.WriteLine(unit);




            #endregion

            #region 3-LINQ - Aggregate Operators


            //-----1-----//

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //int result = Arr.Count(n => n % 2 != 0);
            //Console.WriteLine(result);




            ///--------2--------//

            //var result = from c in customerList
            //             select new { c.CustomerName, OrderCount = c.Orders.Count() };

            //foreach (var r in result)
            //    Console.WriteLine($"{r.CustomerName}: {r.OrderCount}");


            ///-----3-------//

            //var result = from p in ProductList
            //             group p by p.Category into g
            //             select new { Category = g.Key, ProductCount = g.Count() };

            //foreach (var r in result)
            //    Console.WriteLine($"{r.Category}: {r.ProductCount}");



            //-----4-----//

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //int result = Arr.Sum();
            //Console.WriteLine(result);   


            ///------5-------//

            string[] DicEng = File.ReadAllLines("dictionary_english.txt");

            //var result =DicEng.Sum(x => x.Length);



            //------6---------//

            //var result =DicEng.Min(x=>x.Length);






            //-------7--------//

            //var result = DicEng.Max(x=>x.Length);




            //-------8-------//

            var result = DicEng.Average(x => x.Length);







            //foreach (var unit in result)
            //   Console.WriteLine(unit);

            #endregion

            #region 4-LINQ - Ordering Operators

            //-----1-----//

            //var result = from p in ProductList
            //             orderby p.ProductName
            //             select p;



            //-----------------------------------------------------
            //----2----//

            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = from w in Arr
            //             orderby w.ToLower()
            //             select w;

            //-------------------------------------------------------

            //------3-----//

            //var result = from p in ProductList
            //             orderby p.UnitsInStock descending
            //             select p;

            //-------------------------------------------------------

            //-----4-------//

            //string[] Arr = { "zero", "one", "two", "three", "four",
            //     "five", "six", "seven", "eight", "nine" };

            //var result = from d in Arr
            //             orderby d.Length, d
            //             select d;


            //-------------------------------------------------------


            //---5----//
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = from w in Arr
            //             orderby w.Length, w.ToLower()
            //             select w;


            //-------------------------------------------------------


            //-----6------//

            //var result = from p in ProductList
            //             orderby p.Category, p.UnitPrice descending
            //             select p;

            //-------------------------------------------------------

            //----7----//

            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = from w in Arr
            //             orderby w.Length, w.ToLower() descending
            //             select w;



            //---------------------------------------------------

            //----8------//
            //string[] Arr = { "zero", "one", "two", "three", "four",
            //     "five", "six", "seven", "eight", "nine" };

            //var result = (from d in Arr
            //              where d.Length > 1 && d[1] == 'i'
            //              select d).Reverse();








            //foreach (var unit in result)
            //   Console.WriteLine(unit);




            #endregion


            #region 5-LINQ -Transformation Operators

            //--1--//
            //var result = from p in ProductList
            //             select p.ProductName;

            //--2---//

            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var result = from w in words
            //             select new { Upper = w.ToUpper(), Lower = w.ToLower() };



            //---3---//

            //var result = from p in ProductList
            //             select new { p.ProductName, p.Category, Price = p.UnitPrice };


            //----4----//

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Select((value, index) => new { Index = index, Value = value, Match = (value == index) });

            //foreach (var r in result)
            //    Console.WriteLine($"Index {r.Index}, Value {r.Value}, Match = {r.Match}");



            //-----5-----//
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var result = from a in numbersA
            //             from b in numbersB
            //             where a < b
            //             select new { A = a, B = b };



            //----6---//

            //var result = from o in Orderslist
            //             where o.Total < 500.00m
            //             select o;



            //----7--//

            //var result = from o in Orderlist
            //             where o.OrderDate.Year >= 1998
            //             select o;





            #endregion


        }
    }
}
