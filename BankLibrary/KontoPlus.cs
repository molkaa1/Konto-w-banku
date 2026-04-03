namespace BankLibrary
{
    public class KontoPlus : Konto
    {
        private decimal limitDebetowy;
        private bool limitWykorzystany = false;

        public KontoPlus(string klient, decimal saldo = 0, decimal limit = 0)
            : base(klient, saldo)
        {
            limitDebetowy = limit;
        }

        public override void Wyplac(decimal kwota)
        {

        }
        
       }
}