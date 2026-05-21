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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            UserRepository repo = new UserRepository();

            bool check = repo.Login(txtEmail.Text, txtPassword.Text);

            if (check)
            {
                DashboardForm d = new DashboardForm();
                d.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Login");
            }
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            SignupForm s = new SignupForm();
            s.Show();
        }
    }
    }
    

