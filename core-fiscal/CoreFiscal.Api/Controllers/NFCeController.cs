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
    public class NFCeController : ControllerBase 
    { 
        private readonly ApplicationDbContext _context; 

        public NFCeController(ApplicationDbContext context) 
        { 
            _context = context; 
        } 

        // GET: api/NFCe 
        [HttpGet] 
        public async Task<ActionResult<IEnumerable<NFCe>>> GetNFCes() 
        { 
            return await _context.NFCes.ToListAsync(); 
        } 

        // GET: api/NFCe/5 
        [HttpGet("{id}")] 
        public async Task<ActionResult<NFCe>> GetNFCe(int id) 
        { 
            var nFCe = await _context.NFCes.FindAsync(id); 

            if (nFCe == null) 
            { 
                return NotFound(); 
            } 

            return nFCe; 
        } 

        // POST: api/NFCe 
        [HttpPost] 
        public async Task<ActionResult<NFCe>> PostNFCe(NFCe nFCe) 
        { 
            // Simular geração de número e chave de acesso 
            nFCe.Numero = (await _context.NFCes.CountAsync() + 1).ToString("D9"); 
            nFCe.ChaveAcesso = Guid.NewGuid().ToString("N").Substring(0, 44); 
            nFCe.CreatedAt = DateTime.UtcNow; 
            nFCe.UpdatedAt = DateTime.UtcNow; 

            _context.NFCes.Add(nFCe); 
            await _context.SaveChangesAsync(); 

            return CreatedAtAction(nameof(GetNFCe), new { id = nFCe.Id }, nFCe); 
        } 
    } 
}

