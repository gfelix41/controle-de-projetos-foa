using System;
using System.Collections.Generic;
using System.Linq;
using academico.Models;

namespace academico.Repositories
{
    public class ProjetoInMemoryRepository : IProjetoRepository
    {
        private readonly List<Projeto> _projetos;
        private int _nextId = 3; 

        public ProjetoInMemoryRepository()
        {
            
            _projetos = new List<Projeto>
            {
                new Projeto { Id = 1, Nome = "Modernização da Infraestrutura Cloud", Sigla = "MIC", Ano = DateTime.Now.Year, Status = StatusProjeto.EmAndamento },
                new Projeto { Id = 2, Nome = "Aplicativo de Gestão Acadêmica", Sigla = "AGA", Ano = DateTime.Now.Year, Status = StatusProjeto.Concluido }
            };
        }

        public IEnumerable<Projeto> GetAll() => _projetos;

        public Projeto GetById(int id) => _projetos.FirstOrDefault(p => p.Id == id);

        public void Add(Projeto projeto)
        {
            projeto.Id = _nextId++;
            _projetos.Add(projeto);
        }

        public void Update(Projeto projeto)
        {
            var index = _projetos.FindIndex(p => p.Id == projeto.Id);
            if (index != -1)
            {
                _projetos[index] = projeto;
            }
        }

        public void Delete(int id)
        {
            var projeto = GetById(id);
            if (projeto != null)
            {
                _projetos.Remove(projeto);
            }
        }
    }
}
