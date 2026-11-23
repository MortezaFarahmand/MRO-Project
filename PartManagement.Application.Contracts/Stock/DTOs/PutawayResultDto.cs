namespace PartManagement.Application.Contracts.Stock.DTOs
{
    public class PutawayResultDto
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public long? SuggestedZoneId { get; set; }
        public string SuggestedZoneCode { get; set; }
        public List<PutawayZoneScoreDto> Candidates { get; set; } = new();

        public static PutawayResultDto Fail(string message) =>
            new() { Succeeded = false, Message = message };

        public static PutawayResultDto Ok(long zoneId, string code, List<PutawayZoneScoreDto> all) =>
            new()
            {
                Succeeded = true,
                SuggestedZoneId = zoneId,
                SuggestedZoneCode = code,
                Candidates = all,
                Message = "OK"
            };
    }
}
