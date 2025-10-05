public class Bestelling<T>
{
    private static int teller = 0;

    public int Id { get; private set; }
    public T Item { get; set; }
    public DateTime Datum { get; set; }
    public int Aantal { get; set; }
    public Periode? AbonnementPeriode { get; set; }

    // Event
    public event Action<string> Besteld;

    public Bestelling(T item, int aantal, Periode? periode = null)
    {
        teller++;
        Id = teller;
        Item = item;
        Datum = DateTime.Now;
        Aantal = aantal;
        AbonnementPeriode = periode;
    }

    public Tuple<string, int, double> Bestel()
    {
        double totaal = 0;
        string isbn = "";

        if (Item is Boek boek)
        {
            totaal = boek.Prijs * Aantal;
            isbn = boek.Isbn;
        }

        Besteld?.Invoke($"✅ Bestelling {Id} bevestigd: {Aantal}x '{Item}' besteld op {Datum}.");
        return Tuple.Create(isbn, Aantal, totaal);
    }

    public override string ToString()
    {
        return $"Bestelling {Id}: {Item} | Aantal: {Aantal} | Datum: {Datum}";
    }
}
