using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Timer = System.Windows.Forms.Timer;
using DA2419_Application_VS19.Component;
using System.Runtime.Remoting.Messaging;
using System.Diagnostics;
using System.Threading;
using Microsoft.Win32;
using System.IO;


namespace DA2419_Application_VS19
{
    public partial class Form1 : Form
    {
        private string targetProcessName = "notepad"; // Replace with the target program's name (without ".exe")
        private Thread monitorThread;
        private bool isMonitoring = true;

        // Importing CreateRoundRectRgn function from gdi32.dll to create rounded rectangle regions
        [DllImport("gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
    int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        #region Field

        // Timers for various functionalities
        private Timer blinkTimer;
        private Timer mouseLeaveTimerPos1, mouseLeaveTimerPos2, mouseLeaveTimerPos3, mouseLeaveTimerPos4; // Timers for mouse leave button events
        // Variables to track button and connection states
        private bool isButtonVisible = true; // Check state of button current coordiante
        private bool isAutoRun = false; // Check state of button mode
        private bool isRunTch = false;
        private bool isActive = false;// Check state of connection
        private int isInputReadData = 0;
        // Panels for popup menus
        private Panel popupMore1;
        private Panel popupMore2;
        private Panel popupMore3;
        private Panel popupMore4;
        // Action buttons for save and delete operations
        private ActionButton btnSavePos1;
        private ActionButton btnDelPos1;
        private ActionButton btnSavePos2;
        private ActionButton btnDelPos2;
        private ActionButton btnSavePos3;
        private ActionButton btnDelPos3;
        private ActionButton btnSavePos4;
        private ActionButton btnDelPos4;
        #region Variable color
        public static Color bgFormColor = ColorTranslator.FromHtml("#272727");
        private readonly Color textColor = ColorTranslator.FromHtml("#ebe9fc");
        private readonly Color textSecondaryColor = ColorTranslator.FromHtml("#cec9f8");
        private readonly Color bgCardColor = ColorTranslator.FromHtml("#3D3D3D");
        private readonly Color bgBlack = ColorTranslator.FromHtml("#1E1E1E");
        public static Color DashColor = ColorTranslator.FromHtml("#616161");
        public static Color accentColor = ColorTranslator.FromHtml("#ed6a11");
        private readonly Color accentColor300 = ColorTranslator.FromHtml("#F9B49F");
        private readonly Color accentColor700 = ColorTranslator.FromHtml("#F58766");
        private readonly Color grayColor = ColorTranslator.FromHtml("#696969");
        private readonly Color emergencyColor = ColorTranslator.FromHtml("#f92f60");
        private readonly Color activeColor = ColorTranslator.FromHtml("#00d26a");
        private readonly Color primaryColor = ColorTranslator.FromHtml("#003262");
        private readonly Color secondaryColor = ColorTranslator.FromHtml("#020024");
        #endregion

        #region Variable of Project

        //Data config
        private string configsFolderPath = Path.Combine(Application.StartupPath, "Configs");
        private string filePath;



        float distanceLimtit = int.Parse(Properties.Settings.Default.DistanceLimit);// distance of 2 limit (mm)
        int threadPitch = int.Parse(Properties.Settings.Default.ThreadPitch); // Bước ren
        int pulsesPerRevolution = int.Parse(Properties.Settings.Default.PulPerRevolution); // xung/vòng
        float distanceMove; // Real distance that Z moved
        float minSpeed = int.Parse(Properties.Settings.Default.MinSpeed); // Min speed of track bar (m/s)
        float maxSpeed = int.Parse(Properties.Settings.Default.MaxSpeed); // Max speed of track bar (m/s)
        int minCoordinateZ = -155; // Min corrdinate Z axis (mm)
        int maxCoordinateZ = 0; // Max corrdinate Z axis (mm)
        #endregion

        #endregion

        #region Auto run when start windown
        //RegistryKey reg = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
        #endregion
        public Form1()
        {
            #region Auto run when start windown
            //reg.SetValue("DSM application", Application.ExecutablePath.ToString());
            #endregion
            InitializeComponent();
            int minCoordinateZ = (int)distanceLimtit * -1; // Min corrdinate Z axis (mm)

            filePath = Path.Combine(configsFolderPath, "config_data.txt");

            /// <summary>
            /// Initialize timers for mouse leave events
            /// Delay event when mouse leave button for dont hidden popup before move mouse enter
            /// </summary>
            /// 
            #region Variable of more button
            mouseLeaveTimerPos1 = new Timer();
            mouseLeaveTimerPos1.Interval = 150; // Check after 150ms
            mouseLeaveTimerPos1.Tick += MouseLeaveTimerPos1_Tick; // Create function to handle mouse leave event

            mouseLeaveTimerPos2 = new Timer();
            mouseLeaveTimerPos2.Interval = 150; // Check after 150ms
            mouseLeaveTimerPos2.Tick += MouseLeaveTimerPos2_Tick;

            mouseLeaveTimerPos3 = new Timer();
            mouseLeaveTimerPos3.Interval = 150; // Check after 150ms
            mouseLeaveTimerPos3.Tick += MouseLeaveTimerPos3_Tick;

            mouseLeaveTimerPos4 = new Timer();
            mouseLeaveTimerPos4.Interval = 150; // Check after 150ms
            mouseLeaveTimerPos4.Tick += MouseLeaveTimerPos4_Tick;
            #endregion

            #region Application UI
            // Form
            this.BackColor = Color.Magenta; // Set the background color
            this.TransparencyKey = Color.Magenta; // Make the background transparent
            this.Width = 264;
            this.Height = 735;

            formPanel.Size = this.Size;
            formPanel.BackColor = bgFormColor; // Background color
            formPanel.ForeColor = textColor; // Text color
            //formPanel.Location = new Point(0, 0);
            formPanel.Font = new Font(controlLabel.Font, FontStyle.Bold);
            formPanel.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, formPanel.Width, formPanel.Height, 20, 20)); // Function to draw panel with border radious
            PnlDash.BackColor = DashColor;
            RbVKX.Checked = true;
            //this.FormBorderStyle = FormBorderStyle.FixedSingle;
            //this.MaximizeBox = false;
            //// Set the start position to manual
            //this.StartPosition = FormStartPosition.Manual;
            //// Set the position to (100, 100)
            this.Location = new System.Drawing.Point(100, 60);
            //// Hidden navbar
            //this.FormBorderStyle = FormBorderStyle.None;
            // Set up input position limits max value
            inputPos1.MaxValue = maxCoordinateZ;
            inputPos2.MaxValue = maxCoordinateZ;
            inputPos3.MaxValue = maxCoordinateZ;
            inputPos4.MaxValue = maxCoordinateZ;
            // Set up input position limits min value
            inputPos1.MinValue = minCoordinateZ;
            inputPos2.MinValue = minCoordinateZ;
            inputPos3.MinValue = minCoordinateZ;
            inputPos4.MinValue = minCoordinateZ;

            //Logo 
            #region Logo
            pictureBox1.Image = ResizeImage(Properties.Resources.logo_01, 20, 20);
            pictureBox1.Size = new Size(24, 24);
            pictureBox1.Location = new Point(10, 9);
            dsm.Location = new Point(34, 10);
            #endregion

            // State
            #region State
            // Label
            stateLabel.ForeColor = textColor; // set text color for label
            stateLabel.Text = "Auto mode"; // set text content for label
            // Active led state 
            activeState.Size = new Size(20, 20);
            activeState.Position = new Point(152, 9);

            #endregion

            //Coordinate Card 
            #region Coordinate card
            currentCoor.Text = "0.00";

            coordianteLabel.ForeColor = accentColor;
            coordianteLabel.Font = new Font(controlLabel.Font, FontStyle.Bold);
            coordinateCard.BackColor = bgCardColor;
            coordinateCard.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, coordinateCard.Width, coordinateCard.Height, 10, 10)); // Function to draw panel with border radious
            // active led of limit in home position
            limitHome.State = ActiveButton.ButtonState.Emergency; // state color of active led property
            limitHome.Size = new Size(16, 16);
            // active led of limit in bottom position
            limitNe.State = ActiveButton.ButtonState.Emergency; // state color of active led property
            limitNe.Size = new Size(16, 16);
            // active led of current positon
            currentPos.State = ActiveButton.ButtonState.Active; // state color of active led property
            currentPos.Size = new Size(16, 16);

            // Initialize and start the blink timer
            blinkTimer = new Timer();
            blinkTimer.Interval = 300; // set delay time
            blinkTimer.Tick += BlinkTimer_Tick; // create funtion that performs a task when called
            blinkTimer.Start(); // start delay time
            #endregion

            // Control card
            #region Control card
            controlLabel.ForeColor = accentColor;
            controlLabel.Font = new Font(controlLabel.Font, FontStyle.Bold);
            controlCard.BackColor = bgCardColor;
            controlCard.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, controlCard.Width, controlCard.Height, 10, 10)); // Function to draw panel with border radious
            // Button control 
            // Resize image of button control z axis
            btnUpHigh.Image = ResizeImage(Properties.Resources.icon_double_up, 24, 24); // call function to resize image of button
            btnUp.Image = ResizeImage(Properties.Resources.icon_up, 24, 24);
            btnHome.Image = ResizeImage(Properties.Resources.icon_home, 24, 24);
            btnDown.Image = ResizeImage(Properties.Resources.icon_down, 24, 24);
            btnDownHigh.Image = ResizeImage(Properties.Resources.icon_double_down, 24, 24);
            // Cursor event
            btnUpHigh.Cursor = Cursors.Hand;
            btnHome.Cursor = Cursors.Hand;
            btnUp.Cursor = Cursors.Hand;
            btnDown.Cursor = Cursors.Hand;
            btnDownHigh.Cursor = Cursors.Hand;
            // Background of button control z axis
            #region BG bgBlack
            btnUpHigh.BackColor = bgBlack;
            btnHome.BackColor = bgBlack;
            btnUp.BackColor = bgBlack;
            btnDown.BackColor = bgBlack;
            btnDownHigh.BackColor = bgBlack;
            #endregion
            // Handle event change background color when mouse enter and left of button that controls the z axis
            #region Event button
            btnUpHigh.MouseEnter += HandleMouseEnterButton;
            btnUpHigh.MouseLeave += HandleMouseLeaveButton;

            btnHome.MouseEnter += HandleMouseEnterButton;
            btnHome.MouseLeave += HandleMouseLeaveButton;

            btnUp.MouseEnter += HandleMouseEnterButton;
            btnUp.MouseLeave += HandleMouseLeaveButton;

            btnDown.MouseEnter += HandleMouseEnterButton;
            btnDown.MouseLeave += HandleMouseLeaveButton;

            btnDownHigh.MouseEnter += HandleMouseEnterButton;
            btnDownHigh.MouseLeave += HandleMouseLeaveButton;

            #endregion

            #endregion
            //Change speed Card 
            #region Change speed card
            changeSpeedLabel.ForeColor = accentColor;
            changeSpeedLabel.Font = new Font(controlLabel.Font, FontStyle.Bold);
            changeSpeedCard.BackColor = bgCardColor;
            changeSpeedCard.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, changeSpeedCard.Width, changeSpeedCard.Height, 10, 10)); // Function to draw panel with border radious
            currentSpeedLabel.Text = $" {minSpeed.ToString("F2")} mm/s"; // Change the value of current speed from a float type to a string and print it in the format .00 (F2) 
            //TrackBar
            customSlider1.ValueChanged += CustomSlider1_ValueChanged; // Create a function that will perform a task when the value of trackbar changeas
            customSlider1.TrackColorLeft = textColor;
            customSlider1.TrackColorRight = bgBlack;
            customSlider1.ThumbColor = accentColor;
            minSpeedLabel.Text = minSpeed.ToString();
            maxSpeedLabel.Text = maxSpeed.ToString();

            #endregion

            //Teaching card
            autoModeLabel.ForeColor = accentColor;
            autoModeLabel.Font = new Font(controlLabel.Font, FontStyle.Bold);
            autoModeCard.BackColor = bgCardColor;
            autoModeCard.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, autoModeCard.Width, autoModeCard.Height, 10, 10)); // Function to draw panel with border radious
            /// <summary>
            /// Note for improve in the next version : 
            /// Create a  function or something to generate multiple action led
            /// </summary>
            //Run button
            #region Jog button
            // Active pos 1
            activePos1.Size = new Size(14, 14);
            activePos1.Position = new Point(52, 48);
            activePos1.State = ActiveButton.ButtonState.Normal;
            btnRunPos1.Cursor = Cursors.Hand;
            // Active pos 2
            activePos2.Size = new Size(14, 14);
            activePos2.Position = new Point(52, 78);
            activePos2.State = ActiveButton.ButtonState.Normal;
            btnRunPos2.Cursor = Cursors.Hand;

            // Active pos 3
            activePos3.Size = new Size(14, 14);
            activePos3.Position = new Point(52, 108);
            activePos3.State = ActiveButton.ButtonState.Normal;
            btnRunPos3.Cursor = Cursors.Hand;

            // Active pos 4
            activePos4.Size = new Size(14, 14);
            activePos4.Position = new Point(52, 138);
            activePos4.State = ActiveButton.ButtonState.Normal;
            btnRunPos4.Cursor = Cursors.Hand;

            // Button Run pos 1
            btnRunPos1.Image = ResizeImage(Properties.Resources.icon_start, 12, 12);
            btnRunPos2.Image = ResizeImage(Properties.Resources.icon_start, 12, 12);
            btnRunPos3.Image = ResizeImage(Properties.Resources.icon_start, 12, 12);
            btnRunPos4.Image = ResizeImage(Properties.Resources.icon_start, 12, 12);

            btnRunPos1.MouseEnter += HandleMouseEnterButton;
            btnRunPos1.MouseLeave += HandleMouseLeaveButton;
            btnRunPos2.MouseEnter += HandleMouseEnterButton;
            btnRunPos2.MouseLeave += HandleMouseLeaveButton;
            btnRunPos3.MouseEnter += HandleMouseEnterButton;
            btnRunPos3.MouseLeave += HandleMouseLeaveButton;
            btnRunPos4.MouseEnter += HandleMouseEnterButton;
            btnRunPos4.MouseLeave += HandleMouseLeaveButton;

            btnMorePos1.Image = ResizeImage(Properties.Resources.icon_more, 12, 12);
            btnMorePos2.Image = ResizeImage(Properties.Resources.icon_more, 12, 12);
            btnMorePos3.Image = ResizeImage(Properties.Resources.icon_more, 12, 12);
            btnMorePos4.Image = ResizeImage(Properties.Resources.icon_more, 12, 12);

            btnAutoRun.Cursor = Cursors.Hand;
            btnAutoRun.BackColor = bgBlack;
            btnAutoRun.MouseEnter += HandleMouseEnterButton;
            btnAutoRun.MouseLeave += HandleMouseLeaveButton;
            #endregion
            // Clear all label
            // Handle change color of clear all label text when mouse enter and mouse left
            lBSetting.MouseEnter += (s, e) => lBSetting.ForeColor = accentColor;
            lBSetting.MouseLeave += (s, e) => lBSetting.ForeColor = textColor;
            //clearAllLabel.MouseClick += ClearAllLabel_MouseClick; // Create funtion that is triggred when the CLear all label is clicked
            lBSetting.Cursor = Cursors.Hand;

            /// <summary>
            /// Note for improve in the next version : 
            /// Create a  function or something to generate multiple hidden panel and save, delete button
            /// </summary>
            // Panel hidden 1
            #region Button more pos 1
            // Genereate panel hidden 1
            popupMore1 = new Panel // Change property of UI
            {
                Size = new Size(82, 70),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Cursor = Cursors.Hand,
            };
            this.Controls.Add(popupMore1); // Generate Panel
            popupMore1.MouseEnter += popupMore1_MouseEnter; // Create fuction that is triggerd when panel hidden 1 is mouse enter 
            popupMore1.MouseLeave += popupMore1_MouseLeave; // Create fuction that is triggerd when panel hidden 1 is mouse leave

            // Button save teaching position in hidden panel
            #region Button Save Pos 1
            btnSavePos1 = new ActionButton // Change property of UI
            {
                Size = new Size(80, 34),
                BackColor = bgBlack,
                Image = ResizeImage(Properties.Resources.icon_save, 20, 20),
                ButtonText = "Save",
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0),
                TextPadding = new Padding(10, 0, 0, 0),
                BorderRadius = 0,
                BorderColor = grayColor
            };
            // Handle change UI when hover button save position
            btnSavePos1.MouseEnter += btnShowPos1_MouseEnter;
            btnSavePos1.MouseLeave += btnShowPos1_MouseLeave;
            // Handle function when hover button save position
            btnSavePos1.MouseEnter += btnSavePos1_MouseEnter;
            btnSavePos1.MouseLeave += btnSavePos1_MouseLeave;
            // Handle function when click button save position
            btnSavePos1.MouseClick += btnSavePos1_MouseClick;
            #endregion

            // Button delete
            #region Button Delete Pos 1
            btnDelPos1 = new ActionButton // Change property of UI
            {
                Location = new Point(0, 34),
                Size = new Size(80, 34),
                BackColor = bgBlack,
                Image = ResizeImage(Properties.Resources.icon_delete, 18, 18),
                ButtonText = "Delete",
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0),
                TextPadding = new Padding(10, 0, 0, 0),
                BorderRadius = 0,
                BorderColor = grayColor
            };
            // Handle change UI when hover button delete position
            btnDelPos1.MouseEnter += btnShowPos1_MouseEnter;
            btnDelPos1.MouseLeave += btnShowPos1_MouseLeave;
            // Handle function when hover button delete position
            btnDelPos1.MouseEnter += btnDelPos1_MouseEnter;
            btnDelPos1.MouseLeave += btnDelPos1_MouseLeave;
            // Handle function when click button delete position
            btnDelPos1.MouseClick += btnDelPos1_MouseClick;


            #endregion
            // Generate button delete and save in panel hidden 1
            popupMore1.Controls.Add(btnSavePos1);
            popupMore1.Controls.Add(btnDelPos1);

            #endregion

            // Panel hidden 2
            #region Button more pos 2
            popupMore2 = new Panel
            {
                Size = new Size(82, 70),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Cursor = Cursors.Hand
            };
            this.Controls.Add(popupMore2);

            // Button save ver2
            #region Button Save Pos 2
            btnSavePos2 = new ActionButton
            {
                Size = new Size(80, 34),
                BackColor = bgBlack,
                Image = ResizeImage(Properties.Resources.icon_save, 20, 20),
                ButtonText = "Save",
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0),
                TextPadding = new Padding(10, 0, 0, 0),
                BorderRadius = 0,
                BorderColor = grayColor

            };
            btnSavePos2.MouseEnter += btnShowPos2_MouseEnter;
            btnSavePos2.MouseLeave += btnShowPos2_MouseLeave;

            btnSavePos2.MouseEnter += btnSavePos2_MouseEnter;
            btnSavePos2.MouseLeave += btnSavePos2_MouseLeave;

            btnSavePos2.MouseClick += btnSavePos2_MouseClick;
            #endregion

            // Button delete
            #region Button Delete Pos 2
            btnDelPos2 = new ActionButton
            {
                Location = new Point(0, 34),
                Size = new Size(80, 34),
                BackColor = bgBlack,
                Image = ResizeImage(Properties.Resources.icon_delete, 18, 18),
                ButtonText = "Delete",
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0),
                TextPadding = new Padding(10, 0, 0, 0),
                BorderRadius = 0,
                BorderColor = grayColor
            };
            btnDelPos2.MouseEnter += btnShowPos2_MouseEnter;
            btnDelPos2.MouseLeave += btnShowPos2_MouseLeave;
            btnDelPos2.MouseEnter += btnDelPos2_MouseEnter;
            btnDelPos2.MouseLeave += btnDelPos2_MouseLeave;

            btnDelPos2.MouseClick += btnDelPos2_MouseClick;

            #endregion

            popupMore2.Controls.Add(btnSavePos2);
            popupMore2.Controls.Add(btnDelPos2);
            #endregion

            // Panel hidden 3
            #region Button more pos 3
            popupMore3 = new Panel
            {
                Size = new Size(82, 70),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Cursor = Cursors.Hand
            };
            this.Controls.Add(popupMore3);

            // Button save ver3
            #region Button Save Pos 3
            btnSavePos3 = new ActionButton
            {
                Size = new Size(80, 34),
                BackColor = bgBlack,
                Image = ResizeImage(Properties.Resources.icon_save, 20, 20),
                ButtonText = "Save",
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0),
                TextPadding = new Padding(10, 0, 0, 0),
                BorderRadius = 0,
                BorderColor = grayColor

            };
            btnSavePos3.MouseEnter += btnShowPos3_MouseEnter;
            btnSavePos3.MouseLeave += btnShowPos3_MouseLeave;

            btnSavePos3.MouseEnter += btnSavePos3_MouseEnter;
            btnSavePos3.MouseLeave += btnSavePos3_MouseLeave;

            btnSavePos3.MouseClick += btnSavePos3_MouseClick;
            #endregion

            // Button delete
            #region Button Delete Pos 3
            btnDelPos3 = new ActionButton
            {
                Location = new Point(0, 34),
                Size = new Size(80, 34),
                BackColor = bgBlack,
                Image = ResizeImage(Properties.Resources.icon_delete, 18, 18),
                ButtonText = "Delete",
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0),
                TextPadding = new Padding(10, 0, 0, 0),
                BorderRadius = 0,
                BorderColor = grayColor
            };
            btnDelPos3.MouseEnter += btnShowPos3_MouseEnter;
            btnDelPos3.MouseLeave += btnShowPos3_MouseLeave;
            btnDelPos3.MouseEnter += btnDelPos3_MouseEnter;
            btnDelPos3.MouseLeave += btnDelPos3_MouseLeave;

            btnDelPos3.MouseClick += btnDelPos3_MouseClick;

            #endregion

            popupMore3.Controls.Add(btnSavePos3);
            popupMore3.Controls.Add(btnDelPos3);
            #endregion

            // Panel hidden 4
            #region Button more pos 4
            popupMore4 = new Panel
            {
                Size = new Size(82, 70),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Cursor = Cursors.Hand
            };
            this.Controls.Add(popupMore4);

            // Button save ver4
            #region Button Save Pos 4
            btnSavePos4 = new ActionButton
            {
                Size = new Size(80, 34),
                BackColor = bgBlack,
                Image = ResizeImage(Properties.Resources.icon_save, 20, 20),
                ButtonText = "Save",
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0),
                TextPadding = new Padding(10, 0, 0, 0),
                BorderRadius = 0,
                BorderColor = grayColor

            };
            btnSavePos4.MouseEnter += btnShowPos4_MouseEnter;
            btnSavePos4.MouseLeave += btnShowPos4_MouseLeave;

            btnSavePos4.MouseEnter += btnSavePos4_MouseEnter;
            btnSavePos4.MouseLeave += btnSavePos4_MouseLeave;

            btnSavePos4.MouseClick += btnSavePos4_MouseClick;
            #endregion

            // Button delete
            #region Button Delete Pos 4
            btnDelPos4 = new ActionButton
            {
                Location = new Point(0, 34),
                Size = new Size(80, 34),
                BackColor = bgBlack,
                Image = ResizeImage(Properties.Resources.icon_delete, 18, 18),
                ButtonText = "Delete",
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0),
                TextPadding = new Padding(10, 0, 0, 0),
                BorderRadius = 0,
                BorderColor = grayColor
            };
            btnDelPos4.MouseEnter += btnShowPos4_MouseEnter;
            btnDelPos4.MouseLeave += btnShowPos4_MouseLeave;
            btnDelPos4.MouseEnter += btnDelPos4_MouseEnter;
            btnDelPos4.MouseLeave += btnDelPos4_MouseLeave;

            btnDelPos4.MouseClick += btnDelPos4_MouseClick;

            #endregion

            popupMore4.Controls.Add(btnSavePos4);
            popupMore4.Controls.Add(btnDelPos4);
            #endregion

            #endregion

            #region KV COM+
            #endregion
            #region Auto run will other app
            //this.Load += MainForm_Load;
            #endregion
        }

        #region Auto run will other app
        /// <summary>
        /// This function will autorun when PC start and hidden run. After that, this function will check an A application. Have some case will happen :
        /// 1. Application A run => this form visiable true
        /// 2. Application A NOT run => this form visiable false
        /// </summary>

        //private void MainForm_Load(object sender, EventArgs e)
        //{
        //    // Start monitoring the target process
        //    monitorThread = new Thread(MonitorTargetProcess);
        //    monitorThread.IsBackground = true;
        //    monitorThread.Start();
        //}

        //private void MonitorTargetProcess()
        //{
        //    while (isMonitoring)
        //    {
        //        Process process = Process.GetProcessesByName("notepad").FirstOrDefault();

        //        if (process != null)
        //        {
        //            this.Invoke((MethodInvoker)delegate
        //            {
        //                this.WindowState = FormWindowState.Normal;
        //                this.ShowInTaskbar = true;
        //            });
        //        }
        //        else
        //        {
        //            this.Invoke((MethodInvoker)delegate
        //            {
        //                this.WindowState = FormWindowState.Minimized;
        //                this.ShowInTaskbar = false;
        //            });
        //        }
        //        Thread.Sleep(300); // Check every 1 second
        //    }

        //}
        //protected override void OnFormClosed(FormClosedEventArgs e)
        //{
        //    // Stop the monitoring thread when the form closes
        //    isMonitoring = false;
        //    base.OnFormClosed(e);
        //}

        #endregion

        /// <summary>
        /// Handle state of progarem to change the UI of active LED state :
        /// If the program is in auto-mode, the active led state will have active color (green); otherwise, it will have normal color (gray)
        /// 1. Fetch data from register 8405 (8405 is register that is on when comming home position)
        /// 2. Change the isAutoRun variable to true when VK comming home position
        /// 3. Color of LED will change follow state home comming or not
        /// </summary>

        /// <summary>
        /// Post data to register DM and write :
        /// 1. Convert data from float value to 16 bit integer
        /// 2. Write data to 2 register like DM22 and DM23
        /// </summary>
        private void WritePosToPLC(string lowerWord, string upperWord, float value)
        {
            try
            {
                // Convert the float value to a 32-bit integer representation
                int intValue = BitConverter.ToInt32(BitConverter.GetBytes(value), 0);

                // Split the 32-bit integer into two 16-bit words
                int lower = intValue & 0xFFFF;       // Lower 16 bits
                int upper = (intValue >> 16) & 0xFFFF; // Upper 16 bits
                                                       // Write the lower word to the lower address
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, lowerWord, lower);

                // Write the upper word to the upper address
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, upperWord, upper);
                // Notify the user of successful write
                MessageBox.Show($"Successfully wrote value.",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Notify the user of an error
                MessageBox.Show($"Error writing to device: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// Post speed data to register DM and write :
        /// 1. Convert data from float value to 16 bit integer
        /// 2. Write data to 2 register like DM22 and DM23
        /// Note: No need for notifacation when data post is completed
        /// </summary>
        private void WriteSpeedToPLC(string lowerWord, string upperWord, float value)
        {
            try
            {
                // Convert the float value to a 32-bit integer representation
                int intValue = BitConverter.ToInt32(BitConverter.GetBytes(value), 0);

                // Split the 32-bit integer into two 16-bit words
                int lower = intValue & 0xFFFF;       // Lower 16 bits
                int upper = (intValue >> 16) & 0xFFFF; // Upper 16 bits
                                                       // Write the lower word to the lower address
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, lowerWord, lower);

                // Write the upper word to the upper address
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, upperWord, upper);
            }
            catch (Exception ex)
            {
                // Notify the user of an error
                MessageBox.Show($"Error writing to device: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void OnBitMR(string bitAddress)
        {
            try
            {
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, bitAddress, 1);
            }
            catch (Exception ex)
            {
                // Notify the user of an error
                //MessageBox.Show($"Error writing to PLC: {bitAddress} {ex.Message}",
                //                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OffBitMR(string bitAddress)
        {
            try
            {
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, bitAddress, 0);
            }
            catch (Exception ex)
            {
                // Notify the user of an error
                //MessageBox.Show($"Error writing to PLC: {bitAddress} {ex.Message}",
                //                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private float ReadDMFromPLC_KV(string lowerWord, string upperWord)
        {
            try
            {
                // Read the lower and upper 16-bit words from the PLC
                int lower = axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, lowerWord);
                int upper = axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, upperWord);

                // Combine the two 16-bit words into a single 32-bit integer (Big-Endian order)
                int intValue = (upper << 16) | (lower & 0xFFFF);

                // Convert the 32-bit integer to a byte array
                byte[] bytes = BitConverter.GetBytes(intValue);

                // Convert the byte array to a float
                float floatValue = BitConverter.ToSingle(bytes, 0);

                return floatValue;
            }
            catch (Exception ex)
            {
                return 0; // Return a default value in case of failure
            }
        }

        private void WriteDMToPLC(string lowerWord, string upperWord, float value)
        {
            try
            {
                // Convert the float value to a 32-bit integer representation
                int intValue = BitConverter.ToInt32(BitConverter.GetBytes(value), 0);

                // Split the 32-bit integer into two 16-bit words
                int lower = intValue & 0xFFFF;       // Lower 16 bits
                int upper = (intValue >> 16) & 0xFFFF; // Upper 16 bits
                                                       // Write the lower word to the lower address
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, lowerWord, lower);

                // Write the upper word to the upper address
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, upperWord, upper);
            }
            catch (Exception ex)
            {
                // Notify the user of an error
                //MessageBox.Show($"Error writing to PLC: {ex.Message}",
                //                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void WriteCMToPLC(string lowerWord, string upperWord, float value)
        {
            try
            {
                // Convert the float value to a 32-bit signed integer.
                // Here we use Math.Round to round the float value; 
                // you could also use a simple cast ((int)value) if you prefer truncation.
                int intValue = (int)Math.Round(value);

                // Split the 32-bit integer into two 16-bit words.
                // The lower 16 bits:
                int lower = intValue & 0xFFFF;
                // The upper 16 bits:
                int upper = (intValue >> 16) & 0xFFFF;

                // Write the lower 16-bit word to the PLC address given by lowerWord.
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, lowerWord.ToString(), lower);
                // Write the upper 16-bit word to the PLC address given by upperWord.
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, (upperWord + 1).ToString(), upper);
            }
            catch (Exception ex)
            {
            }
        }

        private float ReadCMFromPLC_KV(string lowerWord, string upperWord)
        {
            try
            {
                // Read the two 16-bit unsigned words from the PLC.
                // In this example, lowerWord holds the high-order bits,
                // and upperWord holds the low-order bits.
                ushort lower = ushort.Parse(axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, lowerWord).ToString());
                ushort upper = ushort.Parse(axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, upperWord).ToString());

                // Combine the two 16-bit words into a single 32-bit unsigned integer.
                float combined = (upper << 16) | lower;

                // Convert the 32-bit integer's bit pattern to a float.
                float result = BitConverter.ToSingle(BitConverter.GetBytes(combined), 0);

                return result;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        private void WriteMRToPLC(string lowerWord, string upperWord, float value)
        {
            try
            {
                // Convert the float value to a 32-bit signed integer.
                // Here we use Math.Round to round the float value; 
                // you could also use a simple cast ((int)value) if you prefer truncation.
                int intValue = (int)Math.Round(value);

                // Split the 32-bit integer into two 16-bit words.
                // The lower 16 bits:
                int lower = intValue & 0xFFFF;
                // The upper 16 bits:
                int upper = (intValue >> 16) & 0xFFFF;

                // Write the lower 16-bit word to the PLC address given by lowerWord.
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, lowerWord, lower);
                // Write the upper 16-bit word to the PLC address given by upperWord.
                axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, upperWord, upper);
            }
            catch (Exception ex)
            {
                // Notify the user if there's an error writing to the PLC.
                MessageBox.Show($"Error writing to PLC: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelPos4_MouseClick(object sender, MouseEventArgs e)
        {
            inputPos4.Text = "0.00";
            SaveOrDeleteTextBox(3, inputPos4, btnDelPos4, false);
        }

        private void btnDelPos3_MouseClick(object sender, MouseEventArgs e)
        {
            inputPos3.Text = "0.00";
            SaveOrDeleteTextBox(2, inputPos3, btnDelPos3, false);

        }

        private void btnDelPos2_MouseClick(object sender, MouseEventArgs e)
        {
            inputPos2.Text = "0.00";
            SaveOrDeleteTextBox(1, inputPos2, btnDelPos2, false);

        }

        private void btnDelPos1_MouseClick(object sender, MouseEventArgs e)
        {
            inputPos1.Text = "0.00";
            SaveOrDeleteTextBox(0, inputPos1, btnDelPos1, false);

        }

        private void btnSavePos4_MouseClick(object sender, MouseEventArgs e)
        {
            SaveOrDeleteTextBox(3, inputPos4, btnSavePos4, true);
        }

        private void btnSavePos3_MouseClick(object sender, MouseEventArgs e)
        {
            SaveOrDeleteTextBox(2, inputPos3, btnSavePos3, true);

        }

        private void btnSavePos2_MouseClick(object sender, MouseEventArgs e)
        {
            SaveOrDeleteTextBox(1, inputPos2, btnSavePos2, true);

        }

        private void btnSavePos1_MouseClick(object sender, MouseEventArgs e)
        {
            SaveOrDeleteTextBox(0, inputPos1, btnSavePos1, true);

        }
        // Method
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadAllTextBoxes();
            ConnectToPLC();
        }

        private void LoadAllTextBoxes()
        {
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                if (lines.Length >= 4) // Ensure enough lines exist in the file
                {
                    inputPos1.Text = lines[0];
                    inputPos2.Text = lines[1];
                    inputPos3.Text = lines[2];
                    inputPos4.Text = lines[3];
                }
            }

            //inputPos1.Text = Properties.Settings.Default.Pos1;
            //inputPos2.Text = Properties.Settings.Default.Pos2;
            //inputPos3.Text = Properties.Settings.Default.Pos3;
            //inputPos4.Text = Properties.Settings.Default.Pos4;
        }

        private void WriteSetting()
        {
            //Properties.Settings.Default.Pos1 = inputPos1.Text;
            //Properties.Settings.Default.Pos2 = inputPos2.Text;
            //Properties.Settings.Default.Pos3 = inputPos3.Text;
            //Properties.Settings.Default.Pos4 = inputPos4.Text;

            //Properties.Settings.Default.Save();
        }


        private bool IsValidXYZ(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Invalid input format. Please enter values in the format 'z' (e.g., 10).");
                return false;
            }

            string parts = input;

            // Try parsing each value.
            if (!float.TryParse(parts.Trim(), out float z))
                return false;

            //// Specify desired ranges for each axis.
            //float minX = 0, maxX = 100;   // Example: x must be between 0 and 100
            //float minY = -50, maxY = 50;    // Example: y must be between -50 and 50
            ////float minZ = 10, maxZ = 200;   // Example: z must be between 10 and 200

            //if (z < minZ || z > maxZ)
            //{
            //    MessageBox.Show($"z value must be between {minZ} and {maxZ}.");
            //    return false;
            //}

            return true;
        }
        private void SaveOrDeleteTextBox(int index, InputValid textBox, ActionButton button, bool isSave)
        {
            string[] data = { "", "", "", "" };


            // Load existing data if the file exists.
            if (File.Exists(filePath))
            {
                string[] existingData = File.ReadAllLines(filePath);
                for (int i = 0; i < existingData.Length && i < 4; i++)
                {
                    data[i] = existingData[i];
                }
            }

            // Validate and save only if there is text.
            if (isSave)
            {
                //if (!IsValidXYZ(textBox.Text))
                //{
                //    // Validation failed; exit without saving.
                //    return;
                //}

                data[index] = textBox.Text;

                // Try parsing each value.
                if (!float.TryParse(data[index].Trim(), out float z))
                    return;

                WriteCMToPLC(Properties.Settings.Default.TchPosLow, Properties.Settings.Default.TchPosHight, z * pulsesPerRevolution / threadPitch);

                MessageBox.Show($"Data saved for Position {index + 1}!");
            }
            else
            {
                // If textbox is empty, treat it as deletion.
                data[index] = "";
                MessageBox.Show($"Data deleted for Position {index + 1}!");
            }
            File.WriteAllLines(filePath, data);
            //WriteSetting();
        }

        private void PostPosScanToPLC(int index, InputValid textBox, ActionButton button)
        {
            if (!IsValidXYZ(textBox.Text))
            {
                // Validation failed; exit without saving.
                return;
            }
            string parts = textBox.Text;
            // Try parsing each value.
            if (
                !float.TryParse(parts.Trim(), out float z)
                )
                return;
            WriteCMToPLC(Properties.Settings.Default.TchPosLow, Properties.Settings.Default.TchPosHight, z * pulsesPerRevolution / threadPitch);

            OnBitMR("207");
        }


        /// <summary>
        /// Read float type value from PLC and return to string:
        /// 1. Read float type value 16 from PLC
        /// 2. Convert to float type 32 bit 
        /// 3. Return to a string
        /// </summary>
        private float ReadFloatFromPLC(string lowerAddress, string upperAddress)
        {
            try
            {
                int lowerWord = axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, lowerAddress);
                int upperWord = axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, upperAddress);
                return BitConverter.ToSingle(BitConverter.GetBytes((upperWord << 16) | lowerWord), 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Read Data Failed: " + ex.Message, "Error");
                return 0;
            }
        }

        private void ConnectToPLC()
        {
            // Connect to device
            try
            {
                axDBCommManager1.Connect();
                axDBTriggerManager1.Active = true;
                isActive = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Failed: " + ex.Message, "Error",
        MessageBoxButtons.RetryCancel, MessageBoxIcon.Error,
        MessageBoxDefaultButton.Button1);
            }
        }

        // Aplication UI
        #region Function Application UI

        #region Draw coordiante area 

        /// <summary>
        /// Drawing coordianate area:
        /// 1. Read float type value 16 from PLC
        /// 2. Convert to float type 32 bit 
        /// 3. Return to a string
        /// </summary>
        private void coorArea_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; // Declare the draw function
            int width = coorArea.Width; // width of area
            int height = coorArea.Height; // Height of area

            // Set up pens and brushes
            Pen axisPen = new Pen(textColor, 1); // Pen(color, width of line)
            Pen gridPen = new Pen(grayColor, 1);

            // Origin point (center of the panel)
            Point origin = new Point(width / 2 - 1, height / 2 - 1);

            // Draw grid lines and labels
            int step = 15; // size of grid lines
            for (int i = 0; i < Math.Max(width, height); i += step)
            {
                // Vertical grid lines
                if (i < width || i != width / 2)
                {
                    g.DrawLine(gridPen, i, 0, i, height - 4);
                }
                // Horizontal grid lines
                if (i < height || i != height / 2)
                {
                    g.DrawLine(gridPen, 0, i, width - 4, i);
                }
            }
            // Draw axes
            g.DrawLine(axisPen, origin.X, 10, origin.X, height - 10); // Y-axis

            limitHome.Position = new Point(origin.X - 8, origin.Y - (int)(height * 0.45) - 15);
            limitNe.Position = new Point(origin.X - 8, origin.Y + (int)(height * 0.45) - 5);

            // distance move display is 95% of Height 
            int distance = (int)(height * 0.95 - 5);
            // percent of distance move to total lenght
            int percent = (int)(distanceMove / distanceLimtit * 100);
            // Set limit display position value
            if (percent < 1)
            {
                percent = 0;
            }
            else if (percent > 100)
            {
                percent = 100;
            }
            currentPos.Position = new Point(origin.X - 8, percent * distance / 100);
            currentCoor.Location = new Point(origin.X + 10, percent * distance / 100);
        }

        private void BlinkTimer_Tick(object sender, EventArgs e)
        {
            isButtonVisible = !isButtonVisible;
            currentPos.Visible = isButtonVisible;
        }

        #endregion

        #region Resize image of button
        // Just use dont ask
        private Image ResizeImage(Image image, int width, int height)
        {
            Bitmap resizedImage = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(resizedImage))
            {
                g.DrawImage(image, 0, 0, width, height);
            }
            return resizedImage;
        }
        #endregion
        private void CustomSlider1_ValueChanged(object sender, EventArgs e)
        {
            float currentSpeed = ((customSlider1.Value / (float)100 * (maxSpeed - minSpeed)) + minSpeed); // Map to range of speed
            currentSpeedLabel.Text = $" {currentSpeed.ToString("F2")} mm/s"; //Display currentSpeed in the .00(F2) format.
            //WriteSpeedToPLC("10", "11", currentSpeed); // Write speed value in register
            WriteCMToPLC("8818", "8819", currentSpeed);
            WriteCMToPLC((int.Parse(Properties.Settings.Default.TchPosLow) + 4).ToString(), (int.Parse(Properties.Settings.Default.TchPosHight) + 4).ToString(), currentSpeed);
        }

        #region Handle Mouse enter and mouse leave UI
        // Changing background color if mouse enter a button 
        private void HandleMouseEnterButton(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                button.BackColor = accentColor; // Set the color to accentColor or a predefined variable
            }
        }
        // Changing background color if mouse leave a button 
        private void HandleMouseLeaveButton(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                button.BackColor = bgBlack; // Set the color to black or a predefined variable
            }
        }
        #endregion

        #region Hanlde show popup pos 

        // Start timer to wait mouse event
        private void autoModeCard_Paint(object sender, PaintEventArgs e)
        {
            mouseLeaveTimerPos1.Start();
            mouseLeaveTimerPos2.Start();
            mouseLeaveTimerPos3.Start();
            mouseLeaveTimerPos4.Start();

        }


        #region Show Popup pos 1
        /// <summary>
        /// Handle mouse leave timer:
        /// This logical of function is that if current position of mouse not on button save and delete button then popup panel will be hidden
        /// timer stop also
        /// </summary>
        private void MouseLeaveTimerPos1_Tick(object sender, EventArgs e)
        {
            // If the mouse is no longer over either button, hide them
            if (!btnDelPos1.Bounds.Contains(PointToClient(Cursor.Position)) &&
                !btnSavePos1.Bounds.Contains(PointToClient(Cursor.Position)))
            {
                //isPopupShowPos1 = false; // Set to false
                popupMore1.Visible = false; // Hide both buttons
            }
            mouseLeaveTimerPos1.Stop(); // Stop the timer
        }

        /// <summary>
        /// Handle show popup position 1:
        /// This logical of function is that whem mouse move on button more, popup panel will be display
        /// </summary>
        private void btnMorePos1_MouseEnter(object sender, EventArgs e)
        {
            Point buttonLocation = btnMorePos1.PointToScreen(Point.Empty);
            Point panelLocation = this.PointToClient(new Point(buttonLocation.X - popupMore1.Width, buttonLocation.Y));
            popupMore1.Location = panelLocation;
            popupMore1.BringToFront(); // Ensure the popup panel is on top
            popupMore1.Visible = true;
            popupMore1.BackColor = accentColor;
            mouseLeaveTimerPos1.Stop();
        }
        private void btnShowPos1_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveTimerPos1.Start(); // start wait time when mouse leave, to check if mouse moves on save and delete button
        }
        /// <summary>
        /// Handle mouse enter event of save and delete button:
        /// This logical of function is that whem mouse move on button more, popup panel will be display
        /// </summary>
        private void btnShowPos1_MouseEnter(object sender, EventArgs e)
        {
            mouseLeaveTimerPos1.Stop(); // Stop the timer
            popupMore1.Visible = true; // Show both buttons
        }

        private void btnMorePos1_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveTimerPos1.Start(); // Start the timer
        }
        #endregion

        #region Handle Button save pos 1
        private void btnSavePos1_MouseLeave(object sender, EventArgs e)
        {
            btnSavePos1.BorderColor = grayColor;

        }
        private void btnSavePos1_MouseEnter(object sender, EventArgs e)
        {
            btnSavePos1.BorderColor = accentColor;
        }
        #endregion

        #region Handle Button del pos 1
        private void btnDelPos1_MouseLeave(object sender, EventArgs e)
        {
            btnDelPos1.BorderColor = grayColor;
        }

        private void btnDelPos1_MouseEnter(object sender, EventArgs e)
        {
            btnDelPos1.BorderColor = accentColor;
        }

        #endregion
        private void popupMore1_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveTimerPos1.Start();
            popupMore1.BackColor = bgBlack;
        }
        private void popupMore1_MouseEnter(object sender, EventArgs e)
        {
        }

        // Handle pop up pos 2
        #region Show Popup pos 2
        private void MouseLeaveTimerPos2_Tick(object sender, EventArgs e)
        {
            // If the mouse is no longer over either button, hide them
            if (!btnDelPos2.Bounds.Contains(PointToClient(Cursor.Position)) &&
                !btnSavePos2.Bounds.Contains(PointToClient(Cursor.Position)))
            {
                HideButtonPos2(); // Hide both buttons
            }
            mouseLeaveTimerPos2.Stop(); // Stop the timer
        }
        private void HideButtonPos2()
        {
            popupMore2.Visible = false;
        }
        private void btnMorePos2_MouseEnter(object sender, EventArgs e)
        {
            Point buttonLocation = btnMorePos2.PointToScreen(Point.Empty);
            Point panelLocation = this.PointToClient(new Point(buttonLocation.X - popupMore2.Width, buttonLocation.Y));
            popupMore2.Location = panelLocation;
            popupMore2.BringToFront(); // Ensure the popup panel is on top
                                       //popupMore1.Visible = false;
            popupMore2.Visible = true;
            mouseLeaveTimerPos2.Stop();
            popupMore2.BackColor = accentColor;

            //popupMore3.Visible = false;
            //popupMore4.Visible = false;

        }
        private void btnShowPos2_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveTimerPos2.Start();
            popupMore2.BackColor = accentColor;

        }
        private void btnShowPos2_MouseEnter(object sender, EventArgs e)
        {
            mouseLeaveTimerPos2.Stop(); // Stop the timer
            ShowButtonsPos2(); // Show both buttons

        }
        private void ShowButtonsPos2()
        {
            popupMore2.Visible = true;
            popupMore1.Visible = false;
        }
        private void btnMorePos2_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveTimerPos2.Start();
            popupMore2.BackColor = accentColor;

        }
        #endregion

        #region Handle Button save pos 2
        private void btnSavePos2_MouseLeave(object sender, EventArgs e)
        {
            popupMore2.BackColor = bgBlack;


        }
        private void btnSavePos2_MouseEnter(object sender, EventArgs e)
        {
            btnSavePos2.BorderColor = accentColor;
        }
        #endregion

        #region Handle Button del pos 2
        private void btnDelPos2_MouseLeave(object sender, EventArgs e)
        {
            btnDelPos2.BorderColor = grayColor;
        }

        private void btnDelPos2_MouseEnter(object sender, EventArgs e)
        {
            btnDelPos2.BorderColor = accentColor;
        }

        #endregion

        // Handle pop up pos 3
        #region Show Popup pos 3
        private void MouseLeaveTimerPos3_Tick(object sender, EventArgs e)
        {
            // If the mouse is no longer over either button, hide them
            if (!btnDelPos3.Bounds.Contains(PointToClient(Cursor.Position)) &&
                !btnSavePos3.Bounds.Contains(PointToClient(Cursor.Position)))
            {
                HideButtonPos3(); // Hide both buttons
            }
            mouseLeaveTimerPos3.Stop(); // Stop the timer
        }
        private void HideButtonPos3()
        {
            popupMore3.Visible = false;
        }
        private void btnMorePos3_MouseEnter(object sender, EventArgs e)
        {
            Point buttonLocation = btnMorePos3.PointToScreen(Point.Empty);
            Point panelLocation = this.PointToClient(new Point(buttonLocation.X - popupMore3.Width, buttonLocation.Y));
            popupMore3.Location = panelLocation;
            popupMore3.BringToFront(); // Ensure the popup panel is on top
                                       //popupMore1.Visible = false;
                                       //popupMore2.Visible = false;
            popupMore3.Visible = true;
            mouseLeaveTimerPos3.Stop();
            //popupMore4.Visible = false;

        }
        private void btnShowPos3_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveTimerPos3.Start();
        }

        private void btnShowPos3_MouseEnter(object sender, EventArgs e)
        {
            mouseLeaveTimerPos3.Stop(); // Stop the timer
            ShowButtonsPos3(); // Show both buttons
        }
        private void ShowButtonsPos3()
        {
            popupMore3.Visible = true;
            popupMore1.Visible = false;
        }
        private void btnMorePos3_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveTimerPos3.Stop();
        }
        #endregion

        #region Handle Button save pos 3
        private void btnSavePos3_MouseLeave(object sender, EventArgs e)
        {
            btnSavePos3.BorderColor = grayColor;

        }
        private void btnSavePos3_MouseEnter(object sender, EventArgs e)
        {
            btnSavePos3.BorderColor = accentColor;
        }
        #endregion

        #region Handle Button del pos 3
        private void btnDelPos3_MouseLeave(object sender, EventArgs e)
        {
            btnDelPos3.BorderColor = grayColor;
        }

        private void btnDelPos3_MouseEnter(object sender, EventArgs e)
        {
            btnDelPos3.BorderColor = accentColor;
        }

        #endregion

        // Handle pop up pos 4
        #region Show Popup pos 4
        private void MouseLeaveTimerPos4_Tick(object sender, EventArgs e)
        {
            // If the mouse is no longer over either button, hide them
            if (!btnDelPos4.Bounds.Contains(PointToClient(Cursor.Position)) &&
                !btnSavePos4.Bounds.Contains(PointToClient(Cursor.Position)))
            {
                HideButtonPos4(); // Hide both buttons
            }
            mouseLeaveTimerPos4.Stop(); // Stop the timer
        }
        private void HideButtonPos4()
        {
            popupMore4.Visible = false;
        }
        private void btnMorePos4_MouseEnter(object sender, EventArgs e)
        {
            Point buttonLocation = btnMorePos4.PointToScreen(Point.Empty);
            Point panelLocation = this.PointToClient(new Point(buttonLocation.X - popupMore4.Width, buttonLocation.Y));
            popupMore4.Location = panelLocation;
            popupMore4.BringToFront(); // Ensure the popup panel is on top
                                       //popupMore1.Visible = false;
                                       //popupMore2.Visible = false;
                                       //popupMore3.Visible = false;
            popupMore4.Visible = true;
            mouseLeaveTimerPos4.Stop();

        }
        private void btnShowPos4_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveTimerPos4.Start();
        }

        private void btnShowPos4_MouseEnter(object sender, EventArgs e)
        {
            mouseLeaveTimerPos4.Stop(); // Stop the timer
            ShowButtonsPos4(); // Show both buttons
        }
        private void ShowButtonsPos4()
        {
            popupMore4.Visible = true;
            popupMore1.Visible = false;
        }
        private void btnMorePos4_MouseLeave(object sender, EventArgs e)
        {
            mouseLeaveTimerPos4.Start();
        }
        #endregion

        #region Handle Button save pos 4
        private void btnSavePos4_MouseLeave(object sender, EventArgs e)
        {
            btnSavePos4.BorderColor = grayColor;

        }
        private void btnSavePos4_MouseEnter(object sender, EventArgs e)
        {
            btnSavePos4.BorderColor = accentColor;
        }
        #endregion

        #region Handle Button del pos 4
        private void btnDelPos4_MouseLeave(object sender, EventArgs e)
        {
            btnDelPos4.BorderColor = grayColor;
        }

        private void btnDelPos4_MouseEnter(object sender, EventArgs e)
        {
            btnDelPos4.BorderColor = accentColor;
        }

        #endregion
        #endregion

        #endregion

        #region Jog control Z
        // Control run clockwise direction


        #region Button Up High
        private void btnUpHigh_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(Properties.Settings.Default.UpHight);
        }
        private void btnUpHigh_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(Properties.Settings.Default.UpHight);
        }

        #endregion

        #region Button Up
        private void btnUp_MouseClick(object sender, MouseEventArgs e)
        {
        }
        private void btnUp_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(Properties.Settings.Default.Up);
        }
        private void btnUp_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(Properties.Settings.Default.Up);
        }

        #endregion

        // Control run Home

        #region Button Home
        private void btnHome_Click(object sender, EventArgs e)
        {
        }

        private void btnHome_MouseDown(object sender, MouseEventArgs e)
        {
            //if (isAutoRun)
            //    OnBitMR(Properties.Settings.Default.Stop);
            //else
            //    OnBitMR(Properties.Settings.Default.Origin);
            OnBitMR(Properties.Settings.Default.Origin);


        }
        private void btnHome_MouseUp(object sender, MouseEventArgs e)
        {
            
                OffBitMR(Properties.Settings.Default.Stop);
                OffBitMR(Properties.Settings.Default.Origin);
        }
        #endregion

        // Control run counter clockwise direction
        #region Button Down
        private void btnDown_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(Properties.Settings.Default.Down);
        }
        private void btnDown_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(Properties.Settings.Default.Down);
        }
        #endregion

        #region Button Down High
        private void btnDownHigh_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(Properties.Settings.Default.DownHight);
        }

        private void btnDownHigh_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(Properties.Settings.Default.DownHight);
        }
        #endregion
        #endregion

        #region Auto Run
        private void btnRunPos_MouseDown(object sender, MouseEventArgs e)
        {
            if (sender == btnRunPos1)
            {
                PostPosScanToPLC(0, inputPos1, btnRunPos1);
            }
            else if (sender == btnRunPos2)
            {
                PostPosScanToPLC(1, inputPos2, btnRunPos2);
            }
            else if (sender == btnRunPos3)
            {
                PostPosScanToPLC(2, inputPos3, btnRunPos3);
            }
            else if (sender == btnRunPos4)
            {
                PostPosScanToPLC(3, inputPos4, btnRunPos4);
            }
        }
        private void btnRunPos_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR("207");
        }

        #endregion

        #region Read Data
        private void axDBDeviceManager1_BeforeRead(object sender, EventArgs e)
        {
            try
            {
                label1.Text = axDBDeviceManager1.Devices[1].ValueRead.ToString();

                // Print current coordinate
                // Data get from CM8830 memory is word type
                
                ushort CM8830 = ushort.Parse(axDBDeviceManager1.Devices[2].ValueRead.ToString());
                ushort CM8831 = ushort.Parse(axDBDeviceManager1.Devices[3].ValueRead.ToString());

                // Convert the 32-bit integer's bit pattern to a float.
                //float result = BitConverter.ToSingle(BitConverter.GetBytes(combined), 0);


                //Combining Two 16-bit Integers
                float combined2 = (CM8831 << 16) | CM8830;
                string currentCoordinate = (combined2 / (pulsesPerRevolution / threadPitch)).ToString("F2");

                currentCoor.Text = $" {currentCoordinate} mm";
                //currentCoor.Text = $" {ReadCMFromPLC_KV("8830", "8831") / (pulsesPerRevolution / threadPitch)} mm";

                //AutoFillData(currentCoordinate);
                distanceMove = (combined2 / -(pulsesPerRevolution / threadPitch));
            }
            catch (Exception)
            {

                MessageBox.Show("Read Data Failed", "Error");
            }


        }

        private void currentCoor_Click(object sender, EventArgs e)
        {
            string input = currentCoor.Text.Replace("mm", "").Trim();

            // Validate the input using your existing IsValidXYZ function.
            if (!IsValidXYZ(input))
            {
                // If invalid, show the error message (IsValidXYZ already displays one)
                return;
            }

            // Attempt to parse the string to an integer
            if (int.TryParse(input, out int intValue))
            {
                // If parsing is successful, multiply by -1
                int multipliedValue = intValue * -1;

                // Now you can use the 'multipliedValue' as an integer
                Clipboard.SetText(multipliedValue.ToString()); // Convert back to string for clipboard
                MessageBox.Show("Copy successful");
            }
            else
            {
                // If parsing fails (input is not a valid integer), show an error message
                MessageBox.Show("Error: Input is not a valid integer.");
                return;
            }
        }

        private void btnAutoRun_Click(object sender, EventArgs e)
        {

        }

        private void btnAutoRun_MouseDown(object sender, MouseEventArgs e)
        {
            //OnBitMR("114");
        }

        private void label1_TextChanged(object sender, EventArgs e)
        {
            isAutoRun = !isAutoRun;
        }

        private void btnAutoRun_MouseUp(object sender, MouseEventArgs e)
        {
            //OffBitMR("114");
        }
        private LoginPage loginPage;
        private void clearAllLabel_Click(object sender, EventArgs e)
        {
            if (loginPage == null || loginPage.IsDisposed)
            {
                loginPage = new LoginPage();
                loginPage.FormClosed += (s, args) => loginPage = null; // Reset on close
                loginPage.Show();
            }
            else
            {
                loginPage.Focus(); // Bring existing form to front
            }

        }




        #endregion

        private bool isDragging = false;
        private Point startPoint;

        private void RbScannerChange(object sender, EventArgs e)
        {
            if (RbSWIR.Checked)
            {
                OnBitMR(Properties.Settings.Default.SWIR);
                OffBitMR(Properties.Settings.Default.VKX);
            }
            else
            {
                OnBitMR(Properties.Settings.Default.VKX);
                OffBitMR(Properties.Settings.Default.SWIR);
            }
        }

        private void Form_MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
            startPoint = new Point(e.X, e.Y);
        }

        private void Form_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point newPoint = PointToScreen(new Point(e.X, e.Y));
                this.Location = new Point(newPoint.X - startPoint.X, newPoint.Y - startPoint.Y);
            }
        }

        private void Form_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }


    }
}
