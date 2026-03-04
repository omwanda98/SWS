namespace sws.Dtos
{
    public class UnitResponseDto
    {
        public int UnitID { get; set; }
        public string UnitName { get; set; } = string.Empty;
        // You can add soldier count if useful, but no full list
        public int SoldierCount { get; set; }
    }
}
