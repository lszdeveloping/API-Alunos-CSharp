using apiController.Models;
using Microsoft.AspNetCore.Mvc;

namespace apiController.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunosController : ControllerBase
    {
        private static List<Aluno> _alunos = new()
        {
            new Aluno { Id = 1, Nome = "Guilherme", Matricula = "123", Curso = "ADS", Ativo = true, AnoIngresso = 2024 },
            new Aluno { Id = 2, Nome = "Leonardo", Matricula = "456", Curso = "ADS", Ativo = true, AnoIngresso = 2024 },
            new Aluno { Id = 3, Nome = "Vitor", Matricula = "789", Curso = "ADS", Ativo = false, AnoIngresso = 2024 }
        };

        [HttpGet]
        public IEnumerable<Aluno> GetTodos()
        {
            return _alunos;
        }

        [HttpGet("{id}")]
        public Aluno? GetPorId(int id)
        {
            return _alunos.FirstOrDefault(a => a.Id == id);
        }

        [HttpPost]
        public Aluno Adicionar(Aluno novoAluno)
        {
            int novoId = _alunos.Any() ? _alunos.Max(a => a.Id) + 1 : 1;
            novoAluno.Id = novoId;
            _alunos.Add(novoAluno);
            return novoAluno;
        }

        [HttpPut("{id}")]
        public Aluno? Atualizar(int id, Aluno alunoAtualizado)
        {
            if (alunoAtualizado == null || alunoAtualizado.Id != id)
            {
                return null;
            }

            var existente = _alunos.FirstOrDefault(a => a.Id == id);

            if (existente == null)
            {
                return null;
            }

            existente.Nome = alunoAtualizado.Nome;
            existente.Matricula = alunoAtualizado.Matricula;
            existente.Curso = alunoAtualizado.Curso;
            existente.Ativo = alunoAtualizado.Ativo;
            existente.AnoIngresso = alunoAtualizado.AnoIngresso;

            return existente;
        }

        [HttpDelete("{id}")]
        public bool Remover(int id)
        {
            var existente = _alunos.FirstOrDefault(a => a.Id == id);

            if (existente == null)
            {
                return false;
            }

            _alunos.Remove(existente);
            return true;
        }

        [HttpGet("buscar-nome")]
        public IEnumerable<Aluno> BuscarPorNome([FromQuery] string q)
        {
            return _alunos.Where(a => a.Nome.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        [HttpGet("buscar-curso")]
        public IEnumerable<Aluno> BuscarPorCurso([FromQuery] string q)
        {
            return _alunos.Where(a => a.Curso.Contains(q, StringComparison.OrdinalIgnoreCase));
        }
    }
}
