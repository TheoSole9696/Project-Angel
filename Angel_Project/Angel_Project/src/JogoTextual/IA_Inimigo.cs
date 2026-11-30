static class IA_Inimigo //aqui é onde a IA inimiga é definida, ela é responsável por decidir qual ação o inimigo irá realizar
{
    static void ReceberDano(EstadoJogo estado, int danoBase)
    {
        int danoFinal = danoBase - estado.resistencia;
        if (danoFinal < 0)
        {
            danoFinal = 0; // Garante que o dano não seja negativo
        }
        estado.vida -= danoFinal;
    }
    static Random random = new Random();
    public static void ComportamentoInimigo(EstadoJogo estado)
    {
        double porcentagemVida = (double)
        estado.vidaInimigo /
        estado.vidaMaxInimigo * 100;

        double porcentagemVidaJogador = (double)
        estado.vida /
        estado.vidaMaxJogador * 100;

        int chance =random.Next(1, 101); //Gera um número aleatório entre 1 e 100

        InterfaceConsole.MostrarTextoLento("\nEnemy's turn...");
        if (porcentagemVidaJogador > 70 && chance <= 20)
        {  
            ReceberDano(estado, estado.atkEspecialInimigo);
            Console.WriteLine("\n-------------------------------------------");
            InterfaceConsole.MostrartextoMedio("The enemy unleashed a powerful attack and");
            InterfaceConsole.MostrartextoMedio("dealt " + estado.atkEspecialInimigo + " damage!");
            Console.WriteLine("-------------------------------------------"); 
        }
        else if (porcentagemVida > 50)
        {
        if (chance <= 75)
        {
            ReceberDano(estado, estado.atkInimigo);
            Console.WriteLine("\n-------------------------------------------");
            InterfaceConsole.MostrartextoMedio("The enemy attacked you and dealt "
            + estado.atkInimigo + " damage!");
            Console.WriteLine("-------------------------------------------");
            InterfaceConsole.MostrartextoMedio("Your health: " + estado.vida);
        }    
     
        }
        else if (porcentagemVida > 30)
        {
            if (chance <= 65)
            {
                ReceberDano(estado, estado.atkInimigo);
                Console.WriteLine("\n-------------------------------------------");
                InterfaceConsole.MostrartextoMedio("The enemy attacked you and dealt " + estado.atkInimigo + " damage!");
                Console.WriteLine("-------------------------------------------");
            }
            else
            {
                estado.vidaInimigo += estado.curaInimigo;

                if (estado.vidaInimigo > estado.vidaMaxInimigo)
                {
                estado.vidaInimigo = estado.vidaMaxInimigo;
                }
                Console.WriteLine("\n-------------------------------------------");
                InterfaceConsole.MostrartextoMedio("The enemy is healing!");
                Console.WriteLine("-------------------------------------------");
            }
        }
        else
        {
            if (chance <= 30)
            {
                ReceberDano(estado, estado.atkInimigo);
                Console.WriteLine("\n-------------------------------------------");
                InterfaceConsole.MostrartextoMedio("The enemy attacked you and dealt " + estado.atkInimigo + " damage!");
                Console.WriteLine("-------------------------------------------");
            }
            else
            {
                estado.vidaInimigo += estado.curaInimigo;

                if (estado.vidaInimigo > estado.vidaMaxInimigo)
                {
                estado.vidaInimigo = estado.vidaMaxInimigo;
                }
                Console.WriteLine("\n-------------------------------------------");
                InterfaceConsole.MostrartextoMedio("The enemy is healing!");
                Console.WriteLine("-------------------------------------------");
            }
        }
        InterfaceConsole.MostrarTextoLento("...");
        Console.ReadKey();
    }
}