using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Domain.Data.Abstraction.Entities
{
    public sealed class Campaign
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public decimal BonusPercentage { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }

        private Campaign() { }

        public Campaign(string name, decimal bonusPercentage, DateTime start, DateTime end)
        {
            Id = Guid.NewGuid();
            Name = name;
            BonusPercentage = bonusPercentage;
            StartDate = start;
            EndDate = end;
        }

        public decimal ApplyBonus(decimal amount)
        {
            return amount * BonusPercentage;
        }
    }
}
