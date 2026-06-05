Particularmente, vejo alguns problemas na forma como muitas camadas de acesso a dados são construídas em aplicações com alto volume de processamento.
É muito comum encontrarmos código retornando List<T> diretamente do repositório e materializando todos os registros do banco antes mesmo de entender como os dados serão consumidos.
Antes de implementar uma consulta, costumo fazer uma pergunta simples:

📌 Qual é a natureza da operação?
Ela é limitada e paginável?
Ou é um fluxo contínuo e de alto volume?
No ecossistema .NET temos algumas abordagens extremamente poderosas para lidar com esses cenários.

✅ IQueryable
Permite compor filtros, projeções e paginação antes da execução da consulta.
Além disso, aproveita a árvore de expressão para que o processamento aconteça no banco de dados, reduzindo o volume de dados trafegados e materializados em memória.
Exemplo de cenários:
APIs paginadas
Consultas com filtros dinâmicos
Relatórios controlados
Operações com volume previsível

✅ IAsyncEnumerable
Quando o desafio está no processamento contínuo ou em grandes volumes de dados, o streaming pode ser uma excelente alternativa.
Com IAsyncEnumerable<T> é possível consumir os registros gradualmente, reduzindo a necessidade de materializar toda a coleção em memória antes do processamento.
Trade-offs:
✔ Menor pressão sobre o GC
✔ Processamento incremental
✔ Menor necessidade de memória

⚠ Em contrapartida, a conexão e o DataReader permanecem abertos durante a enumeração, exigindo uma análise cuidadosa do cenário.
No fim, não existe bala de prata.
A melhor escolha não está na tecnologia utilizada, mas na compreensão da natureza da consulta e da forma como os dados serão consumidos.
