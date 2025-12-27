namespace dz12C
{
    internal class Program
    {
        static void Main()
        {
            List<Firm> firms = new List<Firm>
        {
            new Firm
            {
                Name = "Test1",
                Date = DateTime.Now.AddYears(-3),
                Type = "Test1",
                Director = "Test1 White",
                Count = 150,
                City = "Test1"
            },
            new Firm
            {
                Name = "Test2",
                Date = DateTime.Now.AddDays(-123),
                Type = "Test2",
                Director = "Test2 Black",
                Count = 80,
                City = "Test2"
            },
            new Firm
            {
                Name = "Test3 White",
                Date = DateTime.Now.AddYears(-5),
                Type = "Test1",
                Director = "Test3 Black",
                Count = 250,
                City = "Test1"
            }
        };

            var all = firms;
            var nameTest = firms.Where(x => x.Name.Contains("Test1"));
            var typeTest = firms.Where(x => x.Type == "Test1");
            var typeBoth = firms.Where(x => x.Type == "Test1" || x.Type == "Test2");
            var more100 = firms.Where(x => x.Count > 100);
            var range = firms.Where(x => x.Count >= 100 && x.Count <= 300);
            var cityTest = firms.Where(x => x.City == "Test1");
            var whiteDir = firms.Where(x => x.Director.Contains("White"));
            var oldFirm = firms.Where(x => (DateTime.Now - x.Date).TotalDays > 730);
            var days123 = firms.Where(x => (DateTime.Now - x.Date).Days == 123);
            var mix = firms.Where(x => x.Director.Contains("Black") &&
                                             x.Name.Contains("White"));

            Console.WriteLine("Firm check:");
            foreach (var x in mix)
            {
                Console.WriteLine(x);
            }

            List<Phone> phones = new List<Phone>
        {
            new Phone { Name="Test1", Maker="Test1", Price=500,  Date=new DateTime(2021,1,1) },
            new Phone { Name="Test2", Maker="Test2", Price=1200, Date=new DateTime(2023,5,1) },
            new Phone { Name="Test3", Maker="Test1", Price=300,  Date=new DateTime(2020,3,15) }
        };

            int total = phones.Count();
            int over100 = phones.Count(x => x.Price > 100);
            int rangeP = phones.Count(x => x.Price >= 400 && x.Price <= 700);
            int maker = phones.Count(x => x.Maker == "Test1");

            Phone min = phones.OrderBy(x => x.Price).First();
            Phone max = phones.OrderByDescending(x => x.Price).First();
            Phone old = phones.OrderBy(x => x.Date).First();
            Phone fresh = phones.OrderByDescending(x => x.Date).First();

            decimal avg = phones.Average(x => x.Price);

            Console.WriteLine("Phone check:");
            Console.WriteLine("Total: " + total);
            Console.WriteLine("Over100: " + over100);
            Console.WriteLine("Range: " + rangeP);
            Console.WriteLine("Maker: " + maker);
            Console.WriteLine("Avg: " + avg);
            Console.WriteLine("Min: " + min);
            Console.WriteLine("Max: " + max);
            Console.WriteLine("Old: " + old);
            Console.WriteLine("New: " + fresh);
        }
    }
}
public class Firm
{
    public string Name { get; set; }
    public DateTime Date { get; set; }
    public string Type { get; set; }
    public string Director { get; set; }
    public int Count { get; set; }
    public string City { get; set; }

    public override string ToString()
    {
        return Name + "\n" +
               Date.ToShortDateString() + "\n" +
               Type + "\n" +
               Director + "\n" +
               Count + "\n" +
               City + "\n";
    }
}

public class Phone
{
    public string Name { get; set; }
    public string Maker { get; set; }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }

    public override string ToString()
    {
        return Name + " " + Maker + " " + Price + " " + Date;
    }
}