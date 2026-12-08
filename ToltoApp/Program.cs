using ToltoApp;

List<Toltoallomas> toltoallomas = new List<Toltoallomas>();

foreach (string sor in File.ReadAllLines("toltok.txt").Skip(1))
{
    string[] data = sor.Split("|");
    string azonosito = data[0];
    string varos = data[1];
    string tipus = data[2];
    int teljesitmenyKW = int.Parse(data[3]);
    int napiToltesDb = int.Parse(data[4]);
    int arFtKWh = int.Parse(data[5]);
    bool uzemel = bool.Parse(data[6]);
    Toltoallomas tolto = new Toltoallomas(azonosito, varos, tipus, teljesitmenyKW, napiToltesDb, arFtKWh, uzemel);
    toltoallomas.Add(tolto);
}

Console.WriteLine($"Beolvasott töltőállomások száma: {toltoallomas.Count} db");

Console.WriteLine($"\n1. Szűrés és egyedi értékek:");

Console.WriteLine($"Üzemelő, legalább 150 kW-os töltők: {toltoallomas.Where(x => x.Uzemel && x.TeljesitmenyKW >= 150).Count()}");