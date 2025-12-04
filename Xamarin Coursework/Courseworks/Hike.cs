using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Courseworks
{
    [Table("Hike")]
    public class Hike
    {
        [PrimaryKey, AutoIncrement]
        public int HikeId { get; set; }
        public string HikeName { get; set; }
        public string Location { get; set; }
        public string NumberofPeople { get; set; }
        public DateTime HikeDate { get; set; }
        public double Distance { get; set; }
        public string Difficulty { get; set; }
        public bool Pets { get; set; }
        public bool ParkingAvailable { get; set; }
        public Hike() { }
        public Hike(int hikeId, string hikeName, string location, string numberofPeople, DateTime hikeDate, bool isChecked, double distance, string difficulty, bool pets, bool parkingAvailable)
        {
            HikeId = hikeId;
            HikeName = hikeName;
            Location = location;
            NumberofPeople = numberofPeople;
            HikeDate = hikeDate;
            Distance = distance;
            Difficulty = difficulty;
            Pets = pets;
            ParkingAvailable = parkingAvailable;
        }

    }
}
