using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace blackmoor_zoo
{
    public partial class create_account : Form
    {
        public string filename = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "usrnpsswrd1.txt");
        public string line;
        public string usrnm;
        public string psswrd;
        public string nme;
        public string mail;
        public string usernpass;
        public string emails;
        public create_account()
        {
            InitializeComponent();
        }

        //opens sign in form
        private void buttonback_Click(object sender, EventArgs e)
        {
            Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
            Close();
        }

        //writes username and password to text file
        private void buttoncreate_Click(object sender, EventArgs e)
        {
            using (StreamWriter writer = new StreamWriter(filename, append: true))
            {
                if(yesemails.Checked != true && noemails.Checked != true)
                {
                    MessageBox.Show("please select an option");
                }

                else if (yesemails.Checked == true || noemails.Checked == true)
                {
                    if (yesemails.Checked == true)
                    {
                        emails = "yes";
                    }

                    if (noemails.Checked == true)
                    {
                        emails = "no";
                    }

                    writer.Write(username.Text + "," + password.Text + "," + name.Text + "," + email.Text + "," + emails + "\n");

                    MessageBox.Show("created sign in");
                    writer.Close();

                    Hide();
                    Form1 form1 = new Form1();
                    form1.ShowDialog();
                    Close();
                }
            }
         
        }

        //sets usrnm to username.text
        private void username_TextChanged(object sender, EventArgs e)
        {
            usrnm = username.Text;
        }

        //sets psswrd to password.text
        private void password_TextChanged(object sender, EventArgs e)
        {
            psswrd = password.Text;
        }

        //sets nme to name.text
        private void name_TextChanged(object sender, EventArgs e)
        {
            nme = name.Text;
        }

        //sets mail to email.text
        private void email_TextChanged(object sender, EventArgs e)
        {
            mail = email.Text;
        }
    }
}