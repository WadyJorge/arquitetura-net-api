using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Shared;

[ApiController]
[Route("api/[controller]")]
public class VotacaoController : ControllerBase
{
    private readonly VotacaoContext _context;
    private readonly IMemoryCache _cache; // Injeção do Cache

    public VotacaoController(VotacaoContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    [HttpGet]
    public async Task<IActionResult> GetResultados()
    {
        // Tenta pegar do cache primeiro (Rápido/Memória)
        if (!_cache.TryGetValue("ResultadosVotacao", out List<OpcaoVoto>? resultados))
        {
            // Se não tem no cache, busca no Banco (Lento/Disco)
            resultados = await _context.Opcoes.ToListAsync();

            // Salva no cache por 10 segundos
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromSeconds(10));

            _cache.Set("ResultadosVotacao", resultados, cacheOptions);
        }

        return Ok(resultados);
    }

    [HttpPost]
    public async Task<IActionResult> Votar([FromBody] VotoRequest voto)
    {
        var opcao = await _context.Opcoes.FindAsync(voto.OpcaoId);
        if (opcao == null) return NotFound();

        opcao.QuantidadeVotos++;
        await _context.SaveChangesAsync();

        // Limpa o cache para que o próximo GET pegue o valor atualizado
        _cache.Remove("ResultadosVotacao");

        return Ok();
    }
}
