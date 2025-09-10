using System;

class TV
{
    private int canal;
    private int ultimoCanal;
    private int volume;
    private bool ligada;
    private bool mudo;

    public TV()
    {
        canal = 1;            // Canal inicial
        ultimoCanal = 1;      // Último canal assistido
        volume = 50;          // Volume inicial
        ligada = false;       // TV começa desligada
        mudo = false;         // Mudo começa desligado
    }

    // Liga a TV e volta no último canal assistido
    public void Ligar()
    {
        ligada = true;
        canal = ultimoCanal;
        Console.WriteLine($"TV ligada no canal {canal}");
    }

    // Desliga a TV e salva o último canal
    public void Desligar()
    {
        ligada = false;
        ultimoCanal = canal;
        Console.WriteLine("TV desligada");
    }

    // Trocar canal diretamente
    public void MudarCanal(int novoCanal)
    {
        if (!ligada)
        {
            Console.WriteLine("A TV está desligada.");
            return;
        }

        if (novoCanal >= 1 && novoCanal <= 520)
        {
            canal = novoCanal;
            Console.WriteLine($"Canal alterado para {canal}");
        }
        else
        {
            Console.WriteLine("Canal inválido! A TV possui apenas 520 canais.");
        }
    }

    // Passar canal para cima
    public void ProximoCanal()
    {
        if (!ligada) return;
        canal = (canal < 520) ? canal + 1 : 1;
        Console.WriteLine($"Canal: {canal}");
    }

    // Passar canal para baixo
    public void CanalAnterior()
    {
        if (!ligada) return;
        canal = (canal > 1) ? canal - 1 : 520;
        Console.WriteLine($"Canal: {canal}");
    }

    // Aumentar volume
    public void AumentarVolume()
    {
        if (!ligada) return;
        if (!mudo && volume < 100)
        {
            volume++;
            Console.WriteLine($"Volume: {volume}");
        }
    }

    // Diminuir volume
    public void DiminuirVolume()
    {
        if (!ligada) return;
        if (!mudo && volume > 0)
        {
            volume--;
            Console.WriteLine($"Volume: {volume}");
        }
    }

    // Ativar/Desativar mudo
    public void AtivarMudo()
    {
        if (!ligada) return;
        mudo = !mudo;
        Console.WriteLine(mudo ? "Mudo ativado" : "Mudo desativado");
    }

    // Mostrar status da TV
    public void MostrarStatus()
    {
        Console.WriteLine($"Ligada: {ligada} | Canal: {canal} | Volume: {(mudo ? "Mudo" : volume)}");
    }
}

class Program
{
    static void Main()
    {
        TV minhaTv = new TV();

        minhaTv.Ligar();
        minhaTv.MudarCanal(10);
        minhaTv.ProximoCanal();
        minhaTv.AumentarVolume();
        minhaTv.AtivarMudo();
        minhaTv.MostrarStatus();
        minhaTv.Desligar();
    }
}
