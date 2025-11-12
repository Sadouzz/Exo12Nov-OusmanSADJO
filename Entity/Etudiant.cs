namespace ConsoleApp1.Entity
{
    public class Etudiant
    {
        private static int compteur = 1;
        public int Id { get; private set; }
        public string NomComplet { get; set; } = "";

        public Etudiant() 
        {
            Id = compteur++;
        }

        public Etudiant(string nom)
        {
            Id = compteur++;
            NomComplet = nom ?? "";
        }

        public override string ToString()
        {
            return $"[{Id}] {NomComplet}";
        }
    }
}
