using System.Collections.Generic;
using ConsoleApp1.Entity;

namespace ConsoleApp1.Services
{
    public interface INoteService
    {
        void AjouterNote(Etudiant e, double valeur, string matiere); // ici on calcule appreciation dans le service
        List<Note> NotesParEtudiant(Etudiant e);
        Etudiant? MeilleurEtudiant(List<Etudiant> etudiants);
        double MoyenneClasse(List<Etudiant> etudiants);
    }
}
