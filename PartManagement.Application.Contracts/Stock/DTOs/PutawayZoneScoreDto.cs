namespace PartManagement.Application.Contracts.Stock.DTOs
{
    public class PutawayZoneScoreDto
    {
        public long ZoneId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int Score { get; set; }
        public bool Eliminated { get; set; }
        public string EliminateReason { get; set; }
    }
}
