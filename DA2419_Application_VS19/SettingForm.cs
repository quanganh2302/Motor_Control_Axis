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
    public partial class SettingForm : Form
    {

        public SettingForm()
        {
            InitializeComponent();
            GetSettting();
        }

        private void GetSettting()
        {
            TbOrigin.Text = Properties.Settings.Default.Origin;
            TbUpHight.Text = Properties.Settings.Default.UpHight;
            TbUp.Text = Properties.Settings.Default.Up;
            TbDown.Text = Properties.Settings.Default.Down;
            TbDownHight.Text = Properties.Settings.Default.DownHight;
            TbRunTCH.Text = Properties.Settings.Default.RunTch;
            TbTchPosLow.Text = Properties.Settings.Default.TchPosLow;
            TbTchPosHight.Text = Properties.Settings.Default.TchPosHight;
            TbStop.Text = Properties.Settings.Default.Stop;
            TbVKX.Text = Properties.Settings.Default.VKX;
            TbSWIR2.Text = Properties.Settings.Default.SWIR;

            TbDistan.Text = Properties.Settings.Default.DistanceLimit;
            TbMinSpeed.Text = Properties.Settings.Default.MinSpeed;
            TbMaxSpeed.Text = Properties.Settings.Default.MaxSpeed;
            TbPPR.Text = Properties.Settings.Default.PulPerRevolution;
            TbThreadPitch.Text = Properties.Settings.Default.ThreadPitch;

        }

        private void SaveSetting()
        {
            Properties.Settings.Default.Origin = TbOrigin.Text;
            Properties.Settings.Default.UpHight = TbUpHight.Text;
            Properties.Settings.Default.Up = TbUp.Text;
            Properties.Settings.Default.Down = TbDown.Text;
            Properties.Settings.Default.DownHight = TbDownHight.Text;
            Properties.Settings.Default.RunTch = TbRunTCH.Text;
            Properties.Settings.Default.TchPosLow = TbTchPosLow.Text;
            Properties.Settings.Default.TchPosHight = TbTchPosHight.Text;
            Properties.Settings.Default.Stop = TbStop.Text;
            Properties.Settings.Default.VKX = TbVKX.Text;
            Properties.Settings.Default.SWIR = TbSWIR2.Text;


            Properties.Settings.Default.DistanceLimit = TbDistan.Text;
            Properties.Settings.Default.MinSpeed = TbMinSpeed.Text;
            Properties.Settings.Default.MaxSpeed = TbMaxSpeed.Text;
            Properties.Settings.Default.PulPerRevolution = TbPPR.Text;
            Properties.Settings.Default.ThreadPitch = TbThreadPitch.Text;

            Properties.Settings.Default.Save();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSetting();
                GetSettting();
                MessageBox.Show("Setting updated");
            }
            catch
            {

            }


        }
    }
}
