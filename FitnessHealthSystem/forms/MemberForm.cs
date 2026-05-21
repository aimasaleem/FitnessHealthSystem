using FitnessHealthSystem.Database; // Ensures link to your Repository
using System;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;

namespace FitnessHealthSystem.Forms
{
    public partial class MemberForm : Form
    {
        // 1. Setup the Repository
        private MemberRepository repo = new MemberRepository();

        public MemberForm()
        {
            // THIS MUST REMAIN THE FIRST LINE
            InitializeComponent();

            // 2. MANUAL EVENT CONNECTIONS
            // We do this after InitializeComponent so the controls exist
            this.Load += MemberForm_Load;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void LoadData()
        {
            try
            {
                // Only load if repo and grid are ready
                DataTable dt = repo.GetMembers();
                if (dt != null)
                {
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                // Show error but don't crash the program
                MessageBox.Show("Could not load members: " + ex.Message);
            }
        }

        private void MemberForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtAge.Text, out int age))
            {
                repo.AddMember(txtName.Text, age, txtPhone.Text, txtPackage.Text, dtJoinDate.Text);
                MessageBox.Show("Member Added!");
                LoadData();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Please enter a valid number for age.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
                if (int.TryParse(txtAge.Text, out int age))
                {
                    repo.UpdateMember(id, txtName.Text, age, txtPhone.Text, txtPackage.Text, dtJoinDate.Text);
                    MessageBox.Show("Member Updated!");
                    LoadData();
                    ClearFields();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
                repo.DeleteMember(id);
                LoadData();
                ClearFields();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtAge.Clear();
            txtPhone.Clear();
            txtPackage.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.CurrentRow != null)
            {
                var row = dataGridView1.CurrentRow;
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtAge.Text = row.Cells["Age"].Value?.ToString();
                txtPhone.Text = row.Cells["Phone"].Value?.ToString();
                txtPackage.Text = row.Cells["Package"].Value?.ToString();
                dtJoinDate.Text = row.Cells["JoinDate"].Value?.ToString();
            }
        }
    }
}