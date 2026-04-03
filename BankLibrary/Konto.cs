namespace BankLibrary
{
    public class Konto
    {
        protected string klient;
        protected decimal bilans;
        protected bool zablokowane = false;

        private Konto() { } 

        public Konto(string klient, decimal bilansNaStart = 0)
        {
            this.klient = klient;
            this.bilans = bilansNaStart;
        }

        public string Nazwa => klient;
        public decimal Bilans => bilans;
        public bool JestZablokowane => zablokowane;

        public void BlokujKonto() => zablokowane = true;
        public void OdblokujKonto() => zablokowane = false;

        public virtual void Wplac(decimal kwota)
        {
            if (kwota <= 0) throw new ArgumentOutOfRangeException();
            bilans += kwota;
        }

        public virtual void Wyplac(decimal kwota)
        {
            if (zablokowane) throw new InvalidOperationException("Konto jest zablokowane.");
            if (kwota <= 0) throw new ArgumentOutOfRangeException();
            if (kwota > bilans) throw new ArgumentException("Brak srodkow.");

            bilans -= kwota;
        }

        public override string ToString() => $"{klient}: {bilans} PLN, blokada: {zablokowane}";
    }
}