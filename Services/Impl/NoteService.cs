using System.Collections.Generic;
using System.Linq;
using ConsoleApp1.Entity;
using ConsoleApp1.Repository;

namespace ConsoleApp1.Services.Impl
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository noteRepository;

        public NoteService(INoteRepository noteRepository)
        {
            this.noteRepository = noteRepository;
        }

        public void AjouterNote(Etudiant e, double valeur, string matiere)
        {
            string appreciation = "";
            if (valeur >= 16) appreciation = "Excellent";
            else if (valeur >= 14) appreciation = "Très bien";
            else if (valeur >= 12) appreciation = "Bien";
            else if (valeur >= 10) appreciation = "Passable";
            else appreciation = "Insuffisant";

            var note = new Note
            {
                Etudiant = e,
                Valeur = valeur,
                Matiere = matiere,
                Appreciation = appreciation
            };

            noteRepository.Ajouter(note);
        }

        public List<Note> NotesParEtudiant(Etudiant e)
        {
            return noteRepository.GetAll().Where(n => n.Etudiant.Id == e.Id).ToList();
        }

        public Etudiant? MeilleurEtudiant(List<Etudiant> etudiants)
        {
            if (etudiants.Count == 0) return null;

            Etudiant? meilleur = null;
            double maxMoyenne = -1;

            foreach (var e in etudiants)
            {
                var notes = NotesParEtudiant(e);
                if (notes.Count == 0) continue;

                double moyenne = notes.Average(n => n.Valeur);
                if (moyenne > maxMoyenne)
                {
                    maxMoyenne = moyenne;
                    meilleur = e;
                }
            }

            return meilleur;
        }

        public double MoyenneClasse(List<Etudiant> etudiants)
        {
            var toutesNotes = etudiants.SelectMany(e => NotesParEtudiant(e)).ToList();
            if (toutesNotes.Count == 0) return 0;
            return toutesNotes.Average(n => n.Valeur);
        }
    }
}
