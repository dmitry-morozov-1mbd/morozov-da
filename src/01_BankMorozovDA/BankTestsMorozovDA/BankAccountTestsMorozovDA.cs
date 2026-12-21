using System;
using BankMorozovDA;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankTestsMorozovDA
{
    [TestClass]
    public sealed class BankAccountTestsMorozovDA
    {
        private const double OpeningBalanceMorozovDA = 425.75;
        private const double ToleranceMorozovDA = 0.000001;

        [TestMethod]
        public void DebitUpdatesBalanceMorozovDA()
        {
            var account = new BankAccountMorozovDA("Дмитрий Морозов", OpeningBalanceMorozovDA);
            const double expected = 339.25;

            account.DebitMorozovDA(86.50);

            Assert.AreEqual(expected, account.BalanceMorozovDA, ToleranceMorozovDA,
                "Неверный остаток после списания 86,50.");
        }

        [TestMethod]
        public void DebitRejectsBelowZeroMorozovDA()
        {
            var account = new BankAccountMorozovDA("Дмитрий Морозов", OpeningBalanceMorozovDA);
            const double amount = -0.01;

            try
            {
                account.DebitMorozovDA(amount);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                StringAssert.Contains(ex.Message, BankAccountMorozovDA.NegativeDebitMorozovDA);
                Assert.AreEqual("amount", ex.ParamName);
                Assert.AreEqual(amount, (double)ex.ActualValue, ToleranceMorozovDA);
                Assert.AreEqual(OpeningBalanceMorozovDA, account.BalanceMorozovDA, ToleranceMorozovDA);
                return;
            }
            Assert.Fail("Ожидался отказ при списании суммы {0}.", amount);
        }

        [TestMethod]
        public void DebitRejectsOverdraftMorozovDA()
        {
            var account = new BankAccountMorozovDA("Дмитрий Морозов", OpeningBalanceMorozovDA);
            const double amount = 425.76;

            try
            {
                account.DebitMorozovDA(amount);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                StringAssert.Contains(ex.Message, BankAccountMorozovDA.OverdraftMorozovDA);
                Assert.AreEqual("amount", ex.ParamName);
                Assert.AreEqual(amount, (double)ex.ActualValue, ToleranceMorozovDA);
                Assert.AreEqual(OpeningBalanceMorozovDA, account.BalanceMorozovDA, ToleranceMorozovDA);
                return;
            }
            Assert.Fail("Ожидался отказ при списании суммы {0}.", amount);
        }
    }
}
