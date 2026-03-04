using System;
namespace Audit
{
    class Auditor
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
    }
    class Business
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Address {  get; set; }
        public Auditor Auditor { get; set; }
        public void DisplayBusiness()
        {
            Console.WriteLine("-_-_-_-_-Business Information-_-_-_-_-");
            Console.WriteLine($"Name: " + Name);
            Console.WriteLine($"Type: " + Type);
            Console.WriteLine($"Address: " + Address);
            Console.WriteLine("-_-_-_-_-Auditor Information-_-_-_-_-");
            Console.WriteLine($"Auditor Name: " + Auditor.Name);
            Console.WriteLine($"Number: " + Auditor.PhoneNumber);

        }
    }
    internal class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-_-_-_-_-Business and Auditor Information-_-_-_-_-");
            Auditor auditor = new Auditor
            {
                Name = "Auditor 1",
                PhoneNumber = "1112223333"
            };
            Business business = new Business
            {
                Name = "Business 1",
                Type = "Business type 1",
                Address = "111 Main St. City, State, Zip",
                Auditor = auditor
            };
            business.DisplayBusiness();
        }
    }
}