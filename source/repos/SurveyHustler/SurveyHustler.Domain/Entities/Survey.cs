using SurveyHustler.Domain.Common;

namespace SurveyHustler.Domain.Entities
{
    public class Survey : AuditableBaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string Link { get; set; } = null!;
        
        public int MaxResponseNo { get; set; }
        public int NoOfResponses { get; set; }
        public decimal ChargePerResponse { get; set; }
        //gateway fee should be included also
        public decimal GatewayFee { get; set; } //considering this also
        public decimal ConditionsCharge => 750 * Conditions.Count(); //not sure yet
        public decimal RespondentsCharge => ChargePerResponse * MaxResponseNo;
        public decimal Commission => 0.05m * RespondentsCharge;//reconfigure this correctly. thinking of adding gateway fee as charge also
        public decimal TotalAmount => RespondentsCharge + Commission + ConditionsCharge;
        public bool IsVerified { get; set; } = false;
        public DateTimeOffset Begin { get; set; }
        public DateTimeOffset End => Begin.AddMonths(3);
        public bool IsClosed { get; set; }
        public ICollection<Condition> Conditions { get; } = [];
        public ICollection<Person> Persons { get; } = [];
    }
}
