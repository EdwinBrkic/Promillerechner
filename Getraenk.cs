using System;

namespace PromillenRechner
{
    class Getraenk
    {
        public const double BIER_ALKOHOLGEHALT = 0.05;
        public const double WEIN_ALKOHOLGEHALT = 0.10;
        public const double SCHNAPS_ALKOHOLGEHALT = 0.40;
        private const double DICHTE_ALKOHOL = 0.8;

        private int _volumenInMilliliter;
        private double _alkoholgehalt;
        private DateTime _getrunkenAm;

        public Getraenk(int volumenInMilliliter, double alkoholgehalt, DateTime getrunkenAm)
        {
            _volumenInMilliliter = volumenInMilliliter;
            _alkoholgehalt = alkoholgehalt;
            _getrunkenAm = getrunkenAm;
        }

        public double AlkoholmasseInGramm
        {
            get
            {
                return _volumenInMilliliter * _alkoholgehalt * DICHTE_ALKOHOL;
            }
        }

        public double StundenSeitEinnahme
        {
            get
            {
                return (DateTime.Now - _getrunkenAm).TotalHours;
            }
        }
    }
}
