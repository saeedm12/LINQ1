using static LINQ1.ListGenerator;
namespace LINQ1

{
    internal class Program
    {
        static void Main()
        {
            #region Filteration Operators
            //var Result = ProductList.Where(P => P.UnitsInStock == 0);

            //var Result = ProductList.Where(P => P.UnitsInStock == 0 && P.UnitPrice>3);

            //foreach (var item in Result)
            //{
            //Console.WriteLine(item);
            //}

            //string[] Arr = { "Zero", "One", "two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };
            //var result = Arr.Select((name,index)=> new {Digit = index , Name = name}).Where(x=>x.Name.Length<x.Digit).Select(x=>x.Digit);


            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion
            #region Element Operators
            //var result = ProductList.First(P=> P.UnitsInStock==0);
            //Console.WriteLine($"{result.ProductName} , {result.UnitsInStock}");

            //var result = ProductList.FirstOrDefault(P=>P.UnitPrice>1000);
            //Console.WriteLine($"{result?.ProductName ?? "N/A "}");

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Where(x=>x>5).Skip(1).FirstOrDefault();
            //Console.WriteLine(result);
            #endregion
            #region Aggregate Operators
            //var result = Arr.Count(x=> x%2==0);
            //Console.WriteLine(result);

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Count();
            //Console.WriteLine(result);

            string[] words = File.ReadAllLines("dictionary_english.txt");
            ////var result = words.Sum(words => words.Length);
            ////Console.WriteLine(result);

            //var result = words.Min(x => x.Length);
            //Console.WriteLine(result);

            //var result = words.Max(x => x.Length);
            //Console.WriteLine(result);

            //var result = words.Average(x => x.Length);
            //Console.WriteLine(result);
            #endregion
            #region Ordering Operators
            //var result = ProductList.OrderBy(x => x.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.ProductName);
            //}

            //var result = ProductList.OrderByDescending(x => x.UnitsInStock);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.UnitsInStock);
            //}

            //string[] Arr = { "Zero", "One", "two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };
            //var result = Arr.OrderBy(word => word.Length).ThenBy(word=>word);
            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //}

            //var result = ProductList.OrderBy(C => C.Category).ThenByDescending(U=>U.UnitsInStock);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category} , {item.UnitsInStock}"); 
            //}
            #endregion

            #region Transformation Operators
            //var result = ProductList.Select(name=>name.ProductName).ToList();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item); 
            //}

            //var result = ProductList.Select(P => P.UnitPrice);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Price : {item}");
            //}


            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Select((value, index) => new { Value=value, Index=index }).Where(number=>number.Value==number.Index).Select(number=>number.Value);
            //foreach (var Number in result)
            //{
            //    Console.WriteLine(Number);   
            //}

            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var result = from a in numbersA
            //             from b in numbersB
            //             where a < b
            //             select new {A=a,B=b };

            //foreach (var pair in result)
            //{
            //    Console.WriteLine(pair);
            //}

            //var result = CustomerList.SelectMany(c => c.Orders).Where(c => c.Total < 500);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Total}");
            //}

            //var result = CustomerList.SelectMany(c => c.Orders).Where(c => c.OrderDate.Year >= 1998);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.OrderDate}");
            //}



            #endregion





        }
    }
}
