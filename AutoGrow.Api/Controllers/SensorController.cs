using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoGrow.Api.Data;
using AutoGrow.Api.Models;
using AutoGrow.Api.Services;
using TimeZoneConverter;

namespace AutoGrow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SensorController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<SensorController> _logger;
    private static readonly TimeZoneInfo BrasiliaTz = TZConvert.GetTimeZoneInfo("America/Sao_Paulo");

    public SensorController(AppDbContext context, ILogger<SensorController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Receber([FromBody] Sensor dados)
    {
        if (dados == null)
            return BadRequest("JSON inválido.");
        
        dados.DataHora = DateTime.UtcNow;
        dados.Vpd = VpdCalculator.Calcular(dados.Temp, dados.Umid);

        _context.Sensor.Add(dados);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Salvo: {Nome} - {Temp}°C / {Umid}%",
            dados.Nome, dados.Temp, dados.Umid);
        
        return Ok(dados);
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var registros = await _context.Sensor
            .OrderByDescending(s => s.DataHora)
            .Take(50)
            .ToListAsync(); 

        var resultado = registros.Select(s => new Sensor
        {
            Id = s.Id,
            Nome = s.Nome,
            Temp = s.Temp,
            Umid = s.Umid,
            Vpd = s.Vpd,
            DataHora = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.SpecifyKind(s.DataHora, DateTimeKind.Utc),
                BrasiliaTz)
        }).ToList(); 

        return Ok(resultado);
    }

    [HttpGet("status")]
    public async Task<IActionResult> Status()
    {
        var ultima = await _context.Sensor
            .OrderByDescending(s => s.DataHora)
            .FirstOrDefaultAsync();

        if (ultima == null)
            return NotFound("Nenhuma leitura registrada.");

        var fase = await _context.PlantPhase.FirstOrDefaultAsync(p => p.Ativa);
        if (fase == null)
            return NotFound("Nenhuma fase ativa. Use POST /api/PlantPhase/{id}/ativar.");

        var vpd = ultima.Vpd ?? VpdCalculator.Calcular(ultima.Temp, ultima.Umid);

        var situacao = vpd < fase.VpdMin ? "ABAIXO"
                     : vpd > fase.VpdMax ? "ACIMA"
                     : "DENTRO";

        return Ok(new
        {
            leitura = new
            {
                nome = ultima.Nome,
                temp = ultima.Temp,
                umid = ultima.Umid,
                vpd,
                dataHora = ParaBrasilia(ultima.DataHora)
            },
            fase = new
            {
                fase.Id,
                fase.Nome,
                fase.VpdMin,
                fase.VpdMax,
                ativadaEm = fase.AtivadaEm.HasValue ? ParaBrasilia(fase.AtivadaEm.Value) : (DateTime?)null
            },
            situacao
        });
    }

    private static DateTime ParaBrasilia(DateTime utc)
        => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), BrasiliaTz);
}