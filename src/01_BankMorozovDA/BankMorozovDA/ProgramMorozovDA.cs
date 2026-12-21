using System;

namespace BankMorozovDA
{
    internal static class ProgramMorozovDA
    {
        public static void Main()
        {
            var account = new BankAccountMorozovDA("Дмитрий Морозов", 405.75);
            account.CreditMorozovDA(20.00);
            account.DebitMorozovDA(86.50);
            Console.WriteLine("Владелец счёта {0}. Остаток {1:F2}.",
                account.OwnerMorozovDA, account.BalanceMorozovDA);
        }
    }
}
