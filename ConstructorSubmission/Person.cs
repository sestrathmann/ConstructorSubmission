using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorSubmission
{
    //defining Person class
    internal class Person
    {
        //defining properties
        public string Name { get; set; }
        public string FavoriteColor { get; set; }

        //defining constructor
        public Person(string name, string favoriteColor)
        {
            Name = name;
            FavoriteColor = favoriteColor;
        }

        //overloaded constructor with default favorite color
        public Person(string name) : this(name, "unknown")
        {

        }
    }
}
