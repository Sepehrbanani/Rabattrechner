// Func<decimal, decimal> mitMehrwertsteuer = netto => netto * 1.19m;

// Func<decimal, decimal, decimal> mitRabatt =
//     (preis, prozent) => preis - preis * prozent / 100;

// Func<string> begruessung = () => "Willkommen im Shop";

// Action<string> ausgeben = text => Console.WriteLine("> " + text);

// ausgeben(begruessung());

// ausgeben("100 Euro netto sind " + mitMehrwertsteuer(100m) + " Euro brutto");

// ausgeben("200 Euro mit 15 Prozent Rabatt: " + mitRabatt(200m, 15) + " Euro");
//////////////////////////////////////////////////////////

// Func<decimal, decimal> keinRabatt = preis => preis;

// Func<decimal, decimal> blackFriday = preis => preis * 0.8m;

// Func<decimal, decimal> staffelrabatt = preis =>
// {
//     if (preis >= 500)
//     {
//         return preis * 0.9m;
//     }

//     return preis * 0.97m;
// };

// Console.WriteLine("Ohne Rabatt: " + Endpreis(1299.90m, keinRabatt) + " Euro");
// Console.WriteLine("Black Friday: " + Endpreis(1299.90m, blackFriday) + " Euro");
// Console.WriteLine("Staffel, teuer: " + Endpreis(1299.90m, staffelrabatt) + " Euro");
// Console.WriteLine("Staffel, günstig: " + Endpreis(24.90m, staffelrabatt) + " Euro");
// Console.WriteLine("Gutschein 30 Euro: " + Endpreis(100m, preis => preis - 30) + " Euro");

// decimal Endpreis(decimal preis, Func<decimal, decimal> regel)
// {
//     decimal ergebnis = regel(preis);

//     if (ergebnis < 0)
//     {
//         return 0;
//     }

//     return Math.Round(ergebnis, 2);
// }
///////////////////////////////////////////////////
using Rabattrechner;
List<Produkt> produkte = new List<Produkt>();

produkte.Add(new Produkt { Name = "Notebook Pro 15", Preis = 1299.90m, Bestand = 12 });
produkte.Add(new Produkt { Name = "USB-C Maus", Preis = 24.90m, Bestand = 60 });
produkte.Add(new Produkt { Name = "Monitor 27 Zoll", Preis = 299.90m, Bestand = 0 });

Func<decimal, decimal> blackFriday = preis => preis * 0.8m;

Func<decimal, decimal> staffelrabatt = preis =>
{
    if (preis >= 500)
    {
        return preis * 0.5m;
    }

    return preis * 0.97m;
};

Action<Produkt> ausverkauftMelden = p =>
{
    if (p.Bestand == 0)
    {
        Console.WriteLine(p.Name + " ist ausverkauft.");
    }
};

Console.WriteLine("Black Friday:");
produkte.ForEach(p => Console.WriteLine("  " + p.Name + ": " + Endpreis(p.Preis, blackFriday) + " Euro"));

Console.WriteLine("Staffelrabatt:");
produkte.ForEach(p => Console.WriteLine("  " + p.Name + ": " + Endpreis(p.Preis, staffelrabatt) + " Euro"));

produkte.ForEach(ausverkauftMelden);
decimal aktionsrabatt = 10;

Func<decimal, decimal> aktion =
    preis => preis - preis * aktionsrabatt / 100;

Console.WriteLine("Aktion mit 10 Prozent: " + Endpreis(200m, aktion) + " Euro");

aktionsrabatt = 50;

Console.WriteLine("Dieselbe Aktion danach: " + Endpreis(200m, aktion) + " Euro");

decimal Endpreis(decimal preis, Func<decimal, decimal> regel)
{
    decimal ergebnis = regel(preis);

    if (ergebnis < 0)
    {
        return 0;
    }

    return Math.Round(ergebnis, 2);
}