using System.Collections.Generic;
using ConsoleApp1.Entity;
using ConsoleApp1.Repository;

namespace ConsoleApp1.Services.Impl
{
    public class EtudiantService : IEtudiantService
    {
        private readonly IEtudiantRepository repo;

        public EtudiantService(IEtudiantRepository repository)
        {
            repo = repository;
        }

        public void AjouterEtudiant(string nom)
        {
            if (string.IsNullOrWhiteSpace(nom)) nom = "Anonyme";
            Etudiant e = new Etudiant(nom);
            repo.Ajouter(e);
        }

        public List<Etudiant> ListerEtudiants()
        {
            return repo.Lister();
        }

        public Etudiant? GetEtudiantById(int id)
        {
            return repo.GetById(id);
        }

        public void SupprimerEtudiant(Etudiant e)
        {
            repo.Supprimer(e);
        }
    }
}
