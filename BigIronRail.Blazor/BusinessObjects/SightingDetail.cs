namespace BigIronRail.Blazor.BusinessObjects
{
    public class SightingDetail
    {
        public string? SightingDateFormatted { get; set; } = "";
        public string? SightingTimeFormatted { get; set; } = "";
        public string LoadEmpty { get; set; } = string.Empty;
        public string SightingCity { get; set; } = "";
        public string SightingState { get; set; } = "";
        public string Road { get; set; } = "";
        public string DestinationCity { get; set; } = "";
        public string DestinationState { get; set; } = "";
    }
}
