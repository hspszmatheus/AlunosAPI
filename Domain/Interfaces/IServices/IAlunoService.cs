using AlunosAPI.Domain.Entities;
using AlunosAPI.Application.DTOs;

namespace AlunosAPI.Domain.Interfaces.IServices
{
    public interface IAlunoService
    {
        public void Matricular(CreateAlunoDTO aluno);
        public List<Aluno> GetAll();
        public void Update(Guid id, CreateAlunoDTO aluno);
        public void Delete(Guid id);
    }
}