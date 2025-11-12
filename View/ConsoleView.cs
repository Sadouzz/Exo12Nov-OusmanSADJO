using System;
using ConsoleApp1.Services;

namespace ConsoleApp1.View
{
    public class ConsoleView
    {
        private readonly IEtudiantService etudiantService;
        private readonly INoteService noteService;

        public ConsoleView(IEtudiantService etudiantService, INoteService noteService)
        {
            this.etudiantService = etudiantService;
            this.noteService = noteService;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\nMenu :");
                Console.WriteLine("1. Ajouter un étudiant");
                Console.WriteLine("2. Lister les étudiants");
                Console.WriteLine("3. Ajouter une note à un étudiant");
                Console.WriteLine("4. Afficher les notes d’un étudiant avec appréciation");
                Console.WriteLine("5. Supprimer un étudiant");
                Console.WriteLine("6. Afficher le meilleur étudiant");
                Console.WriteLine("7. Afficher la moyenne de la classe");
                Console.WriteLine("8. Quitter");
                Console.Write("Choix : ");

                string choix = Console.ReadLine() ?? "";

                switch (choix)
                {
                    case "1":
                        AjouterEtudiant();
                        break;
                    case "2":
                        ListerEtudiants();
                        break;
                    case "3":
                        AjouterNote();
                        break;
                    case "4":
                        AfficherNotes();
                        break;
                    case "5":
                        SupprimerEtudiant();
                        break;
                    case "6":
                        MeilleurEtudiant();
                        break;
                    case "7":
                        MoyenneClasse();
                        break;
                    case "8":
                        return;
                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }
            }
        }

        private void AjouterEtudiant()
        {
            Console.Write("Nom complet : ");
            string nom = Console.ReadLine() ?? "";
            etudiantService.AjouterEtudiant(nom);
            Console.WriteLine("Étudiant ajouté.");
        }

        private void ListerEtudiants()
        {
            var liste = etudiantService.ListerEtudiants();
            foreach (var e in liste)
            {
                Console.WriteLine($"[{e.Id}] {e.NomComplet}");
            }
        }

        private void AjouterNote()
        {
            // Ici, contrôle de saisie simple pour la note
            int id;
            Console.Write("ID de l'étudiant : ");
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.Write("Veuillez entrer un nombre valide : ");
            }

            var etu = etudiantService.GetEtudiantById(id);
            if (etu == null)
            {
                Console.WriteLine("Étudiant introuvable !");
                return;
            }

            Console.Write("Matière : ");
            string matiere = Console.ReadLine() ?? "";

            double valeur;
            Console.Write("Valeur (0-20) : ");
            while (!double.TryParse(Console.ReadLine(), out valeur) || valeur < 0 || valeur > 20)
            {
                Console.Write("Valeur invalide, entrez 0-20 : ");
            }

            string appreciation = "";
            if (valeur >= 16) appreciation = "Excellent";
            else if (valeur >= 14) appreciation = "Très bien";
            else if (valeur >= 12) appreciation = "Bien";
            else if (valeur >= 10) appreciation = "Passable";
            else appreciation = "Insuffisant";

            noteService.AjouterNote(etu, valeur, matiere, appreciation);
            Console.WriteLine($"Note ajoutée avec appréciation : {appreciation}");
        }

        private void AfficherNotes()
        {
            Console.Write("ID de l'étudiant : ");
            int id = int.Parse(Console.ReadLine() ?? "0");
            var etu = etudiantService.GetEtudiantById(id);
            if (etu == null)
            {
                Console.WriteLine("Étudiant introuvable !");
                return;
            }

            var notes = noteService.NotesParEtudiant(etu);
            foreach (var n in notes)
            {
                Console.WriteLine($"{n.Matiere} : {n.Valeur} - {n.Appreciation}");
            }
        }

        private void SupprimerEtudiant()
        {
            Console.Write("ID de l'étudiant à supprimer : ");
            int id = int.Parse(Console.ReadLine() ?? "0");
            etudiantService.SupprimerEtudiant(id);
            Console.WriteLine("Étudiant supprimé.");
        }

        private void MeilleurEtudiant()
        {
            var e = noteService.MeilleurEtudiant(etudiantService.ListerEtudiants());
            if (e != null)
            {
                Console.WriteLine($"Meilleur étudiant : {e.NomComplet}");
            }
            else
            {
                Console.WriteLine("Aucun étudiant ou note.");
            }
        }

        private void MoyenneClasse()
        {
            double moyenne = noteService.MoyenneClasse(etudiantService.ListerEtudiants());
            Console.WriteLine($"Moyenne de la classe : {moyenne}");
        }
    }
}
