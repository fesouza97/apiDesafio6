using Microsoft.AspNetCore.Mvc;
using apiDesafio.Models;

namespace apiDesafio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TurmasController : ControllerBase
    {
        private static List<Turma> _turmas = new()
        {
            new Turma { Id = 1, Codigo = "ADS2025A", Periodo = "Matutino", Vagas = 40, Ativa = true },
            new Turma { Id = 2, Codigo = "ENG2025B", Periodo = "Noturno", Vagas = 35, Ativa = true },
            new Turma { Id = 3, Codigo = "DIR2025C", Periodo = "Vespertino", Vagas = 50, Ativa = false }
        };

        [HttpGet]
        public IEnumerable<Turma> GetTodos() => _turmas;

        [HttpGet("{id}")]
        public ActionResult<Turma> GetPorId(int id)
        {
            var turma = _turmas.FirstOrDefault(t => t.Id == id);
            if (turma == null) return NotFound();
            return turma;
        }

        [HttpPost]
        public ActionResult<Turma> Adicionar(Turma nova)
        {
            int novoId = _turmas.Any() ? _turmas.Max(t => t.Id) + 1 : 1;
            nova.Id = novoId;
            _turmas.Add(nova);
            return nova;
        }

        [HttpPut("{id}")]
        public ActionResult<Turma> Atualizar(int id, Turma atualizada)
        {
            var existente = _turmas.FirstOrDefault(t => t.Id == id);
            if (existente == null) return NotFound();
            existente.Codigo = atualizada.Codigo;
            existente.Periodo = atualizada.Periodo;
            existente.Vagas = atualizada.Vagas;
            existente.Ativa = atualizada.Ativa;
            return existente;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Deletar(int id)
        {
            var existente = _turmas.FirstOrDefault(t => t.Id == id);
            if (existente == null) return NotFound();
            _turmas.Remove(existente);
            return true;
        }

        [HttpGet("buscar-codigo")]
        public IEnumerable<Turma> BuscarPorCodigo(string q) =>
            _turmas.Where(t => t.Codigo.Contains(q, StringComparison.OrdinalIgnoreCase));

        [HttpGet("buscar-periodo")]
        public IEnumerable<Turma> BuscarPorPeriodo(string q) =>
            _turmas.Where(t => t.Periodo.Contains(q, StringComparison.OrdinalIgnoreCase));
    }
}

