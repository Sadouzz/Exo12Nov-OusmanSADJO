using System.Collections.Generic;
using ConsoleApp1.Entity;

namespace ConsoleApp1.Repository.Impl
{
    public class NoteRepository : INoteRepository
    {
        private readonly List<Note> notes = new List<Note>();

        public void Ajouter(Note n)
        {
            notes.Add(n);
        }

        public List<Note> Lister()
        {
            return notes;
        }
    }
}
