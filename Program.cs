using DotNetTuplasMetodos.models;
using System.Globalization;

LeituraArquivos arquivo = new LeituraArquivos();

//var (sucesso, linhasArquivo, quantidadeLihas) = arquivo.LerArquivo("Arquivos/arquivoLeitura.txt");
var (sucesso, linhasArquivo, _) = arquivo.LerArquivo("Arquivos/arquivoLeitura.txt"); // utilizando do recurso de descarte, quando não a necessidade de usar todas a informações, utiliza somente as que são necessárias

if (sucesso)
{
    //Console.WriteLine("Quantidade de linhas do arquivo: " + quantidadeLihas);
    foreach (string linhas in linhasArquivo)
    {
        Console.WriteLine(linhas);
    }
}
else
{
    Console.WriteLine("Não foi possível ler o arquivo");
}

Console.WriteLine("\n");

Pessoa p1 = new Pessoa("Giancarlo", "Massaccesi"); //instacia variavel p1

(string nome, string sobrenome) = p1; // desconstrui p1 em outras variaveis

Console.WriteLine($"{nome} {sobrenome}"); //imprime as variaveis

Console.WriteLine("\n");


