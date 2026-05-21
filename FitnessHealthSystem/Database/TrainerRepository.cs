using System.Collections.Generic;
using System.Data.SQLite;
using FitnessHealthSystem.Models;

namespace FitnessHealthSystem.Database
{
    public class TrainerRepository
    {
        public void AddTrainer(Trainer trainer)
        {
            using (SQLiteConnection con = DbConnection.GetConnection())
            {
                con.Open();

                string query = "INSERT INTO Trainers(Name, Gender, Specialization, Fee) VALUES(@Name,@Gender,@Specialization,@Fee)";

                SQLiteCommand cmd = new SQLiteCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", trainer.Name);
                cmd.Parameters.AddWithValue("@Gender", trainer.Gender);
                cmd.Parameters.AddWithValue("@Specialization", trainer.Specialization);
                cmd.Parameters.AddWithValue("@Fee", trainer.Fee);

                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateTrainer(Trainer trainer)
        {
            using (SQLiteConnection con = DbConnection.GetConnection())
            {
                con.Open();

                string query = @"UPDATE Trainers 
                                SET Name=@Name,
                                Gender=@Gender,
                                Specialization=@Specialization,
                                Fee=@Fee
                                WHERE Id=@Id";

                SQLiteCommand cmd = new SQLiteCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", trainer.Name);
                cmd.Parameters.AddWithValue("@Gender", trainer.Gender);
                cmd.Parameters.AddWithValue("@Specialization", trainer.Specialization);
                cmd.Parameters.AddWithValue("@Fee", trainer.Fee);
                cmd.Parameters.AddWithValue("@Id", trainer.Id);

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteTrainer(int id)
        {
            using (SQLiteConnection con = DbConnection.GetConnection())
            {
                con.Open();

                string query = "DELETE FROM Trainers WHERE Id=@Id";

                SQLiteCommand cmd = new SQLiteCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Trainer> GetAllTrainers()
        {
            List<Trainer> trainers = new List<Trainer>();

            using (SQLiteConnection con = DbConnection.GetConnection())
            {
                con.Open();

                string query = "SELECT * FROM Trainers";

                SQLiteCommand cmd = new SQLiteCommand(query, con);

                SQLiteDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    trainers.Add(new Trainer
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Gender = reader.GetString(2),
                        Specialization = reader.GetString(3),
                        Fee = reader.GetDecimal(4)
                    });
                }
            }

            return trainers;
        }
    }
}
