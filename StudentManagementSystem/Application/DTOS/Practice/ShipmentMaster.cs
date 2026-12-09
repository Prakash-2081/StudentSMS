using System.ComponentModel.DataAnnotations.Schema;

namespace Application.DTOS.Practice
{
    public class ShipmentMaster
    {
        public int Id { get; set; }
        [ForeignKey(nameof(StartStation))]
        public int StartStationId { get; set; }
        public Station StartStation { get; set; }


        [ForeignKey(nameof(EndStation))]
        public int EndStationId { get; set; }
        public Station EndStation { get; set; }

        public string DeliveryPersonName { get; set; }
        public string DeliveryContactNo { get; set; }
        public string LotNo { get; set; }
     
        public ICollection<ShipmentDetails> ShipmentDetails { get; set; }
    }
}
