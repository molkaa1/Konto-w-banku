namespace BankLibrary
{
    public class KontoLimit
    {
        private Konto _konto; 
        private decimal limit;

        public KontoLimit(string klient, decimal saldo, decimal limit)
        {
            _konto = new Konto(klient, saldo);
            this.limit = limit;
        }

        public void Wplac(decimal kwota) => _konto.Wplata(kwota);
    }
}