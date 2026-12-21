using System;

namespace BankMorozovDA
{
    public sealed class BankAccountMorozovDA
    {
        public const string OverdraftMorozovDA = "На счёте недостаточно средств.";
        public const string NegativeDebitMorozovDA = "Списывать отрицательную сумму нельзя.";

        public string OwnerMorozovDA { get; }
        public double BalanceMorozovDA { get; private set; }

        public BankAccountMorozovDA(string owner, double openingBalance)
        {
            OwnerMorozovDA = owner;
            BalanceMorozovDA = openingBalance;
        }

        public void DebitMorozovDA(double amount)
        {
            if (amount > BalanceMorozovDA)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, OverdraftMorozovDA);
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, NegativeDebitMorozovDA);

            BalanceMorozovDA -= amount;
        }

        public void CreditMorozovDA(double amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            BalanceMorozovDA += amount;
        }
    }
}
