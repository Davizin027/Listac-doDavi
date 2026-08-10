Console.ForegroundColor=ConsoleColor.Green;
Console.WriteLine("Esses são os 5 CAMPEOES");
string[] Nomes = { "lUKA", "Kaio", "Heitor", "Aquilis", "valt" };
Nomes[2] = "PV";
int[] Forças = { 30, 40, 80, 20,60 };

for (int i = 0; i < Nomes.Length; i++)
{
   Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine((i + 1) + "-" + "\n"+"Nome" + ":"+ Nomes[i] + "\n"+"Força"+":" + Forças[i]);
    Console.ResetColor();
}
Console.WriteLine("Escolha um dos Campeos");
string CAMPEOS=Console.ReadLine();
Console.WriteLine("Parabens agora voce é :"+ CAMPEOS);
Console.ForegroundColor = ConsoleColor.Cyan;
string[] Desafiomegadasafiante = { "Masmorra tigres", "Caverna do dragon", "Lutar contra o javali", "Sobreviver ao ataque do HEITOR ", " Sobrevier Uma noite na Baskeville house" };
int [] Dificuldades = { 40, 50, 60, 90, 80 };

int vitorias = 0;
int derrotas = 0;
int pontuacaoFinal = 0;



Random AmoJogos=new Random();
for (int rodada = 1; rodada <= 3; rodada++)
{
    Console.WriteLine("RODADA"+ rodada );
   
    int desafioSorteado = AmoJogos.Next(0, 5);
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("Desafio "+desafioSorteado +Desafiomegadasafiante[desafioSorteado]);
    Console.WriteLine("Dificuldade:"+ Dificuldades[desafioSorteado]);
    Console.ResetColor();

   
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Esses são os 5 CAMPEÕES:");
    Console.ResetColor();

    for (int i = 0; i < Nomes.Length; i++)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine((i + 1)+ "Nome:"+ Nomes[i] + " Força:"+ Forças[i]);
        Console.ResetColor();
    }

    int escolha = 0;
    while (escolha < 1 || escolha > 5)
    {
        Console.Write("Para o proximo desafio escolha um dos campeos novamente: ");
        
         int.Parse(Console.ReadLine());
        escolha++;
    }

    int indiceHeroi = escolha ;
    Console.WriteLine("Parabéns, agora você é:"+ indiceHeroi);

    int bonus = AmoJogos.Next(1, 21); 
    int forcaFinal = Forças[indiceHeroi] + bonus;

    Console.WriteLine("Bônus de força recebido:" +bonus);
    Console.WriteLine("Sua Força Final: "+ forcaFinal);

    if (forcaFinal >= Dificuldades[desafioSorteado])
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Resultado: Você superou o desafio e VENCEU a rodada!");
        vitorias++;
        pontuacaoFinal += 100;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Resultado: Sua força não foi suficiente. Você PERDEU a rodada!");
        derrotas++;
    }
    Console.ResetColor();
}


Console.WriteLine("FIM DA PARTIDa");
Console.WriteLine("Jogador:" +CAMPEOS);
Console.WriteLine("Vitórias:" +vitorias);
Console.WriteLine("Derrotas:"+derrotas);
Console.WriteLine("Pontuação Final:"+ pontuacaoFinal);
int Resultado = vitorias - derrotas;
Console.WriteLine("Resultado da partida:" + Resultado);
    













































