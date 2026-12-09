using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOS.Practice
{
    internal class PracticeService
    {
        public int abc(int a,int b)
        {
            return a + b;

        }
        public int abc(int a, int b,int c)
        {
            return a + b + c;
        }
        public void Method(int ConId)
        {
            //List<ResultDTO> resultDTO = new();
            //List<Station> stations = new();
            //List<Consignment> consignments=new();
            List<ShipmentMaster> shipmentMasters=new();

            var abc = shipmentMasters.SelectMany(s => (s.ShipmentDetails),(s, d) => new
            {
                s.LotNo,
                d.Quantity,
            }).ToList();

            var abc2 = shipmentMasters.SelectMany(s => s.ShipmentDetails.Select(d => new
            {
                s.Id,
                d.Quantity
            })).ToList();

            
            string[] fruits = ["Apple","Banana","Mango","PineApple","Apple"];
            for(int i = 0; i < fruits.Length; i++)
            {
                for (int j = i + 1; j < fruits.Length; j++)
                {
                    if (string.Equals(fruits[i], fruits[j], StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"Duplicate Found at {j+1}");
                    }
                }
            }

        }
    }
}
