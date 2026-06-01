namespace PromillenRechner
{
    class Spruch
    {
        private double _alkoholPromille;

        public Spruch(double alkoholPromille)
        {
            _alkoholPromille = alkoholPromille;
        }

        public string ErhalteSpruch()
        {
            if (_alkoholPromille == 0)
                return "Du bist komplett nüchtern. 🍀";
            else if (_alkoholPromille < 0.3)
                return "Alles unter Kontrolle. ✅";
            else if (_alkoholPromille < 0.8)
                return "Du bist leicht angetrunken. 🍻";
            else if (_alkoholPromille < 1.5)
                return "Du bist betrunken! 🚨";
            else
                return "Gehts dir Gut? Such dir einen Artzt! 😵‍💫";
        }
    }
}
