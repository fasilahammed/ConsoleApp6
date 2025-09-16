using System;
using System.Collections.Generic;
using System.Linq;


class Program
{
     class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string City { get; set; }
    }

     static void Main(string[] args)
    {
        List<Person> people = new List<Person>
            {
            new Person { Name = "adhil", Age = 30, City = "New York" },
            new Person { Name = "fasil", Age = 27, City = "New York" },
            new Person { Name = "aflah", Age = 35, City = "Chicago" },
            new Person { Name = "rashid", Age = 28, City = "New York" },
            new Person { Name = "anshif", Age = 25, City = "Los Angeles" },

        };

        var olderThan25InNY =from person in people
            where  person.Age > 25 && person.City == "New York"
            select person;

        Console.WriteLine("People older than 25 in New York:");
        foreach (var person in olderThan25InNY)
        {
            Console.WriteLine($"{person.Name},Age:{person.Age}, city:{person.City}");
        }

        Console.WriteLine("collection of name and age only:");
        foreach (var person in people.Select(p => new { p.Name, p.Age }))
        {
            Console.WriteLine($"{person.Name}, Age: {person.Age}");
        }
    }
}