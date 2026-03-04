namespace sws.Dtos
{
    public class ApplyLeaveDto
    {
        public string Reason { get; set; } = string.Empty;
        public int Duration { get; set; }
        public string Destination { get; set; } = string.Empty;
    }
}
