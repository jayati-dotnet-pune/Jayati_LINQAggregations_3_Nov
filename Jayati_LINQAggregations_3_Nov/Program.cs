using System;
using System.Collections.Generic;
using System.Linq;

namespace Jayati_LINQAggregations_3_Nov
{
    class Person
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string? Email { get; set; }
    }

    class Order
    {
        public int OrderId { get; set; }
        public int PersonId { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDate { get; set; }
    }

    class Program
    {
        static void Main()
        {
            // --- Sample data ---
            var people = new List<Person>
            {
                new Person { Id = 1, Name = "Jayati", Age = 22, Email = "jayati@example.com" },
                new Person { Id = 2, Name = "Tarak", Age = 22, Email = null },
                new Person { Id = 3, Name = "Utkarsha", Age = 35, Email = "utk@example.com" },
                new Person { Id = 4, Name = "Shreya", Age = 40, Email = "shreya@example.com" }
            };

            var orders = new List<Order>
            {
                new Order { OrderId = 1, PersonId = 1, Amount = 100m, OrderDate = new DateTime(2025,1,15) },
                new Order { OrderId = 2, PersonId = 2, Amount = 50m,  OrderDate = new DateTime(2025,2,20) },
                new Order { OrderId = 3, PersonId = 1, Amount = 75m,  OrderDate = new DateTime(2025,3,5) },
                new Order { OrderId = 4, PersonId = 3, Amount = 120m, OrderDate = new DateTime(2025,3,15) },
                new Order { OrderId = 5, PersonId = 4, Amount = 200m, OrderDate = new DateTime(2025,4,10) }
            };

            Console.WriteLine("=== LINQ Aggregation & Querying Results ===\n");

            // 1. Aggregation Operations
            Console.WriteLine("1) Aggregation Operations\n");

            // Display total number of orders and sum of amounts for each person.
            var ordersPerPerson = from p in people
                                  join o in orders on p.Id equals o.PersonId into g
                                  select new
                                  {
                                      Person = p,
                                      OrderCount = g.Count(),
                                      TotalAmount = g.Sum(x => x.Amount)
                                  };

            Console.WriteLine("Total orders and sum of amounts per person:");
            foreach (var item in ordersPerPerson)
            {
                Console.WriteLine($"{item.Person.Name}: Orders = {item.OrderCount}, TotalAmount = {item.TotalAmount:F2}");
            }
            Console.WriteLine();

            // Average order amount for people older than 30.
            var peopleOlderThan30 = people.Where(p => p.Age > 30);
            var ordersOfOlderThan30 = orders.Where(o => peopleOlderThan30.Any(p => p.Id == o.PersonId));
            if (ordersOfOlderThan30.Any())
            {
                var avgOlderThan30 = ordersOfOlderThan30.Average(o => o.Amount);
                Console.WriteLine($"Average order amount for people older than 30: {avgOlderThan30:F2}\n");
            }
            else
            {
                Console.WriteLine("No orders found for people older than 30.\n");
            }

            // Min, Max, and Average order per person.
            Console.WriteLine("Min, Max and Average order amount per person:");
            var statsPerPerson = from p in people
                                 join o in orders on p.Id equals o.PersonId into g
                                 select new
                                 {
                                     Person = p,
                                     Min = g.Any() ? g.Min(x => x.Amount) : (decimal?)null,
                                     Max = g.Any() ? g.Max(x => x.Amount) : (decimal?)null,
                                     Avg = g.Any() ? g.Average(x => x.Amount) : (decimal?)null,
                                     Count = g.Count()
                                 };

            foreach (var s in statsPerPerson)
            {
                Console.WriteLine($"{s.Person.Name}: Count={s.Count}, Min={(s.Min.HasValue ? s.Min.Value.ToString("F2") : "N/A")}, Max={(s.Max.HasValue ? s.Max.Value.ToString("F2") : "N/A")}, Avg={(s.Avg.HasValue ? s.Avg.Value.ToString("F2") : "N/A")}");
            }
            Console.WriteLine();

            // 2. Element Operators
            Console.WriteLine("2) Element Operators\n");

            var specificDate = new DateTime(2025, 3, 5);
            var singleOnDate = orders.SingleOrDefault(o => o.OrderDate.Date == specificDate.Date);
            if (singleOnDate != null)
            {
                Console.WriteLine($"Single order on {specificDate:yyyy-MM-dd}: OrderId={singleOnDate.OrderId}, PersonId={singleOnDate.PersonId}, Amount={singleOnDate.Amount:F2}");
            }
            else
            {
                Console.WriteLine($"No single order found on {specificDate:yyyy-MM-dd} (or multiple existed).");
            }

            var firstGreaterThan150 = orders.FirstOrDefault(o => o.Amount > 150m);
            if (firstGreaterThan150 != null)
            {
                Console.WriteLine($"First order with amount > 150: OrderId={firstGreaterThan150.OrderId}, PersonId={firstGreaterThan150.PersonId}, Amount={firstGreaterThan150.Amount:F2}");
            }
            else
            {
                Console.WriteLine("No order found with amount greater than 150.");
            }
            Console.WriteLine();

            // 3. Quantifier Operators
            Console.WriteLine("3) Quantifier Operators\n");

            bool allHaveOrders = people.All(p => orders.Any(o => o.PersonId == p.Id));
            Console.WriteLine($"All people have at least one order? {allHaveOrders}");

            bool anyGreaterThan250 = orders.Any(o => o.Amount > 250m);
            Console.WriteLine($"Any order with amount > 250? {anyGreaterThan250}");
            Console.WriteLine();

            // 4. Collection Conversion
            Console.WriteLine("4) Collection Conversion\n");

            var ordersByPersonName = people.ToDictionary(
                p => p.Name,
                p => orders.Where(o => o.PersonId == p.Id).ToList()
            );

            foreach (var kvp in ordersByPersonName)
            {
                Console.WriteLine($"{kvp.Key} has {kvp.Value.Count} order(s).");
            }
            Console.WriteLine();

            Console.WriteLine("Orders grouped by person (detailed):");
            foreach (var kvp in ordersByPersonName)
            {
                Console.WriteLine($"-- {kvp.Key}:");
                foreach (var ord in kvp.Value)
                {
                    Console.WriteLine($"   OrderId={ord.OrderId}, Amount={ord.Amount:F2}, Date={ord.OrderDate:yyyy-MM-dd}");
                }
                if (!kvp.Value.Any()) Console.WriteLine("   (no orders)");
            }

            Console.WriteLine("\n--- End of results ---");
        }
    }
}