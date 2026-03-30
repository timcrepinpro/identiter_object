namespace identiter_des_object;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        Produit p1 = new Produit("c1castj", "bonjour", 50);
        Produit p2 = new Produit("c1castj", "bonjour", 50);
        Produit p3 = p1; 
        ProduitPerissable p4 = new ProduitPerissable("B05", "Lait", 15, 5);
        
        Console.WriteLine(p1.ToString);
        Console.WriteLine(p2.ToString);
        Console.WriteLine(p1.Equals(p2));
        Console.WriteLine(p1.Equals(p3));

        HashSet<ProduitPerissable> perisable = new HashSet<ProduitPerissable>();


        HashSet<Produit> panier = new HashSet<Produit>();
        panier.Add(p1);
        panier.Add(p2);
        panier.Add(p4);
        Console.WriteLine(panier.Count);
        Console.WriteLine(p1.GetType());

        List<Object> inventaire = new List<Object> { 
            5,"coucou",
            new Produit("c1castj", "bonjour", 50),
            new Produit("c1castj", "bonjour", 50),
            new ProduitPerissable("B05", "Lait", 15, 5)
        };
        foreach (object paire in inventaire)
        {
            Console.WriteLine(paire.GetType());
            Console.WriteLine(paire.ToString());
        }

        


    }
}




/*
ex2 
question 3
le test renvoirai False


*/
