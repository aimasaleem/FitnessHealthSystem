using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessHealthSystem.Database
{
    public class DbConnection
    {


        private static string connectionString = "Data Source=FitnessDB.db;Version=3;Busy Timeout=5000;Journal Mode=Wal;";

        public static SQLiteConnection GetConnection()
            {
                return new SQLiteConnection(connectionString);
            }
        }
    }

