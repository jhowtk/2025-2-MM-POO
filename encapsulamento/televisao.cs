public class Televisao
{
    private const int VOL_MAX = 100;
    private const int VOL_MIN = 0;
    private const int CANAL_MAX = 520;
    private const int CANAL_MIN = 1;
    
    private int volumeAtual;
    private int canalAtual;
    
    
    public Televisao(float tamanho)

    {
        Tamanho = tamanho;
        Canal = Ultimocanal;
    }



    public float Tamanho { get;}
    public int Resolucao { get; set; }
    public int Volume { get; private set; }
    public int Canal { get; private set; }
    public bool Estado { get; set; } 

    public void Ligar()

        { 
        Estado = (true);
        Canal = Ultimocanal;
        Console.WriteLine($"TV Ligado no {Canal}");
        }

    public void Desligar()
        {
        Estado = false;
        Ultimocanal = Canal;
        Console.WriteLine("Tv Desligada");
        }
        


    public void AumentarVolume()

    {
        if(Volume < VOL_MAX)
            Volume++;
        else
        Console.WriteLine("Tv já está no max.");
    }
}
