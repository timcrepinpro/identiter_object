namespace identiter_des_object;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        Produit p1 = new Produit("c1castj", "bonjour", 50);
        Console.WriteLine(p1.ToString);
    }
}
