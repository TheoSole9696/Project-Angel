class Jogo
{
    public void Executar()
    {
      Console.Clear();
    InterfaceConsole.MostrarAbertura();

    // Seleção do slot
    int slotSelecionado = InterfaceConsole.MostrarSlots();

    EstadoJogo estado;
    bool novaRun;

    if (SistemSave.ExisteSave(slotSelecionado))
      {
        estado = SistemSave.Carregar(slotSelecionado);
        novaRun = false;
      }
    else
    {
      estado = new EstadoJogo();
      novaRun = true;
      SistemSave.Salvar(slotSelecionado, estado);
    }

    // Loop principal do jogo
    bool rodada = false;
    bool lobby = true;

    // Exibição da introdução apenas em novas runs
    if (novaRun)
    {
      HistoriaJogo.MostrarIntroducao();
    }
    while (lobby)//local onde o jogador ira melhorar seus equipamentos
    {
      Console.Clear();
      InterfaceConsole.MostrarLobby();    //Exibição do lobby do jogo
      switch (Console.ReadLine())
      {
        case "1":
        {  
          Loja.AbrirLoja(estado, slotSelecionado);  //Exibição da loja do jogo
          break;
        }  
        case "2":
        {
          rodada = true;
          Console.Clear();
          Dialogos.MostrarDialogo("");   //Exibição dos dialogos do jogo
          break;
        }
      }
      while (rodada)//onde o loop principal da gameplay acontece
      {
        Console.Clear();
        if (estado.vida <= 0) //exibe a mensagem de derrota e reinicia o jogo
        {
          Console.WriteLine("-------------------------------------------");
          Console.Clear();
          InterfaceConsole.MostrarTextoLento("death awaits us all, but your fight is not over yet. \n...");
          InterfaceConsole.MostrartextoMedio("Returning to lobby...");
          Console.WriteLine("-------------------------------------------");
          Console.ReadKey();

          estado.vida = estado.vidaMaxJogador;

          estado.vidaMaxInimigo = estado.vidaBaseInimigo;
          estado.vidaInimigo = estado.vidaBaseInimigo;
          estado.atkInimigo = estado.atkBaseInimigo;
          estado.atkEspecialInimigo = estado.atkEspecialBaseInimigo;
          estado.curaInimigo = estado.curaBaseInimigo;

          estado.round = 1;
          estado.contador_atk_especial = 0;
          rodada = false;
        }
        else
        {
          InterfaceConsole.MostrarStatus(estado);     //Exibição do status do jogador e inimigo
          InterfaceConsole.MostrarAcoes();    //Exibição das ações do jogo
          if (estado.vidaInimigo <= 0)
          {
            Console.Clear();
            Console.WriteLine("Enemy defeated!\n");
            InterfaceConsole.MostrarTextoLento("...");
            Console.ReadKey();
            Console.Clear();

            estado.round++; // Aumenta os atributos do inimigo em 25%

            // Escala dos atributos com base no round atual
            estado.vidaMaxInimigo = (int)(estado.vidaBaseInimigo * Math.Pow(1.25, estado.round - 1));
            estado.curaInimigo = (int)(estado.curaBaseInimigo * Math.Pow(1.25, estado.round - 1));
            estado.atkInimigo = (int)(estado.atkBaseInimigo * Math.Pow(1.25, estado.round - 1));
            estado.atkEspecialInimigo = (int)(estado.atkEspecialBaseInimigo * Math.Pow(1.25, estado.round - 1));

            estado.vidaInimigo = estado.vidaMaxInimigo;
            estado.vida = estado.vidaMaxJogador;
            estado.intel += 80; // Aumenta a pontuação de inteligência do jogador em 80

            HistoriaJogo.MostrarHistoria(estado.round); //Exibição da historia do jogo

            Console.WriteLine("-----------------------------------");
            Console.Clear();
            InterfaceConsole.MostrarTextoLento($"Starting round {estado.round}!...");
            Console.WriteLine("-----------------------------------");
          }
          bool acao_valida = AcaoJogo.MostrarMovimentos(estado);    //Exibição das ações do jogo
          
          if (acao_valida && estado.vida > 0 && estado.vidaInimigo > 0)
          {
            estado.vida = AcaoInimigo(estado);
          }
        }
        
      }
    }
  }
  static int AcaoInimigo(EstadoJogo estado)
  {
    IA_Inimigo.ComportamentoInimigo(estado);
    return estado.vida;
  }
}

 