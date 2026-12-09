using System.ComponentModel.DataAnnotations.Schema;

namespace Application.DTOS.Practice
{
    public class ShipmentDetails
    {
        public int Id {  get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }

        [ForeignKey(nameof(StartStation))]
        public int StartStationId { get; set; }
        public Station StartStation { get; set; }


        [ForeignKey(nameof(CurrentStation))]
        public int CurrentStationId { get; set; }
        public Station CurrentStation { get; set; }

        [ForeignKey(nameof(EndStation))]
        public int EndStationId { get; set; }
        public Station EndStation { get; set; }

        public ShipmentMaster ShipmentMaster { get; set; }
    }
}
