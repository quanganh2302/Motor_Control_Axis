using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DA2419_Application_VS19
{
    public partial class LoginPage : Form
    {

        string _userName = "admin";
        string _password = "dsm2021@";

        public LoginPage()
        {
            InitializeComponent();
            this.Location = new Point(100, 400);
        }
        private SettingForm settingForm;
        private string PasswordRecover = Properties.Settings.Default.secondePassword;
        private string DecodePassword(string encodedPassword)
        {
            string[] codes = encodedPassword.Split('-');
            char[] chars = new char[codes.Length];
            for (int i = 0; i < codes.Length; i++)
            {
                chars[i] = (char)int.Parse(codes[i]);
            }
            return new string(chars);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userInput = textBox1.Text;
            string passwordInput = textBox2.Text;


            if (settingForm == null || settingForm.IsDisposed)
            {
                settingForm = new SettingForm();
                settingForm.FormClosed += (s, args) => settingForm = null; // Reset on close
                if (userInput == _userName && (passwordInput == _password || passwordInput == DecodePassword(PasswordRecover)))
                {
                    SettingForm settingForm = new SettingForm();
                    settingForm.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Wrong user name or password");
                }
            }
            else
            {
                settingForm.Focus(); // Bring existing form to front
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.PerformClick();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }
}
