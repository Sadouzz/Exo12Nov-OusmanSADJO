namespace ConsoleApp1.Entity
{
    public class Note
    {
        private static int compteur = 1;
        public int Id { get; private set; }
        public Etudiant Etudiant { get; set; } = null!;
        public double Valeur { get; set; }
        public string Matiere { get; set; } = "";
        public string Appreciation { get; set; } = "";

        public Note()
        {
            Id = compteur++;
        }

        public override string ToString()
        {
            return $"{Matiere} : {Valeur}/20 - {Appreciation}";
        }
    }
}
