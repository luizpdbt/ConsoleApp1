using System.Collections.ObjectModel;
using System.Runtime.Serialization;




//var lista = new List<int>();

//var colecoes = new Collection<string>();

//var retorno = Enumerable.Max(lista);

//var fifo = new Queue<int>();


//List<int>.Enumerator enumerator = lista.GetEnumerator();

//while(enumerator.MoveNext())
//{
//    var item = enumerator.Current;
//}



//foreach (var item in lista)
//{

//}


// See https://aka.ms/new-console-template for more information
//Voce é um corredor e um drone esta monitorando sua corrida, 
//A cada ponto percorrido o drone marca quantos metros vc ja percorreu , são eles: 30,60 e 90km
//Dada uma matriz de pontos percorridos, notifique o corredor cada vez que ele atingir esses pontos.
//Para cada bloco percorrido marque que o corredor passou por la, 0 para nao passou e 1 para percorrido.


//int caminhoAtual = 0;
//var caminhoPercorrido = new string[] {"0","0","0","0","0","0","30","0","0","0","0","0","60","0","0","0","0","0","0","0","90"};

//while(caminhoAtual<caminhoPercorrido.Length)
//{
//    caminhoAtual++;

//    if (caminhoPercorrido[caminhoAtual].Equals("60") || 
//        caminhoPercorrido[caminhoAtual].Equals("60") || 
//        caminhoPercorrido[caminhoAtual].Equals("90"))
//    {
//        Console.WriteLine($"Parabens, voce atingiu o ponto de {caminhoPercorrido[caminhoAtual]}km");
//        break;
//    }
//    caminhoPercorrido[caminhoAtual] = "1";
//}




//Um grupo de escavadores decidiram cavar um tunel em determinada regiao, a região contempla diversas minas,
//cada mina pode ou não possuir ouro, apenas um escavador por vez pode escavar uma mina e cada mina deve ser escavada
//ou nao caso tenha ouro, se o escavador encontrar ouro ele deve marcar a minha como 1, caso não marcar como 0.

//int NumIslands(char[][] grid)
//{
//    int linhas = grid.Length;
//    int colunas = grid[0].Length;

//    int quantidadeIlhas = 0;

//    for (int linha = 0; linha < linhas; linha++)
//    {
//        for (int coluna = 0; coluna < colunas; coluna++)
//        {
//            // Encontrou terra
//            if (grid[linha][coluna] == '1')
//            {
//                quantidadeIlhas++;

//                ExplorarIlha(grid, linha, coluna);
//            }
//        }
//    }

//    return quantidadeIlhas;
//}

//void ExplorarIlha(char[][] grid, int linha, int coluna)
//{
//    int linhas = grid.Length;
//    int colunas = grid[0].Length;

//    // Saiu da matriz
//    if (linha < 0 || 
//        coluna < 0 || 
//        linha >= linhas || 
//        coluna >= colunas)
//    {
//        return;
//    }

//    // É água ou já foi visitado
//    if (grid[linha][coluna] == '0')
//    {
//        return;
//    }

//    // Marca como visitado
//    grid[linha][coluna] = '0';

//    // Explora vizinhos
//    ExplorarIlha(grid, linha + 1, coluna); // baixo
//    ExplorarIlha(grid, linha - 1, coluna); // cima
//    ExplorarIlha(grid, linha, coluna + 1); // direita
//    ExplorarIlha(grid, linha, coluna - 1); // esquerda
//}


//var gasolina = new int[] {1,2,3,4,5};
//var custo = new int[]    {3,4,5,1,2};

//var gasolina = new int[] {1,2,3,4,5};
//var custo = new int[]    {3,4,5,1,2};
//int tanque = 0;

//CanCompleteCircuit(gasolina,custo);
//ChoiceIndiceGas(gasolina,custo);


//int ChoiceIndiceGas(int[] gasolina, int[] custo)
//{
//    int postoEscolhido = 0;
//    int custogaso = 0;
//    int gasolinaValor = 0;
//    int indiceEscolhido = 0;
//    int tanque = 0;

//    for(int i=0;i<gasolina.Length;i++)
//    {
//        custogaso = custogaso+custo[i];  
//        gasolinaValor = gasolinaValor+gasolina[i];

//        if (gasolina[i] > custo[i])
//        {
//            postoEscolhido = i;
//            tanque = gasolina[i];
//            break;
//        }
//    }

//    for (int y = postoEscolhido; y < gasolina.Length-1; y++)
//    {
//        if (tanque>custo[y])
//        {
//            tanque = tanque + gasolina[y+1] - custo[y];
//        }
//        else
//        {
//            return -1;
//        }
//    }

//    if(tanque>gasolinaValor-custogaso)
//    {
//        return postoEscolhido;
//    }

//    return 0;
//}

//async Task<int>  TaskTeste()
//{
//    return Task.FromResult(1);
//}

//public class Solution
//{
//    public int CanCompleteCircuit(int[] gas, int[] cost)
//    {
//        int totalGasolina = 0;
//        int totalCusto = 0;

//        int tanqueAtual = 0;
//        int postoInicial = 0;

//        for (int i = 0; i < gas.Length; i++)
//        {
//            totalGasolina += gas[i];
//            totalCusto += cost[i];

//            tanqueAtual += gas[i] - cost[i];

//            if (tanqueAtual < 0)
//            {
//                postoInicial = i + 1;
//                tanqueAtual = 0;
//            }
//        }

//        if (totalGasolina < totalCusto)
//        {
//            return -1;
//        }

//        return postoInicial;
//    }
//}

//var altura = new int[] { 1, 8, 6, 2, 5, 4, 8, 3, 7 };
//var altura = new int[] { 1, 2, 1 };


//LeetCoodeMaxArea
//MaxArea(altura);--Container WithMostWater
//int MaxArea(int[] height)
//{
//    //var ordernaMaiorParaMenor = height.OrderByDescending(x => x).ToArray();

//    var transformaEmLista = height.ToList();
//    transformaEmLista.Remove(height[height.Length-1]);
//    var valorPonta = height[height.Length - 1];

//    var ultimoValor = height[height.Length - 1];
//    var primeiroValor = transformaEmLista.Max();

//    if (primeiroValor > ultimoValor)
//    {
//        primeiroValor = ultimoValor;
//    }

//    var calculoArea = primeiroValor*ultimoValor;

//    return 0;
//}

//LeetCode 3Sum

//var array = new int[] { -1, 0, 1, 2, -1, -4 };

//ThreeSum(array);
//IList<IList<int>> ThreeSum(int[] nums)
//{
//    var lista = nums.ToList().Chunk(3);
//    var list = new List<IList<int>>();

//    foreach (var item in lista)
//    {
//        VerificaValoresDiferentes(item);
//        VerificaValoresSomaZero(item);

//        if (VerificaValoresDiferentes(item) 
//            && VerificaValoresSomaZero(item))
//        {
//            list.Add(item);
//        }
//    }

//    return list;
//}

//bool VerificaValoresDiferentes(int[] array)
//{
//    var lista = array.ToList().Distinct();
//    if (lista.Count() == 3)
//    {
//        return true;
//    }
//    return false;
//}

//bool VerificaValoresSomaZero(int[] array)
//{
//    var soma = array.Sum();
//    if (soma == 0)
//    {
//        return true;
//    }
//    return false;
//}




//IList<IList<int>> ThreeSum(int[] nums)
//{
//    // 1. Ordenar o array
//    Array.Sort(nums);
//    IList<IList<int>> result = new List<IList<int>>();

//    // Iterar até o penúltimo elemento possível para deixar espaço para os dois ponteiros
//    for (int i = 0; i < nums.Length - 2; i++)
//    {

//        // Otimização: se o número fixo for maior que zero, é impossível que a soma chegue a zero
//        if (nums[i] > 0) break;

//        // Checagem de Duplicata 1: pular elementos iguais para o primeiro número
//        if (i > 0 && nums[i] == nums[i - 1]) continue;

//        // 2. Inicializar os dois ponteiros
//        int left = i + 1;
//        int right = nums.Length - 1;

//        while (left < right)
//        {
//            int sum = nums[i] + nums[left] + nums[right];

//            if (sum > 0)
//            {
//                right--; // Soma muito alta, diminuir o valor
//            }
//            else if (sum < 0)
//            {
//                left++;  // Soma muito baixa, aumentar o valor
//            }
//            else
//            {
//                // Encontramos um trio válido!
//                result.Add(new List<int> { nums[i], nums[left], nums[right] });

//                left++;
//                right--;

//                // Checagem de Duplicata 2: evitar trios repetidos movendo o ponteiro esquerdo
//                // sobre elementos idênticos
//                while (left < right && nums[left] == nums[left - 1])
//                {
//                    left++;
//                }
//            }
//        }
//    }

//    return result;
//}


//Exercitando ponteiro no array, o array pode ter diversos ponteiros percorrendo ele.
//var valores = new int[] {1,2,3,4,5,6,7,8,9,10,11,12,14,15};

//int first = 0;
//int second = valores.Length - 1;

//while(first < second)
//{
//    var takeNumber = valores[first];
//    var takeNumberTwo = valores[second];

//    if(takeNumber>takeNumberTwo)
//    {
//        valores[second] = takeNumber;
//        valores[first] = takeNumberTwo;
//    }
//    else
//    {
//        valores[first] = takeNumberTwo;
//        valores[second] = takeNumber;
//    }

//    first++;
//    second--;
//}


//Treinando com tres ponteiros

//var values = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 14, 15 };
//var dict = new Dictionary<int, int>();

//for (int y = 0; y < values.Length-1; y++)
//{
//    int vetor1 = y + 1;
//    int vetor2 = values.Length - 1;

//    while(vetor1<vetor2)
//    {
//        var soma = values[y] + values[vetor1] + values[vetor2];
//        dict.Add(y,soma);

//        vetor1++;
//        vetor2--;
//    }
//}

//Sumarizador de palavras,dado um array de palavras, retorne um dicionário onde a chave é a palavra e o valor é a quantidade de vezes que ela aparece no array.

var palavras = new string[] {"casa","carro","casa", "bicicleta", "carro", "casa" };
var dicionario = new Dictionary<string, int>();

int indice = 0;
int tamanhoVetor = palavras.Length - 1;

while(indice<tamanhoVetor)
{
    if (dicionario.ContainsKey(palavras[indice]))
    {
        dicionario[palavras[indice]] = dicionario[palavras[indice]] + 1;
    }
    else
    {
        dicionario.Add(palavras[indice], 1);
    }

    indice++;
}


//Sumarizador de palavras modo mais dificil

var dicionarioDificil = new Dictionary<string, int>();

for (int i = 0; i < palavras.Length; i++)
{
    dicionario.Add(palavras[i],0);

    for (int y = 1; y < palavras.Length; y++)
    {
        if (palavras[i] == palavras[y])
        {
            dicionario.Add(palavras[i], dicionario[palavras[i]] + 1);
        }
    }
}

