

// var arrayNumComVatSemAtribuicao = null;
// var arrayNumComVat = new int[3];

// int num1;

// num1 = 5;
// Console.WriteLine("Uso de variavel simples");
// Console.WriteLine(num1);

// Console.WriteLine("Uso de Array");
// int[] arrayNum = new int[3];

// arrayNum[0] = 5;
// Console.WriteLine(arrayNum[0]);
// arrayNum[1] = 8;
// Console.WriteLine(arrayNum[1]);
// arrayNum[2] = 10;
// Console.WriteLine(arrayNum[2]);

// Console.WriteLine("Uso de Array texto");
// string[] arrayText = new string[3];

// arrayText[0] = "maca";
// Console.WriteLine(arrayText[0]);
// arrayText[1] = "banana";
// Console.WriteLine(arrayText[1]);
// arrayText[2] = "abacaxi";
// Console.WriteLine(arrayText[2]);

// Solicitando tamanho da array de texto e inserindo textos nela, depois exibindo

// Console.WriteLine("Qual o tamanho do seu Array?");
// int arrayTam = int.Parse(Console.ReadLine());

// string[] textos = new string[arrayTam];

// for(int i = 0; i < arrayTam; i++)
// {
//     Console.WriteLine($"Digite o texto da posição {i+1}: ");
//     textos[i] = Console.ReadLine();
// }

// for(int i = 0; i <arrayTam; i++){

// Console.WriteLine($"O texto da posição {i+1} é: {textos[i]}");

// }

// Console.WriteLine("Quantas notas deseja inserir?");
//  int arrayTam = int.Parse(Console.ReadLine());

// float[] notas = new float[arrayTam];
// float media = 0;

//  for(int i = 0; i < arrayTam; i++)
//  {
//      Console.WriteLine($"Digite a nota {i+1}: ");
//      notas[i] = float.Parse(Console.ReadLine());
//      media += notas[i];
//  }


// for(int i = 0; i < arrayTam; i++)
//  {
//      Console.WriteLine($"Nota {i+1}: {notas[i]} ");

//  }

//  Console.WriteLine($"A Média das {arrayTam} notas é: {media/arrayTam}");

//

List<string> nomes = new List<string>();
string nomeDigitado;

do
{
    Console.WriteLine("Digite um nome para adicionar a lista: ");
    nomeDigitado = Console.ReadLine();
    if(nomeDigitado != "sair"){
    nomes.Add(nomeDigitado);
    }

}while(nomeDigitado != "sair");

foreach(string nomeNaLista in nomes)
{
    Console.WriteLine(nomeNaLista);
}