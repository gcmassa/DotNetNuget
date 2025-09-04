// See https://aka.ms/new-console-template for more information

// por linha de comando na pasta do projeto <dotnet add package Newtonsoft.Json>
// para adicionar o pacote Newtonsoft.Json

using DotNetNuget.models;
using Newtonsoft.Json;

DateTime dataAtual =  DateTime.Now; 

List<Venda> listaVendas = new List<Venda>(); // gera uma lista

Venda v1 = new Venda(1, "Material de escritorio", 25.00M, dataAtual); //instacia o item e seus atributos
Venda v2 = new Venda(2, "Licença de Software", 110.00M, dataAtual); //ISO 8601 formato padrao para formato Jason para representar a data

listaVendas.Add(v1); // adiciona o item na lista
listaVendas.Add(v2);

//string serializado1 = JsonConvert.SerializeObject(v1);
string serializado2 = JsonConvert.SerializeObject(listaVendas, Formatting.Indented); //Serializa a lista convertendo no formato Json e indentado

File.WriteAllText("Arquivos/vendas.json", serializado2); // escreve a lista convertida no arquivo Json

//Console.WriteLine(serializado1);
Console.WriteLine("\n");
Console.WriteLine(serializado2); //imprime a sai para confirmar

Console.WriteLine("\n");

//Deserializando o arquivo Json

string conteudoArquivo = File.ReadAllText("Arquivos/vendas.json"); //faz a leitura do arquivo e atribui a variavel

List<LeitorVenda> leituraArquivo = JsonConvert.DeserializeObject<List<LeitorVenda>>(conteudoArquivo); // instancia uma nova lista e atribui o conteudo da variavel na lista

foreach (LeitorVenda lerVenda in leituraArquivo) //Percorre a lista
{
    //Imprime a saida da lista percorrida
    Console.WriteLine($"Id: {lerVenda.Id}, Produto: {lerVenda.Produto}, Preco: {lerVenda.Preco}, Data: {lerVenda.DataVenda.ToString("dd/MM/yyyy HH:mm")}");
}
