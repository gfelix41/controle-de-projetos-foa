using System.Collections.Generic;
using academico.Models;

namespace academico.Repositories
{
    public interface IProjetoRepository
    {
        IEnumerable<Projeto> GetAll();
        Projeto GetById(int id);
        void Add(Projeto projeto);
        void Update(Projeto projeto);
        void Delete(int id);
    }
}
