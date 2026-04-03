using BankLibrary;

namespace TestBankLibrary
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void Konstruktor_poprawne_dane()
        {
            var nazwa = "Molka";
            decimal saldoPoczatkowe = 1000;

            var km = new Konto(nazwa, saldoPoczatkowe);

            Assert.AreEqual(nazwa, km.Nazwa);
            Assert.AreEqual(saldoPoczatkowe, km.Saldo);
            Assert.IsFalse(km.JestZablokowane);
        }
    }
}
