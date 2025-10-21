// Makes a list of Fruit.
List<string> Fruits = new List<string>() { "Dragon Fruit", "Tomato", "Lemon", "Mango", "Pear", "peach", "Lime" };
Fruits.Insert(5, "Watermellon");
Fruits.Insert(6, "pineapple");
//adds the two new  Fruits
int count = Fruits.Count();
Console.WriteLine(count);
// gets Number of Fruits and write it down.
Random Rand = new Random();
int Randomnum = Rand.Next(0,8);
Fruits.Remove(Fruits[Randomnum]);
Fruits.Remove(Fruits[Randomnum]);
Fruits.Sort();
Fruits.Reverse();
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}
Console.WriteLine("Do you want to remove a fruit from the List? Y/N");
string newfruit = Console.ReadLine() + "";
if (newfruit == "1")
{
    Console.Write(">>:");
    string Newfruit = Console.ReadLine() + "";
    Fruits.Insert(9, newfruit);
}
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}