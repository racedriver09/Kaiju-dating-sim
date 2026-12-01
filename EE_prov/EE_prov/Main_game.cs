using System.Diagnostics;
Lizard_kiju ka = new Lizard_kiju();
ka.chosen_attributes();
string? name;

string anser_1 = "1";

Console.WriteLine("what is your name");

name = Console.ReadLine();

Console.WriteLine("you " + name + " are just a lone kaiju walking this lonley deasert loking for a mate");
Console.ReadKey();
Console.WriteLine("Thats till over the horizon you find a majestic");
Console.WriteLine("the kaiju is " + ka.size + " m tall " + " it's skin hade " + ka.skin);
Console.WriteLine("and it's face hade a " + ka.mouth);

Console.ReadKey();

Console.WriteLine("you walk up to the fellow kaiju");
Console.WriteLine("Write one of the following introductions");
Console.ReadKey();
Console.WriteLine("1.For somone so small you still couse quite the cahos, 2. wow i almost dident se you with how short you are");

if (ka.size > 300 && Console.ReadLine() == anser_1)
{
    Console.WriteLine("the kiju was happy by your compliment");

    ka.Effection += 10;
}
else { Console.WriteLine("The kaiju was insulted by your answer"); }



ka.Finnal_answer();

Console.ReadKey();


