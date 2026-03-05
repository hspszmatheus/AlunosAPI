using AlunosAPI.Application.DTOs;
using AlunosAPI.Domain.Entities;
using AlunosAPI.Domain.Interfaces.IRepositories;
using AlunosAPI.Domain.Interfaces.IServices;

namespace AlunosAPI.Application.Services
{
    public class AlunoService : IAlunoService
    {
        private readonly IAlunoRepository _repository;

        public AlunoService(IAlunoRepository repository)
        {
            _repository = repository;
        }

        public void Matricular(CreateAlunoDTO alunoDto)
        {
            // Presença: O campo FirstName não pode ser nulo ou vazio.
            if (string.IsNullOrEmpty(alunoDto.FirstName))
                throw new Exception("FirstName não pode ser vazio.");

            // Extensão: O campo FirstName deve ter no máximo 50 caracteres.
            if (alunoDto.FirstName.Length > 50)
                throw new Exception("FirstName deve ter no máximo 50 caracteres.");

            //  Domínio: O e-mail deve obrigatoriamente terminar com @faculdade.edu.
            if (!alunoDto.Email.EndsWith("@faculdade.edu"))
                throw new Exception("Email deve terminar com @faculdade.edu.");

            // Unicidade: Antes de salvar, deve-se consultar
            // o repositório para garantir que o e-mail informado já não pertença a outro aluno.
            Aluno alunoExistente = _repository.FindByEmail(alunoDto.Email);
            if (alunoExistente != null)
                throw new Exception("Email já cadastrado.");

            // Converte DTO → Entity
            Aluno novoAluno = new Aluno();
            novoAluno.FirstName = alunoDto.FirstName;
            novoAluno.LastName = alunoDto.LastName;
            novoAluno.Email = alunoDto.Email;

            _repository.Create(novoAluno);
        }

        public List<Aluno> GetAll()
        {
            return _repository.GetAll();
        }

        public void Update(Guid id, CreateAlunoDTO alunoDto)
        {
            Aluno alunoExistente = _repository.FindById(id);
            if (alunoExistente == null)
                throw new Exception("Aluno não encontrado.");

            if (string.IsNullOrEmpty(alunoDto.FirstName))
                throw new Exception("FirstName não pode ser vazio.");

            if (alunoDto.FirstName.Length > 50)
                throw new Exception("FirstName deve ter no máximo 50 caracteres.");

            if (!alunoDto.Email.EndsWith("@faculdade.edu"))
                throw new Exception("Email deve terminar com @faculdade.edu.");

            alunoExistente.FirstName = alunoDto.FirstName;
            alunoExistente.LastName = alunoDto.LastName;
            alunoExistente.Email = alunoDto.Email;

            _repository.Update(alunoExistente);
        }

        public void Delete(Guid id)
        {
            Aluno alunoExistente = _repository.FindById(id);
            if (alunoExistente == null)
                throw new Exception("Aluno não encontrado.");

            _repository.Delete(alunoExistente);
        }
    }
}