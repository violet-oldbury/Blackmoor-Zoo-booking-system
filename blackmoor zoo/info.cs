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
    public partial class info : Form
    {
        public info()
        {
            InitializeComponent();
        }


        //opens home menu then closes info
        private void buttonback_Click(object sender, EventArgs e)
        {
            Hide();
            home_menu home_Menu = new home_menu();
            home_Menu.ShowDialog();
            Close();
        }
    }
}
