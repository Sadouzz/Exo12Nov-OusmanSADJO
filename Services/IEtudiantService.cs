using System.Collections.Generic;
using ConsoleApp1.Entity;

namespace ConsoleApp1.Services
{
    public interface IEtudiantService
    {
        void AjouterEtudiant(string nom);
        List<Etudiant> ListerEtudiants();
        Etudiant? GetEtudiantById(int id);
        void SupprimerEtudiant(Etudiant e);
    }
}
