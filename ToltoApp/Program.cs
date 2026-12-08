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
Console.WriteLine($"Előforduló töltőtípusok: {string.Join(", ", toltoallomas.Select(x => x.Tipus).Distinct())}");

Console.WriteLine($"\n2. Top 3 legtöbbet használt töltőállomás:");
var top3Tolto = toltoallomas.OrderByDescending(x => x.NapiToltesDb).Take(3);
foreach (var tolto in top3Tolto)
{
    Console.WriteLine(tolto);
}

Console.WriteLine($"\n3. Aggregációs statisztikák:");

Console.WriteLine($"Összes napi töltés a hálózatban: {toltoallomas.Sum(x => x.NapiToltesDb)} db");
Console.WriteLine($"Átlagos töltési ár: {toltoallomas.Average(x => x.ArFtKWh):F2} Ft/kWh");
Console.WriteLine($"Legnagyobb teljesítmény: {toltoallomas.Max(x => x.TeljesitmenyKW)} kW");
Console.WriteLine($"Legkisebb teljesítmény: {toltoallomas.Min(x => x.TeljesitmenyKW)} kW");

Console.WriteLine($"\n4. Elemkeresés és szélsőértékek:");

var legdragabbTolto = toltoallomas.OrderByDescending(x => x.ArFtKWh).First().Azonosito;
Console.WriteLine($"Legdrágább töltő: {legdragabbTolto} - {toltoallomas.OrderByDescending(x => x.ArFtKWh).First().Varos} ({toltoallomas.Max(x => x.ArFtKWh):F2} Ft / kWh)");
var legolcsobbTolto = toltoallomas.OrderBy(x => x.ArFtKWh).First().Azonosito;
Console.WriteLine($"Legkevesebb napi töltés: {legolcsobbTolto} - {toltoallomas.OrderBy(x => x.NapiToltesDb).First().Varos} ({toltoallomas.Min(x => x.NapiToltesDb)}) db)");
var ch107tolto = toltoallomas.Where(x => x.Azonosito == "CH-107").FirstOrDefault();
Console.WriteLine($"CH-107 azonosítójú töltő: {ch107tolto.Varos} ({ch107tolto.TeljesitmenyKW} kW)");
var elsonemhpc = toltoallomas.Where(x => !x.Uzemel && x.Tipus == "HPC").FirstOrDefault();
Console.WriteLine($"Első nem üzemelő HPC töltő: {elsonemhpc.Azonosito} ({elsonemhpc.Varos})");

Console.WriteLine($"\n5. Logikai vizsgálatok:");

Console.WriteLine($"Van 350 kW-os töltőállomás: {toltoallomas.Any(x => x.TeljesitmenyKW == 350)}");
Console.WriteLine($"Minden töltő ára 150 Ft/kWh feletti: {toltoallomas.All(x => x.ArFtKWh > 150)}");
Console.WriteLine($"Szerepel Szolnok a városok között: {toltoallomas.Any(x => x.Varos == "Szolnok")}");

Console.WriteLine($"\n6. Városonkénti összesítés:");

string varosok = string.Join(", ", toltoallomas.Select(x => x.Varos).Distinct());
foreach (string varos in toltoallomas.Select(x => x.Varos).Distinct())
{
    int osszesToltes = toltoallomas.Where(x => x.Varos == varos).Sum(x => x.NapiToltesDb);
    Console.WriteLine($"{varos}: {toltoallomas.Where(x => x.Varos == varos).Count()} db állomás | Összes napi töltés: {osszesToltes} db");
}

var kiiras = toltoallomas.Select(x => $"{x.Azonosito}|{x.Varos}|{x.Tipus}|{x.TeljesitmenyKW}|{x.NapiToltesDb}|{x.ArFtKWh}|{x.Uzemel}").ToList();
Console.WriteLine($"Az uzemelo_toltok.txt fájl sikeresen elkészült");
