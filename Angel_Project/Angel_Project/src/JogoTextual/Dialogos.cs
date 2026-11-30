public static class Dialogos //Aqui é onde os dialogos do jogo são armazenados
{                            
    public static void MostrarDialogo(string dialogo)
    {
        InterfaceConsole.MostrarTextoLento("\nYou fight for all of us, remember that. \n...");
        Console.ReadKey();
        InterfaceConsole.MostrarTextoLento("Remain true to yourself and destroy the sinners of this world. \n...");
        Console.ReadKey();

    }
}