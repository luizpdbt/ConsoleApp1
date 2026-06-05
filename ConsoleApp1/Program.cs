// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//ExerciciosArray
//TwoSum

int[] valores = new int[] {2,7,11,8,15};

EncontraTargetBinario(10,valores);


HashSet<int> hashSet = new HashSet<int>();

//Solucao mais simples, mas não é a melhor solução, possui complexidade O(n^2)
int EncontraTarget(int target, int[] valores)
{
	int primeiroValor = 0;
	int segundoValor = 0;	

    for (int i = 0; i < valores.Length; i++)
	{
		for (int y = i+1; y < valores.Length; y++)
		{
			if (valores[i] + valores[y] == target)
			{
                //retorna os indices dos valores encontrados
                //Não é a melhor solução, mas é a mais simples
                //Possui complexidade O(n^2)
            }
        }
	}
    return 0;
}

(int,int) EncontraTargetBinario(int target, int[] valores)
{
	Array.Sort(valores);

    //Essa solucao possui complexidade O(n log n) devido ao fato de que o array precisa ser ordenado antes de realizar a busca binária,
    //e a busca binária possui complexidade O(log n),
    //então para cada valor do array, fazemos uma busca binária para encontrar o valor que somado ao valor atual seja igual ao target,
    //e se encontrado, retornamos os indices dos valores encontrados.

    for (int i = 0; i < valores.Length; i++)
    {
       var valor = target - valores[i];
       int index = Array.BinarySearch(valores,valor);
       
       if (index >= 0)
       {
          return (i,index);
       }
    }
    return (0,0);
}

(int,int) EncontraTargetHashSet(int target, int[] valores)
{
    //Essa solucao possui complexidade O(n) devido ao fato de que o HashSet possui complexidade O(1)
    //para busca, então para cada valor do array, fazemos uma busca no HashSet para encontrar o valor que somado ao valor atual seja igual ao target,
    //e se encontrado, retornamos os indices dos valores encontrados.

    for (int i = 0; i < valores.Length; i++)
    {
        var valor = target - valores[i];
        if (hashSet.Contains(valor))
        {
            var indiceSegundoValor = Array.IndexOf(valores, valor);
            var indicePrimeiroValor = i;
        }
    }
    return (0,0);
}

//Segunda opcao seria dividir o array e processar paralelamente, utilizando a biblioteca PLINQ,
//que possui uma função chamada AsParallel(), que permite processar o array em paralelo,
//utilizando múltiplos threads, o que pode melhorar a performance em casos de arrays grandes,
//mas ainda possui complexidade O(n^2) devido ao fato de que cada thread ainda precisa percorrer o array inteiro para encontrar os valores que somam o target.

//Outra solucao possivel é fazendo a diferenca entre o target e cada valor do array, faço uma busca binária para encontrar a diferenca, o que possui complexidade O(n log n), mas é necessário ordenar o array antes, o que possui complexidade O(n log n) também, então a complexidade total seria O(n log n) + O(n log n) = O(n log n).




