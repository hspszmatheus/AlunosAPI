namespace AlunosAPI.Domain.Entities
{
    public class Aluno : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
