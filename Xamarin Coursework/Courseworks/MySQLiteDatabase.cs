using Microsoft.Maui.Graphics;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Courseworks
{
    internal class MySQLiteDatabase
    {
        private SQLiteConnection dbConnection;
        public const string DB_FILENAME = "MyDB.db3";
        public const SQLiteOpenFlags FLAGS = SQLiteOpenFlags.ReadWrite
            | SQLiteOpenFlags.Create
            | SQLiteOpenFlags.SharedCache;
        public string dbPath = "";

        public const string HIKE_TABLE = "Hike";
        public const string HIKE_ID_COL = "ID";
        public const string HIKE_NAME_COL = "HikeName";
        public const string LOCATION_COL = "Location";
        public const string HIKE_DATE_COL = "HikeDate";
        public const string DISTANCE_COL = "Distance";
        public const string DIFFICULTY_COL = "Difficulty";
        public const string PETS_COL = "Pets";
        public const string PARKING_AVAILABLE_COL = "ParkingAvailable";
        public MySQLiteDatabase()
        {
         init();
        }
        private void init()
        {
            dbPath = System.IO.Path.Combine(FileSystem.AppDataDirectory, DB_FILENAME);
            dbConnection = new SQLiteConnection(dbPath, FLAGS);
            dbConnection.CreateTable<Hike>();
        }
        public int insertHike(Hike h)
        {
            return dbConnection.Insert(h);
        }
        public int updateHike(Hike h)
        {
            return dbConnection.Update(h);
        }
        public int deleteHike(int id)
        {
            return dbConnection.Delete<Hike>(id);
        }
        public int deleteAllHikes()
        {
            return dbConnection.DeleteAll<Hike>();
        }
        public ObservableCollection<Hike> loadHike()
        {
            return (new ObservableCollection<Hike>(dbConnection.Table<Hike>().ToList()));
        }
    }
}
