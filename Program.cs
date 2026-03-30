namespace identiter_des_object;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        Produit p1 = new Produit("c1castj", "bonjour", 50);
        Produit p2 = new Produit("c1castj", "bonjour", 50);
        Produit p3 = p1;
        
        Console.WriteLine(p1.ToString);
        Console.WriteLine(p2.ToString);
        Console.WriteLine(p1.Equals(p2));
        Console.WriteLine(p1.Equals(p3));

    }
}




/*
 ex2 
question 3
le test renvoirai False


*/
