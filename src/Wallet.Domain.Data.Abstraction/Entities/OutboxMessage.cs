using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Domain.Data.Abstraction.Entities
{
    public sealed class OutboxMessage
    {
        public Guid Id { get; set; }
        public string Type { get; set; }
        public string Payload { get; set; }
        public DateTime OccurredOn { get; set; }
        public DateTime? ProcessedOn { get; set; }
    }
}
