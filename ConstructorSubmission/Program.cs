// See https://aka.ms/new-console-template for more informationcw   

using ConstructorSubmission;

const string AppName = "Person Constructor Demo";
Console.WriteLine("Welcome to {0}", AppName);

Console.WriteLine("Hi! what is your name");
var name = Console.ReadLine();

Person person = new Person(name);
Console.WriteLine("Your name is {0} and your favorite color is {1}", person.Name, person.FavoriteColor);

Console.WriteLine("Would you like to update your favorite color? If so please enter it now. If not, just press enter to exit the program.");

var favoriteColor = Console.ReadLine();

if (!string.IsNullOrWhiteSpace(favoriteColor))
{
    person.FavoriteColor = favoriteColor;
    Console.WriteLine("Your favorite color has been updated to {0}", person.FavoriteColor);
}
else
{
    Console.WriteLine("I didn't want to know your favorite color anyways! Be mysterious, it will remain unknown.");
}

