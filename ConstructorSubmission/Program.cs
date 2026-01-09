// See https://aka.ms/new-console-template for more informationcw   

using ConstructorSubmission;
//decalring const 
const string AppName = "Person Constructor Demo";
//utilizing const
Console.WriteLine("Welcome to {0}", AppName);

//prompting user for name
Console.WriteLine("Hi! what is your name");
//placing name in variable
var name = Console.ReadLine();

//initializing person object with name
Person person = new Person(name);
//printing user's name and favorite color whihc is defaulted to unknown
Console.WriteLine("Your name is {0} and your favorite color is {1}", person.Name, person.FavoriteColor);

//prompting user to update favorite color
Console.WriteLine("Would you like to update your favorite color? If so please enter it now. If not, just press enter to exit the program.");

//placing favorite color in variable
var favoriteColor = Console.ReadLine();

//updating favorite color if user provided input, closing out program if not
if (!string.IsNullOrWhiteSpace(favoriteColor))
{
    person.FavoriteColor = favoriteColor;
    Console.WriteLine("Your favorite color has been updated to {0}", person.FavoriteColor);
}
else
{
    Console.WriteLine("I didn't want to know your favorite color anyways! Be mysterious, it will remain unknown.");
}

