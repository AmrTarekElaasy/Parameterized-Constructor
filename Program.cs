using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parameterized_Constructor
{
    class clsPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public string PhoneNumber { get; set; }
        public clsPerson(string Name ,int Age,string PhoneNumber)
        {
            this.Name = Name;
            this.Age = Age;
            this.PhoneNumber = PhoneNumber;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            clsPerson objPerson = new clsPerson("Amr",20, "123-456-7890");
            Console.WriteLine($"Name: {objPerson.Name}, Age: {objPerson.Age}, Phone Number: {objPerson.PhoneNumber}");
            Console.ReadLine();
        }
    }
}
