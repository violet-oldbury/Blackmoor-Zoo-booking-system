using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace blackmoor_zoo
{
    public partial class home_menu : Form
    {
        public home_menu()
        {
            InitializeComponent();
        }

        // opens sign in then closes home menu
        private void buttonback_Click(object sender, EventArgs e)
        {
            Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
            Close();
        }

        //opens booking then closes home menu
        private void book_Click(object sender, EventArgs e)
        {
            Hide();
            booking booking = new booking();
            booking.ShowDialog();
            Close();
        }

        //opens info then closes home menu
        private void info_Click(object sender, EventArgs e)
        {
            Hide();
            info info = new info();
            info.ShowDialog();
            Close();
        }
    }
}
