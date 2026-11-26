using RetoInterfaces;

class Program
{
    static void Main()
    {
        MusicPlayer player = new MusicPlayer();

        Console.WriteLine($"Estado inicial: {player.GetCurrentTrack()}");

        player.LoadTrack("La Cumparsita - Orquesta D'Arienzo");
        Console.WriteLine($"Pista actual: {player.GetCurrentTrack()}");

        player.Play();
        player.Pause();
        player.Play();
        player.Stop();

        Console.WriteLine($"Estado tras detener: {player.GetCurrentTrack()}");
    }
}