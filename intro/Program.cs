class Compte
{
   public int numero;
   public string nom;
   public double solde; 
}

class Program
{
    static void Main(string[] args)
    {
        Compte compte1, compte2, compte3;
        compte1 = new Compte() {nom = "Jean", numero = 1, solde = 1000};
        compte2 = new Compte() {nom = "Marie", numero = 2, solde = 2000};
        compte3 = new Compte() {nom = "Pierre", numero = 3, solde = 3000};

        Console.WriteLine("AFFICHAGE AFFICHAGE AFFICHAGE AFFICHAGE");

    }
}
