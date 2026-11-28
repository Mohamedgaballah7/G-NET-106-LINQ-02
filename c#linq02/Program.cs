using LINQ.DataSources;
using LINQ.Models;

namespace c_linq02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q10 

            //var result10 = Source.ProductList.Sum(p => p.UnitsInStock);
            //  Console.WriteLine(result10);


            #endregion

            #region Q11 

            //var cheapest = Source.ProductList.Min(p => p.UnitPrice);
            //var mostExpensive = Source.ProductList.Max(p => p.UnitPrice);
            //Console.WriteLine(cheapest);
            //Console.WriteLine(mostExpensive);
            #endregion

            #region Q16 

            //var result16 = Source.ProductList.First(p => p.UnitPrice > 50);
            //Console.WriteLine(result16);

            #endregion

            #region Q17

            var result17 = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            Console.WriteLine(result17);

            #endregion
        }
    }
}
