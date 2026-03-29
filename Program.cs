Console.WriteLine("Homem ou Mulher?\n");
Console.WriteLine("Voce é homem ou mulher? Responda com (H OU M)");
string resposta = Console.ReadLine()!;

if (string.IsNullOrWhiteSpace(resposta))
{
    Console.WriteLine("Invalido");
}
else
{
    switch (resposta.ToUpper().Trim())
    {
        case "M":
            Console.WriteLine($"Voce selecionou {resposta}, portanto é mulher!");
            break;
        case "H":
            Console.WriteLine($"Voce selecionou {resposta}, portanto é homem!");
            break;

        default:
            Console.WriteLine("Não sabemos oque voce é!");
            break;
    }

}

Console.WriteLine();


Console.WriteLine("Fim do processamento!!!!!!!!!!!!!!!");

Console.ReadKey();


