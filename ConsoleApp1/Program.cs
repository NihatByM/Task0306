Console.Write("Bir eded daxil edin: ");
int eded = Convert.ToInt32(Console.ReadLine());

if (eded > 0)
{
    Console.WriteLine("musbetdir.");
}
else if (eded < 0)
{
    Console.WriteLine("menfidir.");
}
else
{
    Console.WriteLine("sifirdir.");
}