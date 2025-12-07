using System.Linq;

namespace linq_15_function
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region count
            //count بنحسب عد العناصر 
            //var num = new List<int> { 1, 3, 5, 6 };
            //int n = num.Count();
            //Console.WriteLine( n);
            //var employe = new[]
            //{
            //       new { Name = "Ali", Salary = 5000, Department = "IT" },
            //     new { Name = "Ali", Salary = 7000, Department = "HR" },
            //     new { Name = "Omar", Salary = 4000, Department = "IT" },
            //     new { Name = "Sara", Salary = 6000, Department = "Finance" }

            //};
            //var countt = employe.Count(e => e.Salary == 500);//شرط هلشان يرجع العدد الناس اللى بتاخد الفلوس دى
            //Console.WriteLine(countt);
            #endregion
            #region max and min and any and average

            // var employe = new[]
            //{
            //        new { Name = "Ali", Salary = 5000, Department = "IT" },
            //      new { Name = "Ali", Salary = 7000, Department = "HR" },
            //      new { Name = "Omar", Salary = 4000, Department = "IT" },
            //      new { Name = "Sara", Salary = 6000, Department = "Finance" }

            // };
            //var employe2 = employe.Where(w=>w.Salary ==5000).Sum(e => e.Salary);

            //Console.WriteLine( employe2);
            //var em = employe.Max(e => e.Salary);
            //Console.WriteLine( em);

            //var em1 = employe.Min(e => e.Salary);
            //Console.WriteLine(em1);

            //var em11 = employe.Average(e => e.Salary);
            //Console.WriteLine(em11);
            //bool res = employe.Any(e => e.Salary > 4000);
            //Console.WriteLine( res);
            #endregion
            #region Take Skip Distinct
            //  var employe = new[]
            //{
            //         new { Name = "Ali", Salary = 5000, Department = "IT" },
            //       new { Name = "Ali", Salary = 7000, Department = "HR" },
            //       new { Name = "Omar", Salary = 6000, Department = "IT" },
            //       new { Name = "Sara", Salary = 6000, Department = "Finance" }

            //  };
            //var em = employe.Distinct(em =>em );
            //foreach (var e in em) 
            //    Console.WriteLine( e);



            //var employe2 = employe.Take(2);//معنها هات اول 2 فى اللست
            //foreach (var item in employe2)
            //{
            //    Console.WriteLine( item);
            //}
            //var em = employe.OrderBy(e => e.Salary).Take(2);
            //foreach (var item in em)
            //{
            //    Console.WriteLine( item);
            //}
            //var em = employe.Skip(2);
            //foreach (var item in em)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            //var numb = new List<int> { 10, 20,30, 30 };
            //var numc = numb.AsEnumerable().Reverse();
            //foreach (var item in numc)
            //{
            //    Console.WriteLine( item);
            //}
            //var numc1 = numb.Distinct();

            //foreach (var item1 in numc1)
            //{
            //    Console.WriteLine(item1);
            //}
            //  var employe = new[]
            //{
            //           new { Name = "Ali", Salary = 5000, Department = "IT" },
            //         new { Name = "Ali", Salary = 7000, Department = "HR" },
            //         new { Name = "Omar", Salary = 6000, Department = "IT" },
            //         new { Name = "Sara", Salary = 6000, Department = "Finance" }

            //    };
            //  var E = new List<int>() { 1, 30 };
            //bool exists = E.Contains(20); // true
            //Console.WriteLine(exists);
            //GroupBy = تجمّع الحاجات اللي شبه بعض في جروبات.
          //  var employe = new[]
          //{
          //             new { Name = "Ali", Salary = 5000, Department = "IT" },
          //           new { Name = "Ali", Salary = 7000, Department = "HR" },
          //           new { Name = "Omar", Salary = 6000, Department = "IT" },
          //           new { Name = "Sara", Salary = 6000, Department = "Finance" }

          //      };
          //  var groups = employe.GroupBy(s => s.Department);
          //  foreach (var group in groups)
          //  {
          //      Console.WriteLine($"Department: {group.Key}");

          //      foreach (var emp in group)
          //      {
          //          Console.WriteLine($" - {emp.Name}");
          //      }

          //      Console.WriteLine();
          //  }


        }
    }
}
