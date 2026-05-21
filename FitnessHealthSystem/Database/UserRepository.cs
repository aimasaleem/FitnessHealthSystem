using System.Data.SQLite;
using BC = BCrypt.Net.BCrypt; // 1. Added this alias for BCrypt

namespace FitnessHealthSystem.Database
{
    public class UserRepository
    {
        public bool Signup(string name, string email, string password)
        {
            using (SQLiteConnection con = DbConnection.GetConnection())
            {
                con.Open();

                // 2. Hash the password before saving
                string hashedPassword = BC.HashPassword(password);

                string query = "INSERT INTO Users(Name,Email,Password) VALUES(@n,@e,@p)";

                SQLiteCommand cmd = new SQLiteCommand(query, con);

                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", hashedPassword); // Use the hash here

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Login(string email, string password)
        {
            using (SQLiteConnection con = DbConnection.GetConnection())
            {
                con.Open();

                // 3. IMPORTANT: Only search by Email. 
                // We cannot check the password in the SQL string anymore.
                string query = "SELECT Password FROM Users WHERE Email=@e";

                SQLiteCommand cmd = new SQLiteCommand(query, con);
                cmd.Parameters.AddWithValue("@e", email);

                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // 4. Retrieve the hashed password from the database
                        string storedHash = reader["Password"].ToString();

                        // 5. Compare the plain text password with the stored hash
                        return BC.Verify(password, storedHash);
                    }
                }

                return false; // Email not found
            }
        }
    }
}