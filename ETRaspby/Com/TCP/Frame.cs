namespace ETRaspby
{
    public class Frame
    {
        public int Nr { get; private set; }
        public bool KorrekturInitial { get; private set; }
        public bool LetztesTeil { get; private set; }
        public int XValSource { get; private set; }
        public int YValSource { get; private set; }
        public int XValDest { get; private set; }
        public int YValDest { get; private set; }
        public int RotValDest { get; private set; }

        public Frame(
            int nr,
            bool korrekturInitial,
            bool letztesTeil,
            int xValSource,
            int yValSource,
            int xValDest,
            int yValDest,
            int rotValDest)
        {
            Nr = nr;
            KorrekturInitial = korrekturInitial;
            LetztesTeil = letztesTeil;
            XValSource = xValSource;
            YValSource = yValSource;
            XValDest = xValDest;
            YValDest = yValDest;
            RotValDest = rotValDest;
        }
    }
}