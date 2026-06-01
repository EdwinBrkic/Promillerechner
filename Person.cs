using System;

namespace PromillenRechner
{
    class Person
    {
        public const int MAENNLICH = 0;
        public const int WEIBLICH = 1;
        private const double ABBAU_WARTEZEIT_STUNDEN = 1.0;
        private const double ABBAU_PRO_STUNDE = 0.1;
        private const double ANTEIL_WASSER_IM_BLUT = 0.8;
        private const double DICHTE_BLUT_GRAMM_PRO_CCM = 1.055;

        private double _koerpermasse;
        private double _koerpergroesseInCm;
        private DateTime _geburtsdatum;
        private int _geschlecht;

        public double AlkoholPromille { get; private set; } = 0.0;

        public Person(double koerpermasse, double koerpergroesseInCm, DateTime geburtsdatum, int geschlecht)
        {
            _koerpermasse = koerpermasse;
            _koerpergroesseInCm = koerpergroesseInCm;
            _geburtsdatum = geburtsdatum;
            _geschlecht = geschlecht;
        }

        private double AlterInJahren => (DateTime.Now.Subtract(_geburtsdatum).Days / 365.0);

        private double GKW
        {
            get
            {
                if (_geschlecht == MAENNLICH)
                {
                    return 2.447 - 0.09516 * AlterInJahren + 0.1074 * _koerpergroesseInCm + 0.3362 * _koerpermasse;
                }
                else
                {
                    return 0.203 - 0.07 * AlterInJahren + 0.1069 * _koerpergroesseInCm + 0.2466 * _koerpermasse;
                }
            }
        }

        public void Trinke(Getraenk getraenk)
        {
            double alkoholmasse = getraenk.AlkoholmasseInGramm;
            AlkoholPromille = (ANTEIL_WASSER_IM_BLUT * alkoholmasse) / (DICHTE_BLUT_GRAMM_PRO_CCM * GKW);

            double stundenSeitEinnahme = getraenk.StundenSeitEinnahme - ABBAU_WARTEZEIT_STUNDEN;
            if (stundenSeitEinnahme > 0)
            {
                AlkoholPromille -= ABBAU_PRO_STUNDE * stundenSeitEinnahme;
                if (AlkoholPromille < 0)
                    AlkoholPromille = 0;
            }
        }
    }
}
