using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using MaterializacaoPrematura;
using Microsoft.EntityFrameworkCore;

BenchmarkRunner.Run<PessoaBenchmark>();


[MemoryDiagnoser]
public class PessoaBenchmark
{
    private BancoDeDados _context = null!;

    [GlobalSetup]
    public void Setup()
    {
        _context = new BancoDeDados();
    }

    [Benchmark]
    public List<Pessoa> ToList()
    {
        return _context.Pessoas
            .AsNoTracking()
            .ToList();
    }

    [Benchmark]
    public async Task Streaming()
    {
        await foreach (var pessoa in _context.Pessoas
            .AsNoTracking()
            .AsAsyncEnumerable())
        {
            _ = pessoa.Nome;
        }
    }
}
