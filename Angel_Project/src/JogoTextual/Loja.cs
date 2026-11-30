
using System.Runtime.InteropServices;

public static class Loja
{
    internal static void AbrirLoja(EstadoJogo estado, int slotSelecionado)
    {
        bool lojaAberta = true;

        while (lojaAberta)
        {
            MostrarUpgrades(estado);

            if (int.TryParse(Console.ReadLine(), out int opcao))
            {
                if (opcao == 0)
                {
                    lojaAberta = false;
                    Console.WriteLine("Exiting the shop...");
                }
                else
                {
                    ComprarUpgrades(estado, opcao, slotSelecionado);
                }
            }
            else
            {
                Console.WriteLine("Invalid input!");
            }
        }
    }
    private static void MostrarUpgrades(EstadoJogo estado) //Aqui é onde o jogador irá melhorar seus status
    {
        //aqui onde os jogadores iram escolher os upgrades que eles querem comprar
        Console.Clear();
        Console.WriteLine("\n========== UPGRADE SHOP ==========");
        InterfaceConsole.MostrarTextoLento("\nIntel : " + estado.intel);
        Console.WriteLine("--------------------------------------------");
        InterfaceConsole.MostrartextoMedio("\n[1] - Base damage +8 [cost: 35 intel]");
        InterfaceConsole.MostrartextoMedio("[2] - Healing factor +5 [cost: 20 intel]");
        InterfaceConsole.MostrartextoMedio("[3] - Special damage + 35 [cost: 40 intel]");
        InterfaceConsole.MostrartextoMedio("[4] - damage resistence + 4 [cost: 15 intel]");
        InterfaceConsole.MostrartextoMedio("[5] - Base health + 100 [cost: 50 intel]");
        Console.WriteLine("--------------------------------------------");

        Console.WriteLine("\n[0] - Exit shop");
    }
    private static void ComprarUpgrades(EstadoJogo estado, int opcao, int slotSelecionado)
    {
        switch (opcao)
        {
            case 1:
                if (estado.intel >= 35)
                {
                    estado.atk += 8;
                    estado.intel -= 35;
                    SistemSave.Salvar(slotSelecionado, estado);
                    InterfaceConsole.MostrarTextoLento("\nBase damage upgraded! New base damage: " + estado.atk);
                }
                else
                {
                    InterfaceConsole.MostrartextoMedio("\nNot enough intel to purchase this upgrade.");
                }
                break;

            case 2:
                if (estado.intel >= 20)
                {
                    estado.cura += 5;
                    estado.intel -= 20;
                    SistemSave.Salvar(slotSelecionado, estado);
                    InterfaceConsole.MostrarTextoLento("\nHealing factor upgraded! New healing factor: " + estado.cura);
                }
                else
                {
                    InterfaceConsole.MostrartextoMedio("\nNot enough intel to purchase this upgrade.");
                }
                break;

            case 3:
                if (estado.intel >= 40)
                {
                    estado.atk_especial += 35;
                    estado.intel -= 40;
                    SistemSave.Salvar(slotSelecionado, estado);
                    InterfaceConsole.MostrarTextoLento("\nSpecial damage upgraded! New special damage: " + estado.atk_especial);
                }
                else
                {
                    InterfaceConsole.MostrartextoMedio("\nNot enough intel to purchase this upgrade.");
                }
                break;

            case 4:
                if (estado.intel >= 15)
                {
                    estado.resistencia += 4;
                    estado.intel -= 15;
                    SistemSave.Salvar(slotSelecionado, estado);
                    InterfaceConsole.MostrarTextoLento("\nDamage resistance upgraded! New resistance: " + estado.resistencia);
                }
                else
                {
                    InterfaceConsole.MostrartextoMedio("\nNot enough intel to purchase this upgrade.");
                }
                break;
            case 5:
                if (estado.intel >= 50)
                {
                    estado.vida += 100;
                    estado.intel -= 50;
                    SistemSave.Salvar(slotSelecionado, estado);
                    InterfaceConsole.MostrarTextoLento("\nBase health upgraded! New base health: " + estado.vida);
                }
                else
                {
                    InterfaceConsole.MostrartextoMedio("\nNot enough intel to purchase this upgrade.");
                }
                break;

            default:
                InterfaceConsole.MostrartextoMedio("\nInvalid option. Please choose a valid upgrade.");
                break;
        }
        InterfaceConsole.MostrarTextoLento("...");
        Console.ReadKey();
    }
}

