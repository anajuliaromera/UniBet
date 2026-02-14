namespace UniBet.Entities
{
    public class Deposit: EntityBase
    {
        public float DepositAmount { get; set; }
        public string DepositType { get; set; }
        public int UserId { get; set; }
        public DateTime DateTime { get; set; }

    }
}
