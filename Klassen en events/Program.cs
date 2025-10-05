class Program
{
    static void Main()
    {
        // Drie boeken
        Boek boek1 = new Boek("123", "De Kleine Prins", "Gallimard", 12.5);
        Boek boek2 = new Boek("456", "De Hobbit", "HarperCollins", 18.9);
        Boek boek3 = new Boek("567", "Harry Potter", "Bloomsbury", 24.99);

        // Twee tijdschriften
        Tijdschrift t1 = new Tijdschrift("789", "National Geographic", "NG Media", 7.5, Periode.Maandelijks);
        Tijdschrift t2 = new Tijdschrift("101", "De Tijd", "Mediahuis", 4.5, Periode.Dagelijks);

        // Bestellingen
        Bestelling<Boek> b1 = new Bestelling<Boek>(boek1, 3);
        b1.Besteld += msg => Console.WriteLine(msg);
        var result1 = b1.Bestel();
        Console.WriteLine($"ISBN: {result1.Item1}, Aantal: {result1.Item2}, Totaal: €{result1.Item3}");

        Console.WriteLine();

        Bestelling<Tijdschrift> b2 = new Bestelling<Tijdschrift>(t1, 2, Periode.Maandelijks);
        b2.Besteld += msg => Console.WriteLine(msg);
        var result2 = b2.Bestel();
        Console.WriteLine($"ISBN: {result2.Item1}, Aantal: {result2.Item2}, Totaal: €{result2.Item3}");
    }
}
