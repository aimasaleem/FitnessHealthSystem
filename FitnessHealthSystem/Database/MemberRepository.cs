using System.Data;
using System.Data.SQLite;

namespace FitnessHealthSystem.Database
{
    public class MemberRepository
    {
        public void AddMember(string name, int age, string phone,
            string package, string joinDate)
        {
            using (SQLiteConnection con = DbConnection.GetConnection())
            {
                con.Open();

                string query = @"INSERT INTO Members
                                (Name,Age,Phone,Package,JoinDate)
                                VALUES(@n,@a,@p,@pkg,@d)";

                SQLiteCommand cmd = new SQLiteCommand(query, con);

                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@a", age);
                cmd.Parameters.AddWithValue("@p", phone);
                cmd.Parameters.AddWithValue("@pkg", package);
                cmd.Parameters.AddWithValue("@d", joinDate);

                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetMembers()
        {
            using (SQLiteConnection con = DbConnection.GetConnection())
            {
                con.Open();

                SQLiteDataAdapter da =
                    new SQLiteDataAdapter("SELECT * FROM Members", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }

        public void DeleteMember(int id)
        {
            using (SQLiteConnection con = DbConnection.GetConnection())
            {
                con.Open();

                string query = "DELETE FROM Members WHERE Id=@id";

                SQLiteCommand cmd = new SQLiteCommand(query, con);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateMember(int id, string name, int age,
            string phone, string package, string joinDate)
        {
            using (SQLiteConnection con = DbConnection.GetConnection())
            {
                con.Open();

                string query = @"UPDATE Members
                                SET Name=@n,
                                Age=@a,
                                Phone=@p,
                                Package=@pkg,
                                JoinDate=@d
                                WHERE Id=@id";

                SQLiteCommand cmd = new SQLiteCommand(query, con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@a", age);
                cmd.Parameters.AddWithValue("@p", phone);
                cmd.Parameters.AddWithValue("@pkg", package);
                cmd.Parameters.AddWithValue("@d", joinDate);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
