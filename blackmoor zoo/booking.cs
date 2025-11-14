using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Xml.Linq;

namespace blackmoor_zoo
{
    public partial class booking : Form
    {
        public string filename = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "blackmoor zoo receipt.txt");
        public decimal amountnum = 0;
        
        public booking()
        {
            InitializeComponent();
        }

        //adds 1 to childnum and adds 7.95 to amount
        private void pluschild_Click(object sender, EventArgs e)
        {
            int childnumber = Convert.ToInt32(childnum.Text);
            childnum.Text = Convert.ToString(childnumber + 1);

            amountnum = amountnum + Convert.ToDecimal(7.95);
            amount.Text = "£" + Convert.ToString(amountnum);
        }

        //minus 1 to childnum and minus 7.95 to amount unless the childnum is 0
        private void minuschild_Click(object sender, EventArgs e)
        {
            int childnumber = Convert.ToInt32(childnum.Text);
            if (childnumber != 0)
            {
                childnum.Text = Convert.ToString(childnumber - 1);

                amountnum = amountnum - Convert.ToDecimal(7.95);
                amount.Text = "£" + Convert.ToString(amountnum);
            }
        }

        //adds 1 to adultnum.text
        private void plusadult_Click(object sender, EventArgs e)
        {
            int adultnumber = Convert.ToInt32(adultnum.Text);
            adultnum.Text = Convert.ToString(adultnumber + 1);

            amountnum = amountnum + Convert.ToDecimal(8.95);
            amount.Text = "£" + Convert.ToString(amountnum);
        }

        //minus 1 to adultnum.text
        private void minusadult_Click(object sender, EventArgs e)
        {
            int adultnumber = Convert.ToInt32(adultnum.Text);
            if (adultnumber != 0)
            { 
                adultnum.Text = Convert.ToString(adultnumber - 1);

                amountnum = amountnum - Convert.ToDecimal(8.95);
                amount.Text = "£" + Convert.ToString(amountnum);
            }
        }

        //adds 1 to famnum.text
        private void plusfam_Click(object sender, EventArgs e)
        {
            int famnumber = Convert.ToInt32(famnum.Text);
            famnum.Text = Convert.ToString(famnumber + 1);

            amountnum = amountnum + Convert.ToDecimal(28.90);
            amount.Text = "£" + Convert.ToString(amountnum);
        }

        //minus 1 to famnum.text
        private void minusfam_Click(object sender, EventArgs e)
        {
            int famnumber = Convert.ToInt32(famnum.Text);
            if (famnumber != 0)
            { 
                famnum.Text = Convert.ToString(famnumber - 1);

                amountnum = amountnum - Convert.ToDecimal(28.90);
                amount.Text = "£" + Convert.ToString(amountnum);
            }
        }

        //opens info then closes booking
        private void buttonback_Click(object sender, EventArgs e)
        {
            Hide();
            home_menu home_Menu = new home_menu();
            home_Menu.ShowDialog();
            Close();
        }

        //writes number of tickets, date selected and total amount of money to blackmoor zoo reciept.txt
        private void purchase_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(childnum.Text) != 0 || Convert.ToInt32(adultnum.Text) != 0 || Convert.ToInt32(famnum.Text) != 0)
            {
                using (StreamWriter writer = new StreamWriter(filename, append: false))
                {
                    if(Convert.ToInt32(childnum.Text) != 0)
                    {
                        writer.Write("childs ticket = " + childnum.Text + "\n");
                    }

                    if(Convert.ToInt32(adultnum.Text) != 0)
                    {
                        writer.Write("adults ticket = " + adultnum.Text + "\n");
                    }

                    if(Convert.ToInt32(famnum.Text) != 0)
                    {
                        writer.Write("family ticket = " + famnum.Text + "\n");
                    }

                    DateTime datetime = calender.SelectionStart;
                    writer.Write("date: " + datetime);

                    writer.Write("\n" + "total = " + amount.Text);
                    writer.Close();
                    MessageBox.Show("reciept made. find it at my documents");
                }
            }

            else
            {
                MessageBox.Show("no tickets selected");
            }
        }
    }
}
