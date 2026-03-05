using AlunosAPI.Domain.Entities;

namespace AlunosAPI.Domain.Interfaces.IRepositories
{
    public interface IAlunoRepository
    {
        public void Create(Aluno aluno);
        public Aluno FindByEmail(string email);
        public Aluno FindById(Guid id);
        public List<Aluno> GetAll();
        public void Update(Aluno aluno);
        public void Delete(Aluno aluno);
    }
}