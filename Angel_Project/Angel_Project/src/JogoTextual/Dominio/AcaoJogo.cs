//Aqui ficam as ações do jogador (combate, melhorias e mais algumas por vir)
public static class AcaoJogo
{
    public static bool MostrarMovimentos(dynamic estado) //Aqui é onde o jogador irá escolher seus movimentos durante o combate
    {
        switch (Console.ReadLine())
        {
        case "1":
            int dano = estado.atk;//ataque básico do jogador

            estado.vidaInimigo -= dano;
            InterfaceConsole.MostrartextoMedio("You've dealt " + dano + " damage to the enemy!");
            estado.contador_atk_especial++;

            if (estado.contador_atk_especial >= 3)
            {
                InterfaceConsole.MostrarTextoLento("\n!!!Special attack ready for use!!!");
            }
            return true;

        case "2":
            InterfaceConsole.MostrarTextoLento("You've healed yourself for " + estado.cura + " health!");//cura do jogador
            estado.vida += estado.cura;
            return true;

        case "3":
            if (estado.contador_atk_especial < 3)
            {
                InterfaceConsole.MostrartextoMedio("[You need to use 3 normal attacks before using the special attack!]");
                return false;
            }
            else
            {
                Console.WriteLine("You've dealt " + estado.atk_especial + " damage to the enemy!");//ataque special do jogador
                estado.vidaInimigo -= estado.atk_especial;
                estado.contador_atk_especial = 0; //Faz o contador voltar a zero depois de utilizar o ataque especial
            }
            return true;

        default:
            return false;
        }
    }
}

