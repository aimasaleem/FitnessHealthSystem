using FitnessHealthSystem.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FitnessHealthSystem.Forms
{
    public partial class SignupForm : Form
    {
        public SignupForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // 1. Validation: Ensure no fields are empty before hitting the database
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            UserRepository repo = new UserRepository();

            // This calls your updated Bcrypt logic automatically
            bool check = repo.Signup(
                txtName.Text,
                txtEmail.Text,
                txtPassword.Text);

            if (check)
            {
                MessageBox.Show("Signup Successful! Your account is now secured.");

                // 2. Clear the password box for security before closing
                txtPassword.Clear();

                this.Close();
            }
            else
            {
                MessageBox.Show("Signup failed. The email might already be in use.");
            }
        }
        
                    }
        }
    
    

