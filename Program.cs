/* Praticando C# */

using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;

Console.WriteLine("Olá Mundo!");
string nome = "Isaac";
string sobrenome = "Rocha";
string nomeCompleto = string.Concat(nome, " ", sobrenome);
Console.WriteLine(nome + " " + sobrenome);
Console.WriteLine(nomeCompleto); 

/* Insert vai adicionar algo no lugar que você pedir */
 string mostrar = nome.Insert(5, "aaaaa");
Console.WriteLine(mostrar);

string mostrarAmudanca = nome.Replace(nome, sobrenome);
Console.WriteLine("seu nome não é mais " + nome + " agora é Elder" + mostrarAmudanca );
Console.WriteLine(
    sobrenome.ToUpper().Insert(0, "Elder ")
);


/* gritador */

Console.WriteLine("Digite algo ");
string Digitado = Console.ReadLine();
Console.Clear();
Console.Write("Você gritou: " + Digitado.ToUpper());

/* Nome de catalogo */
Console.Write("Digite seu nome: ");
string nome = Console.ReadLine();
Console.Write("Digite seu sobrenome: ");
string sobrenome = Console.ReadLine();

Console.WriteLine("Seu nome completo é: " + string.Concat(nome, " ", sobrenome) );
Console.WriteLine("Seu nome de Catálogo é: " + string.Concat(sobrenome.ToUpper(), ", ", nome));


/* Cebolinha */
Console.Write("Digite uma frase pra descubrir como o Cebolinha falaria: ");
var frase = Console.ReadLine();
Console.Clear();
Console.Write(frase.Replace("r", "l"));


/* Criança educada*/
string MudarPalavra = "#@$%*!&";

Console.Write("Digite uma frase: ");
string conteudoMudado = Console.ReadLine();
Console.WriteLine(conteudoMudado.Replace("tonto", MudarPalavra).Replace("bobo", MudarPalavra));


/* MEME TO NERVOSO */
string frase, mudarFrase;

Console.Write("Digite uma frase: ");
frase = Console.ReadLine();
mudarFrase = frase.Substring(0, 10);
Console.WriteLine(mudarFrase + "... NÃO, PERA.\nTô nervoso");

