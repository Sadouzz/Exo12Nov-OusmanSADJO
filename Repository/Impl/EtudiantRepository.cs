using System.Collections.Generic;
using ConsoleApp1.Entity;

namespace ConsoleApp1.Repository.Impl
{
    public class EtudiantRepository : IEtudiantRepository
    {
        private readonly List<Etudiant> etudiants = new List<Etudiant>();

        public void Ajouter(Etudiant e)
        {
            etudiants.Add(e);
        }

        public List<Etudiant> Lister()
        {
            return etudiants;
        }

        public Etudiant? GetById(int id)
        {
            foreach (var e in etudiants)
            {
                if (e.Id == id) return e;
            }
            return null;
        }

        public void Supprimer(Etudiant e)
        {
            etudiants.Remove(e);
        }
    }
}
