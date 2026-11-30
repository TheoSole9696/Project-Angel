//Aqui ficam as variáveis do jogo
class EstadoJogo
{
    //variavel de finalização do jogo
    public bool jogoFinalizado = false;
    //Variáveis das rodadas no jogo
    public int round {get; set; } = 1;

    //Declarações de variáveis (jogador)
    public int vidaMaxJogador { get; set; } = 100;
    public int vida {get; set; } = 100;
    public int atk {get; set; } = 20;
    public int atk_especial {get; set; } = 35;
    public int cura {get; set; } = 20;
    public int resistencia {get; set; } = 0;

    //Declarações de variáveis (inimigo)
    public int vidaMaxInimigo { get; set; } = 60;
    public int vidaInimigo {get; set; } = 60;
    public int atkInimigo {get; set; } = 10;
    public int curaInimigo { get; set; } = 15;
    public int atkEspecialInimigo { get; set; } = 20;

    //Valores-base do inimigo
    public int vidaBaseInimigo { get; set; } = 60;
    public int atkBaseInimigo { get; set; } = 10;
    public int curaBaseInimigo { get; set; } = 15;
    public int atkEspecialBaseInimigo { get; set; } = 20;
    //Mantem o olho em ataques especiais realizados, para que o jogador não use infinitamente
    public int contador_atk_especial {get; set; } = 0;

    //Contador da pontuação da inteligência adquirida pelo jogador
    public double intel {get; set; } = 50; 
    
}

