namespace GridEquipmentManager.API.DTOs
{
    public class EquipmentDto
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public double VoltageKV { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime LastInspection { get; set; }
    }
}
