/* Praticando C# */

using System.ComponentModel.DataAnnotations;
using System.Text;
/*
Console.WriteLine("Olá Mundo!");
string nome = "Isaac";
string sobrenome = "Rocha";
string nomeCompleto = string.Concat(nome, " ", sobrenome);
Console.WriteLine(nome + " " + sobrenome);
Console.WriteLine(nomeCompleto); 

 Insert vai adicionar algo no lugar que você pedir 
 string mostrar = nome.Insert(5, "aaaaa");
Console.WriteLine(mostrar);

string mostrarAmudanca = nome.Replace(nome, sobrenome);
Console.WriteLine("seu nome não é mais " + nome + " agora é Elder" + mostrarAmudanca );
Console.WriteLine(
    sobrenome.ToUpper().Insert(0, "Elder ")
);
*/

/* gritador */

Console.WriteLine("Digite algo ");
string Digitado = Console.ReadLine();
Console.Clear();
Console.Write("Você gritou: " + Digitado.ToUpper());