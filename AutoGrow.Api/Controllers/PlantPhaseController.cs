using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoGrow.Api.Data;
using AutoGrow.Api.Models;

namespace AutoGrow.Api.Controllers;

public record LimitesDto(double VpdMin, double VpdMax);

[ApiController]
[Route("api/[controller]")]
public class PlantPhaseController : ControllerBase
{
    private readonly AppDbContext _context;

    public PlantPhaseController(AppDbContext context)
    {
        _context = context;
    }

    // Lista todas as fases
    [HttpGet]
    public async Task<IActionResult> Listar()
        => Ok(await _context.PlantPhase.OrderBy(p => p.Id).ToListAsync());

    // Fase atualmente ativa
    [HttpGet("ativa")]
    public async Task<IActionResult> ObterAtiva()
    {
        var fase = await _context.PlantPhase.FirstOrDefaultAsync(p => p.Ativa);
        return fase == null ? NotFound("Nenhuma fase ativa.") : Ok(fase);
    }

    // Ativa uma fase (desativa as demais)
    [HttpPost("{id:int}/ativar")]
    public async Task<IActionResult> Ativar(int id)
    {
        var fase = await _context.PlantPhase.FindAsync(id);
        if (fase == null)
            return NotFound();

        if (fase.Ativa)
            return Ok(fase);

        var ativas = await _context.PlantPhase.Where(p => p.Ativa).ToListAsync();
        foreach (var a in ativas)
            a.Ativa = false;

        fase.Ativa = true;
        fase.AtivadaEm = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(fase);
    }

    // Altera os limites mínimo e máximo de VPD
    [HttpPut("{id:int}/limites")]
    public async Task<IActionResult> AtualizarLimites(int id, [FromBody] LimitesDto dto)
    {
        if (dto.VpdMin < 0 || dto.VpdMin >= dto.VpdMax)
            return BadRequest("VpdMin deve ser >= 0 e menor que VpdMax.");

        var fase = await _context.PlantPhase.FindAsync(id);
        if (fase == null)
            return NotFound();

        fase.VpdMin = dto.VpdMin;
        fase.VpdMax = dto.VpdMax;

        await _context.SaveChangesAsync();
        return Ok(fase);
    }
}