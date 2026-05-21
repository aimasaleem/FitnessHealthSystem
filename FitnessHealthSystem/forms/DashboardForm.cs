using FitnessHealthSystem.forms;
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
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            MemberForm m = new MemberForm();
            m.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm l = new LoginForm();
            l.Show();

            this.Hide();
        }

        private void btnTrainer_Click(object sender, EventArgs e)
        {
            this.Hide();
            TrainerForm tf = new TrainerForm();
            tf.ShowDialog();
            this.Show();
        }
    }
    }

