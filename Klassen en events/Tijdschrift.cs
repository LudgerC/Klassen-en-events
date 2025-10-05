public enum Periode
{
    Dagelijks,
    Wekelijks,
    Maandelijks
}

public class Tijdschrift : Boek
{
    public Periode Verschijningsperiode { get; set; }

    public Tijdschrift() { }

    public Tijdschrift(string isbn, string naam, string uitgever, double prijs, Periode periode)
        : base(isbn, naam, uitgever, prijs)
    {
        Verschijningsperiode = periode;
    }

    public override void Lees()
    {
        base.Lees();

        Console.Write("Verschijningsperiode (0=Dagelijks, 1=Wekelijks, 2=Maandelijks): ");
        int keuze = Convert.ToInt32(Console.ReadLine());
        Verschijningsperiode = (Periode)keuze;
    }

    public override string ToString()
    {
        return $"Tijdschrift: {Naam} (ISBN: {Isbn}), Uitgever: {Uitgever}, Prijs: €{Prijs}, Periode: {Verschijningsperiode}";
    }
}
