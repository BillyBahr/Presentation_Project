namespace BigIronRail.Blazor.BusinessObjects
{
    public class SightingSummary
    {
        public int CarMasterId { get; set; }
        public string CarName { get; set; } = "";
        public DateTime? LastSightingDate { get; set; }
        public string LastSightingTimeFormatted { get; set; } = "";
        public bool IsExpanded { get; set; } = false;
        public List<SightingDetail> Details { get; set; } = new();
    }
}
