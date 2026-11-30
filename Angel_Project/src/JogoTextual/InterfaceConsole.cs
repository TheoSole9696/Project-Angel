//Aqui é o local onde os menus do jogo são armazenados
static class InterfaceConsole //aqui é onde armazenamos os menus do jogo, como o menu de ações, o menu de status e o menu de upgrades
{
    public static void MostrarAbertura()
    {
        //menu inicial do jogo, onde o jogador irá ver o nome do jogo e os créditos dos desenvolvedores
        InterfaceConsole.MostrarTextoLento("\n \n==========ELECTRIC ANGEL=========="); //Introdução do jogo para o jogador
        InterfaceConsole.MostrartextoMedio("     by Matheo & João marco             "); //O nome do cara é "Fucks" KKKKKKKK // mudei o nome dele pra joão marco, é como se um anjo tivesse perdido as suas asas...
        InterfaceConsole.MostrarTextoLento("\n \n \n \n \npress any key to continue...\n");
        Console.WriteLine("=======================================");
        Console.ReadKey();
    }
    public static int MostrarSlots()
    {
        while (true)
        {
            //menu de save
            Console.Clear();

            Console.WriteLine("===========================================");
            InterfaceConsole.MostrarTextoLento("             SAVE SELECTION");
            Console.WriteLine("===========================================");

            for (int i = 1; i <= 3; i++)
            {
                if (SistemSave.ExisteSave(i))
                {
                    Console.WriteLine($"[{i}] Slot {i} - Occupied");
                }
                else
                {
                    Console.WriteLine($"[{i}] Slot {i} - Empty");
                }
            }

            Console.WriteLine("-------------------------------------------");
            Console.Write("Select a slot (1-3): ");

            int escolha;

            while (!int.TryParse(Console.ReadLine(), out escolha) ||
                   escolha < 1 || escolha > 3)
            {
                Console.Write("Invalid option. Select a slot (1-3): ");
            }

            if (!SistemSave.ExisteSave(escolha))
            {
                return escolha;
            }

            // Se o slot estiver ocupado
            Console.WriteLine("\nSlot occupied!");
            Console.WriteLine("[1] Load Save");
            Console.WriteLine("[2] Delete Save");
            Console.WriteLine("[3] Back");

            string? opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    return escolha;

                case "2":
                    Console.Write("\nAre you sure you want to delete this save? (Y/N): ");
                    string? confirmacao = Console.ReadLine();

                    if (confirmacao?.ToUpper() == "Y")
                    {
                        SistemSave.Apagar(escolha);
                        Console.WriteLine("\nSave deleted successfully!");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("\nDeletion cancelled.");
                        Console.ReadKey();
                    }

                    break;

                case "3":
                    break;

                default:
                    Console.WriteLine("\nInvalid option!");
                    Console.ReadKey();
                    break;
            }
        }
    }
    public static void MostrarLobby()
    {
        //Aqui é o local onde o jogador irá decidir se ele quer iniciar uma nova partida ou melhorar seus status
        Console.WriteLine("===============================================");
        InterfaceConsole.MostrartextoMedio("1 - Go to the store");
        InterfaceConsole.MostrartextoMedio("2 - Start the fight");
        Console.WriteLine("===============================================");
    }
    public static void MostrarStatus(EstadoJogo estado)
    {
        Console.WriteLine($"\n_______________ROUND {estado.round}_____________"); //Exibição do round atual do jogo
        //Isso aqui representa os status de vida do jogador e de seus inimigos, para que o jogador possa ter uma noção de como está a batalha
        Console.WriteLine("===================================");
        
        Console.WriteLine($"Intel: {estado.intel:F2}\n");
        Console.WriteLine("-----------------------------------");
        InterfaceConsole.MostrarTextoLento("\nHealth: " + estado.vida + "");
        InterfaceConsole.MostrarTextoLento("\nEnemy's Health: " +estado.vidaInimigo + "\n");
        Console.WriteLine("===================================");
    }
    public static void MostrarAcoes()
    {
        InterfaceConsole.MostrartextoMedio("\n\nChoose your action:\n");
        //Aqui é o local onde o jogador irá decidir qual ação ele quer realizar
        Console.WriteLine("[1] - Attack");
        Console.WriteLine("[2] - Heal");
        Console.WriteLine("[3] - Special Attack  ");
    }

    //aqui é onde a velocidade do texto do jogo é controlada
    public static void MostrarTextoLento(string texto, int velocidade = 40)
    
        //Essa função é responsável por mostrar o texto do jogo de forma lenta, para que o jogador possa ler o texto com mais facilidade
        //A velocidade do texto pode ser ajustada pelo parâmetro "velocidade", que é um valor em milissegundos
        //O valor padrão é 40 milissegundos, mas pode ser alterado para qualquer valor desejado
        //Quanto maior o valor, mais lento será o texto
        //Quanto menor o valor, mais rápido será o texto
    {
        foreach (char caracter in texto)
        {
            Console.Write(caracter);
            Thread.Sleep(velocidade);
        }

        Console.WriteLine();
    }
    public static void MostrartextoMedio(string texto, int velocidade = 12)
    {
        foreach (char caracter in texto)
        {
            Console.Write(caracter);
            Thread.Sleep(velocidade);
        }

        Console.WriteLine();
    }

}