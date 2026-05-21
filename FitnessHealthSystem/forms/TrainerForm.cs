using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace FitnessHealthSystem.forms
{
    public partial class TrainerForm : Form
    {
        private string connString = "Data Source=fitness.db;Version=3;";

        public TrainerForm()
        {
            InitializeComponent();
        }

        private void TrainerForm_Load(object sender, EventArgs e)
        {
            FixDatabaseTable();
            LoadTrainerData();
        }

        private void FixDatabaseTable()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Trainer (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                Name TEXT,
                                Gender TEXT,
                                Specialization TEXT,
                                Fee TEXT)";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void LoadTrainerData()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Trainer";
                    SQLiteDataAdapter da = new SQLiteDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvTrainer.DataSource = dt;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading: " + ex.Message); }
        }

        // ===================== THE MISSING METHOD =====================
        private void ClearFields()
        {
            txtName.Clear();
            txtSpecialization.Clear();
            txtFee.Clear();
            cmbGender.SelectedIndex = -1;
            cmbGender.Text = ""; // Ensures the text area is also empty
        }

        private void dgvTrainer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTrainer.Rows[e.RowIndex];

                // If data isn't showing, ensure these indices (1, 2, 3, 4) 
                // match your column order (ID, Name, Gender, Spec, Fee)
                txtName.Text = row.Cells[1].Value?.ToString() ?? "";
                cmbGender.Text = row.Cells[2].Value?.ToString() ?? "";
                txtSpecialization.Text = row.Cells[3].Value?.ToString() ?? "";
                txtFee.Text = row.Cells[4].Value?.ToString() ?? "";
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Please enter a name"); return; }

            using (SQLiteConnection conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string query = "INSERT INTO Trainer (Name, Gender, Specialization, Fee) VALUES (@Name, @Gender, @Spec, @Fee)";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
                    cmd.Parameters.AddWithValue("@Spec", txtSpecialization.Text);
                    cmd.Parameters.AddWithValue("@Fee", txtFee.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Trainer Added!");
            LoadTrainerData();
            ClearFields();
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (dgvTrainer.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvTrainer.CurrentRow.Cells[0].Value);
                using (SQLiteConnection conn = new SQLiteConnection(connString))
                {
                    conn.Open();
                    string query = "UPDATE Trainer SET Name=@Name, Gender=@Gender, Specialization=@Spec, Fee=@Fee WHERE Id=@Id";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtName.Text);
                        cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
                        cmd.Parameters.AddWithValue("@Spec", txtSpecialization.Text);
                        cmd.Parameters.AddWithValue("@Fee", txtFee.Text);
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Trainer Updated!");
                LoadTrainerData();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Please select a row to update.");
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dgvTrainer.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvTrainer.CurrentRow.Cells[0].Value);
                using (SQLiteConnection conn = new SQLiteConnection(connString))
                {
                    conn.Open();
                    string query = "DELETE FROM Trainer WHERE Id=@Id";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Trainer Deleted!");
                LoadTrainerData();
                ClearFields();
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}