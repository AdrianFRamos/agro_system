using Microsoft.AspNetCore.Mvc; 
using Microsoft.EntityFrameworkCore; 
using CoreFiscal.Api.Data; 
using CoreFiscal.Api.Models; 
using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Threading.Tasks; 

namespace CoreFiscal.Api.Controllers 
{ 
    [Route("api/[controller]")] 
    [ApiController] 
    public class NFeController : ControllerBase 
    { 
        private readonly ApplicationDbContext _context; 

        public NFeController(ApplicationDbContext context) 
        { 
            _context = context; 
        } 

        // GET: api/NFe 
        [HttpGet] 
        public async Task<ActionResult<IEnumerable<NFe>>> GetNFes() 
        { 
            return await _context.NFes.Include(n => n.Itens).ToListAsync(); 
        } 

        // GET: api/NFe/5 
        [HttpGet("{id}")] 
        public async Task<ActionResult<NFe>> GetNFe(int id) 
        { 
            var nFe = await _context.NFes.Include(n => n.Itens).FirstOrDefaultAsync(n => n.Id == id); 

            if (nFe == null) 
            { 
                return NotFound(); 
            } 

            return nFe; 
        } 

        // POST: api/NFe 
        [HttpPost] 
        public async Task<ActionResult<NFe>> PostNFe(NFe nFe) 
        { 
            // Simular geração de número e chave de acesso 
            nFe.Numero = (await _context.NFes.CountAsync() + 1).ToString("D9"); 
            nFe.ChaveAcesso = Guid.NewGuid().ToString("N").Substring(0, 44); 
            nFe.CreatedAt = DateTime.UtcNow; 
            nFe.UpdatedAt = DateTime.UtcNow; 

            _context.NFes.Add(nFe); 
            await _context.SaveChangesAsync(); 

            return CreatedAtAction(nameof(GetNFe), new { id = nFe.Id }, nFe); 
        } 

        // POST: api/NFe/5/autorizar 
        [HttpPost("{id}/autorizar")] 
        public async Task<IActionResult> AutorizarNFe(int id) 
        { 
            var nFe = await _context.NFes.FindAsync(id); 

            if (nFe == null) 
            { 
                return NotFound(); 
            } 

            if (nFe.Status == "AUTORIZADA") 
            { 
                return BadRequest("NFe já autorizada."); 
            } 

            // Simulação de autorização (integração com ZeusDFe seria aqui) 
            nFe.Status = "AUTORIZADA"; 
            nFe.UpdatedAt = DateTime.UtcNow; 

            await _context.SaveChangesAsync(); 

            return NoContent(); 
        } 

        // POST: api/NFe/5/cancelar 
        [HttpPost("{id}/cancelar")] 
        public async Task<IActionResult> CancelarNFe(int id) 
        { 
            var nFe = await _context.NFes.FindAsync(id); 

            if (nFe == null) 
            { 
                return NotFound(); 
            } 

            if (nFe.Status != "AUTORIZADA") 
            { 
                return BadRequest("Apenas NFe autorizadas podem ser canceladas."); 
            } 

            // Simulação de cancelamento 
            nFe.Status = "CANCELADA"; 
            nFe.UpdatedAt = DateTime.UtcNow; 

            await _context.SaveChangesAsync(); 

            return NoContent(); 
        } 
    } 
}

