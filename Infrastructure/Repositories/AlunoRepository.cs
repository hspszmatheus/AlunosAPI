using AlunosAPI.Domain.Entities;
using AlunosAPI.Domain.Interfaces.IRepositories;

namespace AlunosAPI.Infrastructure.Repositories
{
    public class AlunoRepository : IAlunoRepository
    {
        private static List<Aluno> _alunos = new List<Aluno>();

        public void Create(Aluno aluno)
        {
            _alunos.Add(aluno);
        }

        public Aluno FindByEmail(string email)
        {
            return _alunos.FirstOrDefault(a => a.Email == email);
        }

        public Aluno FindById(Guid id)
        {
            return _alunos.FirstOrDefault(a => a.Id == id);
        }

        public List<Aluno> GetAll()
        {
            return _alunos;
        }

        public void Update(Aluno aluno)
        {
            var alunoExistente = _alunos.FirstOrDefault(a => a.Id == aluno.Id);
            if (alunoExistente != null)
            {
                alunoExistente.FirstName = aluno.FirstName;
                alunoExistente.LastName = aluno.LastName;
                alunoExistente.Email = aluno.Email;
            }
        }

        public void Delete(Aluno aluno)
        {
            _alunos.Remove(aluno);
        }
    }
}