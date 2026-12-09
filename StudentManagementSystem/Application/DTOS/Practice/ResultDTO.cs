namespace Application.DTOS.Practice
{
    internal class ResultDTO:BaseDTO
    {
        public int ShipmentMasterId { get; set; }
        public string StartStationName { get; set; }
        public string CurrentStationName { get; set; }
        public string LotNo { get; set; }
        public string DeliveryPersonName { get; set; }
        public string DeliveryContactNo { get; set; }
        public string Status { get; set; }
        public int Quantity { get; set; }
    }
}
