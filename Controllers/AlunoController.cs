using AlunosAPI.Application.DTOs;
using AlunosAPI.Domain.Entities;
using AlunosAPI.Domain.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AlunosAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlunoController : ControllerBase
    {
        private readonly IAlunoService _service;

        public AlunoController(IAlunoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            List<Aluno> alunos = _service.GetAll();
            return Ok(alunos);
        }

        [HttpPost]
        public IActionResult Matricular([FromBody] CreateAlunoDTO aluno)
        {
            try
            {
                _service.Matricular(aluno);
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] CreateAlunoDTO aluno)
        {
            try
            {
                _service.Update(id, aluno);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                _service.Delete(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}