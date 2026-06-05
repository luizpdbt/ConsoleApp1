// See https://aka.ms/new-console-template for more information
using MaterializacaoPrematura;
using Microsoft.EntityFrameworkCore;
using System;

Console.WriteLine("Hello, World!");

//Inicializar entityFramework

var context = new BancoDeDados();

//var pessoas = new List<Pessoa>();

//for (int i = 1; i <= 20000; i++)
//{
//    pessoas.Add(new Pessoa
//    {
//        Nome = $"Pessoa {i}",
//    });
//}

//context.Pessoas.AddRange(pessoas);
//context.SaveChanges();


var streaminAssincList =  RetornaStreamingPessoa();

await foreach(var item in streaminAssincList)
{
    Console.WriteLine(item.Nome);
}

List<Pessoa> RetornaDadosPessoaList()
{
    return context.Pessoas.ToList();
}

IAsyncEnumerable<Pessoa> RetornaStreamingPessoa()
{
    return context.Pessoas.AsAsyncEnumerable();
}


IEnumerable<Pessoa> RetornaDadosPessoaIenumerable()
{
    return context.Pessoas.AsEnumerable();
}



IQueryable<Pessoa> RetornaDadosPessoaQueryable()
{
    return context.Pessoas;
}






