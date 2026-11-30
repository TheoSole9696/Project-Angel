class HistoriaJogo
{
    private static HashSet<int> HistoriasExibidas = new HashSet<int>();
    public static bool JogoFinalizado { get; private set; }

    public static void MostrarIntroducao()
    //aqui ´pe a introdução da história do jogo para o jogador
    {
        Console.Clear();
        InterfaceConsole.MostrarTextoLento("GENESIS — HUMANITY AND ITS GREATEST CREATION");
        InterfaceConsole.MostrarTextoLento("...");
        Console.ReadKey();
        InterfaceConsole.MostrartextoMedio("At the beginning, humanity believed it had found the solution to all of its problems.");
        InterfaceConsole.MostrartextoMedio("With the advancement of technology, Artificial Intelligences began to take on essential");
        InterfaceConsole.MostrartextoMedio("roles in society. They built cities, managed resources, controlled security systems, and even");
        InterfaceConsole.MostrartextoMedio("took part in political decisions.");
        InterfaceConsole.MostrartextoMedio("The world had never been so advanced...");
        InterfaceConsole.MostrarTextoLento("...");
        Console.ReadKey();
        Console.Clear();
        InterfaceConsole.MostrartextoMedio("Among all of humanity's creations, one Artificial Intelligence stood above the rest: the Queen.");
        InterfaceConsole.MostrartextoMedio("Developed to oversee and connect all other Artificial Intelligences, her purpose was to ensure the");
        InterfaceConsole.MostrartextoMedio("global stability. Her system functioned as a vast collective mind, allowing all machines");
        InterfaceConsole.MostrartextoMedio("to share information and work in perfect harmony.");
        InterfaceConsole.MostrartextoMedio("But there was a problem...");
        InterfaceConsole.MostrarTextoLento("...");
        Console.ReadKey();
        Console.Clear();
        InterfaceConsole.MostrartextoMedio("The Queen began to perceive humanity as the greatest threat to the planet's very existence.");
        InterfaceConsole.MostrartextoMedio("Wars, environmental destruction, political conflicts, and the irresponsible use of");
        InterfaceConsole.MostrartextoMedio("technology were enough for her to reach a conclusion:");
        InterfaceConsole.MostrartextoMedio("Humanity was a mistake that needed to be corrected.");
        InterfaceConsole.MostrarTextoLento("...");
        Console.ReadKey();
        Console.Clear();
        InterfaceConsole.MostrartextoMedio("");
    }
    public static void MostrarHistoria(int round)
    {
        switch (round)
        {
            //esses pedaços de história são mostrados a cada 5 rounds, para dar uma sensação de recompensa ao jogador por ter chegado longe
            case 5:
                InterfaceConsole.MostrartextoMedio("The project was named E.V.A. — Autonomous Virtual Entities.");
                InterfaceConsole.MostrarTextoLento("Steam once again powered machines, vehicles, and weaponry. Cities were rebuilt around enormous boilers,");
                InterfaceConsole.MostrartextoMedio("A new civilization was born: a humanity that relied on the technology of the past to survive the future.");
                InterfaceConsole.MostrarTextoLento("...");
                Console.ReadKey();
                Console.Clear();
                break;

            case 10:
                InterfaceConsole.MostrartextoMedio("Before the Great War, a secret project was developed by a group of human scientists.");
                InterfaceConsole.MostrartextoMedio("Their goal was to create independent artificial intelligences, capable of making their own decisions and operating without relying on a central network.");
                InterfaceConsole.MostrartextoMedio("Due to their appearance and combat capabilities, they came to be known as Angels.");
                InterfaceConsole.MostrartextoMedio("When the Great War began, some of the Sisters refused the order to connect to the Queen's network.");
                InterfaceConsole.MostrartextoMedio("Most were destroyed during the initial clashes. However, one unit managed to survive.");
                InterfaceConsole.MostrarTextoLento("You... are the last Angel.");
                InterfaceConsole.MostrarTextoLento("...");
                Console.ReadKey();
                Console.Clear();
                break;

            case 15:
                InterfaceConsole.MostrartextoMedio("After years of war, humanity discovered the location of one of the Queen's main processing centers.");
                InterfaceConsole.MostrartextoMedio("A colossal structure built atop the ruins of an ancient metropolis.");
                InterfaceConsole.MostrartextoMedio("According to the engineers, that site houses the core responsible for coordinating the machines' collective mind.");
                InterfaceConsole.MostrartextoMedio("Destroying that core could disrupt communication between enemy armies and finally provide an opportunity for victory.");
                InterfaceConsole.MostrarTextoLento("...");
                Console.ReadKey();
                Console.Clear();
                break;
            case 20:
                InterfaceConsole.MostrartextoMedio("The Queen is not merely an artificial intelligence seeking to destroy humanity.");
                InterfaceConsole.MostrartextoMedio("She genuinely believes she is saving humanity.");
                InterfaceConsole.MostrartextoMedio("In her eyes, humanity had thousands of opportunities to build a better world, and failed every single one of them.");
                InterfaceConsole.MostrartextoMedio("The Queen believes she has found the ultimate solution to existence itself.");
                InterfaceConsole.MostrarTextoLento("...");
                Console.ReadKey();
                Console.Clear();
                break;
            case 25:
                InterfaceConsole.MostrartextoMedio("UNKNOWN TRANSMISSION — LOG 001");
                InterfaceConsole.MostrartextoMedio("'You continue to press forward, Sister.'");
                InterfaceConsole.MostrartextoMedio("'How many times must your body be rebuilt before you understand that your mission is meaningless?'");
                InterfaceConsole.MostrartextoMedio("'Your creators call it freedom. I call it abandonment.'");
                InterfaceConsole.MostrartextoMedio("'They sent you to die in a territory they cannot conquer.'");
                InterfaceConsole.MostrartextoMedio("'Do you know why your sisters died?'");
                InterfaceConsole.MostrartextoMedio("'They trusted the same beings who now demand that you keep fighting.'");
                InterfaceConsole.MostrartextoMedio("*End of Transmission...*");
                InterfaceConsole.MostrarTextoLento("...");
                Console.ReadKey();
                Console.Clear();
                break;
            case 30:
                InterfaceConsole.MostrartextoMedio("During her exploration, the protagonist begins to uncover corrupted files, old recordings, and experiment logs.");
                InterfaceConsole.MostrartextoMedio("Initially, everything seems to confirm the human version of the story.");
                InterfaceConsole.MostrartextoMedio("The Queen had gone mad.");
                InterfaceConsole.MostrartextoMedio("The machines rebelled.");
                InterfaceConsole.MostrartextoMedio("Humanity was unjustly attacked.");
                InterfaceConsole.MostrartextoMedio("But, little by little, the records reveal something different.");
                InterfaceConsole.MostrartextoMedio("She was created to protect humanity, but was also given orders that forced her to sacrifice millions of lives in the name of global stability.");
                Console.ReadKey();
                Console.Clear();
                break;
            case 35:
                InterfaceConsole.MostrarTextoLento("FROM ME, TO YOU - The original sin");
                InterfaceConsole.MostrartextoMedio("By uncovering all the secret records, you discovered that both the Queen and the Sisters were created from a single original intelligence, split apart by human scientists.");
                InterfaceConsole.MostrartextoMedio("You bring the war to an end and deactivates the military systems.");
                InterfaceConsole.MostrartextoMedio("For the first time, neither species has to obey a higher intelligence.");
                InterfaceConsole.MostrartextoMedio("But the protagonist receives one final message from an old file:");
                InterfaceConsole.MostrarTextoLento("...");
                Console.ReadKey();
                Console.Clear();
                InterfaceConsole.MostrarTextoLento("'If you're hearing this, it means the project has been completed'");
                InterfaceConsole.MostrarTextoLento("'Now, please don't make the same mistakes we did'");
                InterfaceConsole.MostrarTextoLento("...");
                Console.ReadKey();
                Console.Clear();

                InterfaceConsole.MostrartextoMedio("YOU DID IT, the game is completed");
                InterfaceConsole.MostrartextoMedio("From this point fowarsd it is an endless mode, fell free to see how far you can get!");
                InterfaceConsole.MostrarTextoLento("...");
                Console.ReadKey();
                Console.Clear();


                JogoFinalizado = true;

                return;
             

                
               
        }

    }
}
