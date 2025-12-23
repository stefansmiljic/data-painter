namespace DataPainter;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    ///
    /// input slika

    /// metoda za enkodiranje
    /// sta da enkoduje
    /// download encodovanog
    ///
    /// metoda za dekodiranje
    /// prikaz dekodiranog
    /// download dekodiranog
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}