using System;

namespace PromillenRechner
{
    class PromilleRechner
    {
        private Person _person;
        private Getraenk _getraenk;

        public void BerechnePromille()
        {
            _person = FragePersonenDaten();
            _getraenk = FrageGetraenkeDaten();

            _person.Trinke(_getraenk);

            Console.WriteLine($"\nDein aktueller Promillewert beträgt: {_person.AlkoholPromille:F3} ‰");

            Spruch spruch = new Spruch(_person.AlkoholPromille);
            Console.WriteLine($"Spruch: {spruch.ErhalteSpruch()}");
        }

        private Person FragePersonenDaten()
        {
            Console.WriteLine("\n--- Personendaten eingeben ---");
            Console.Write("Körpergewicht (kg): ");
            double gewicht = double.Parse(Console.ReadLine());

            Console.Write("Körpergröße (cm): ");
            double groesse = double.Parse(Console.ReadLine());

            Console.Write("Geburtsdatum (TT.MM.JJJJ): ");
            DateTime geburtsdatum;
            DateTime.TryParse(Console.ReadLine(), out geburtsdatum);

            Console.Write("Geschlecht (0 = Männlich, 1 = Weiblich): ");
            int geschlecht = int.Parse(Console.ReadLine());

            return new Person(gewicht, groesse, geburtsdatum, geschlecht);
        }

        private Getraenk FrageGetraenkeDaten()
        {
            Console.WriteLine("\n--- Getränkedaten eingeben ---");
            Console.Write("Volumen in Milliliter: ");
            int volumen = int.Parse(Console.ReadLine());

            Console.WriteLine("Getränkearten:");
            Console.WriteLine("1 = Bier (5%)");
            Console.WriteLine("2 = Wein (10%)");
            Console.WriteLine("3 = Schnaps (40%)");
            Console.Write("Bitte wählen: ");
            int v = int.Parse(Console.ReadLine());
            int auswahl = v;

            double alkoholgehalt = auswahl switch
            {
                1 => Getraenk.BIER_ALKOHOLGEHALT,
                2 => Getraenk.WEIN_ALKOHOLGEHALT,
                3 => Getraenk.SCHNAPS_ALKOHOLGEHALT,
                _ => Getraenk.BIER_ALKOHOLGEHALT
            };

            Console.Write("Trinkzeitpunkt (TT.MM.JJJJ HH:MM): ");
            DateTime getrunkenAm;
            DateTime.TryParse(Console.ReadLine(), out getrunkenAm);

            return new Getraenk(volumen, alkoholgehalt, getrunkenAm);
        }
    }
}
