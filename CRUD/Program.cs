using CRUD;
using MySqlConnector;

Database test = new Database();
Person Thomas = new Person("Thomas", "Guendler", 2);
string input = "";
while (input != "Q")
{
    Console.WriteLine("Wählen sie aus was sie tun möchten");
    Console.WriteLine("(C)reate");
    Console.WriteLine("(R)ead");
    Console.WriteLine("(U)pdate");
    Console.WriteLine("(D)elete");
    Console.WriteLine("(Q)uit");
    input = Console.ReadKey().KeyChar.ToString();
    Console.WriteLine("");

    switch (input.ToUpperInvariant())
    {
        case "R":
            Console.WriteLine(test.Read());
            break;
        case "C":
            test.Create(Thomas);
            break;
        case "U":
            
            test.Update( Thomas);
            break;
        case "D":
            
            test.Delete(Thomas);
            break;

    }
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
    Console.Clear();
}