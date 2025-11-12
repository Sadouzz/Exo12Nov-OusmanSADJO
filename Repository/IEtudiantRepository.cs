using System.Collections.Generic;
using ConsoleApp1.Entity;

namespace ConsoleApp1.Repository
{
    public interface IEtudiantRepository
    {
        void Ajouter(Etudiant e);
        List<Etudiant> Lister();
        Etudiant? GetById(int id);
        void Supprimer(Etudiant e);
    }
}
