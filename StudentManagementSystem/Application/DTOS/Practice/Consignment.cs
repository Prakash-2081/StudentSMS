using System.ComponentModel.DataAnnotations.Schema;

namespace Application.DTOS.Practice
{
    public class Consignment:BaseDTO
    {
        [ForeignKey(nameof(StartStation))]
        public int StartStationId { get; set; }
        public Station StartStation { get; set; }

        [ForeignKey(nameof(EndStation))]
        public int EndStationId { get; set; }
        public Station EndStation { get; set; }
        public Money Money { get; set; }
    }
}
