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

namespace blackmoor_zoo
{
    public partial class Form1 : Form
    {
        public string filename = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "usrnpsswrd1.txt");
        public string line;
        public string usrnm;
        public string psswrd;
        public string usernpass;
        public Form1()
        {
            InitializeComponent();
        }

        // if inputted username and password do match validatecredentials then show message box that
        // says signed in then opens home menu,if not then show message box that says invalid credentials
        private void buttonsignin_Click(object sender, EventArgs e)
        {
            if (validatecredentials(usrnm, psswrd))
            {
                MessageBox.Show("signed in");

                Hide();
                home_menu home_Menu = new home_menu();
                home_Menu.ShowDialog();
                Close();
            }

            else
            {
                MessageBox.Show("invalid credentials");
            }
        }

        //try to read all lines of the text document, if it cannot find matching username and password return false, if it can find them return true
        private bool validatecredentials(string username1, string password1)
        {
            try
            {
                string[] lines = File.ReadAllLines(filename);

                foreach (string line in lines)
                {
                    string[] credentials = line.Split(',');
                    if (credentials.Length == 5)
                    {
                        string fileUsername = credentials[0];
                        string filePassword = credentials[1];
                        string filename = credentials[2];
                        string filemail = credentials[3];
                        string fileyesno = credentials[4];

                        if (fileUsername == username1 && filePassword == password1)
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("file location not found");
                return false;
            }
            catch (IOException)
            {
                MessageBox.Show("cannot access the file because it is being used by another process.");
                return false;
            }
        }

        //sets usrnm to usernamein.text
        private void usernamein_TextChanged(object sender, EventArgs e)
        {
            usrnm = usernamein.Text;
        }

        //sets psswrd to password.text
        private void passwordin_TextChanged(object sender, EventArgs e)
        {
            psswrd = passwordin.Text;
        }

        //opens create account then closes this form
        private void buttoncreate_Click(object sender, EventArgs e)
        {
            Hide();
            create_account creataccount = new create_account();
            creataccount.ShowDialog();
            Close();
        }

        //makes password show up hidden when showpass state is changed 
        private void showpass_CheckedChanged(object sender, EventArgs e)
        {
            passwordin.UseSystemPasswordChar = !showpass.Checked;
        }

        //on load makes password hidden
        private void Form1_Load(object sender, EventArgs e)
        {
            passwordin.UseSystemPasswordChar = !showpass.Checked;
        }

    }
}
