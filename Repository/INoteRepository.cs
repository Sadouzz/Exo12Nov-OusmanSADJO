using System.Collections.Generic;
using ConsoleApp1.Entity;

namespace ConsoleApp1.Repository
{
    public interface INoteRepository
    {
        void Ajouter(Note n);
        List<Note> Lister();
    }
}
