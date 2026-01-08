using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorSubmission
{
    internal class Person
    {
        public string Name { get; set; }
        public string FavoriteColor { get; set; }

        public Person(string name, string favoriteColor)
        {
            Name = name;
            FavoriteColor = favoriteColor;
        }

        public Person(string name) : this(name, "unknown")
        {

        }
    }
}
