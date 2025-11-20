using NKcontrols;
using System;
using System.IO;
using System.Windows.Forms;
using ScottPlot.WinForms;
using System.Collections.Generic;
using ScottPlot;
using System.Drawing;
using ScottPlot.Plottables;
using System.Xml.Linq;
using System.Linq;

// Configure log4net using the .config file
[assembly: log4net.Config.XmlConfigurator(Watch = true)]
// This will cause log4net to look for a configuration file
// called ConsoleApp.exe.config in the application base
// directory (i.e. the directory containing ConsoleApp.exe)

namespace NKcontrols
{

    public partial class MainForm : Form
    {
        private List<double> posXData = new List<double>();
        private List<double> posYData = new List<double>();
        private Scatter scatterPlot;
        private const int maxPoints = 1000;
        private bool isSelecting = false;
       
        private Panel overlayPanel;
        private System.Drawing.Rectangle selectionRectPlottable;
        private ScottPlot.Plottables.Rectangle selectionRectangle;
        private ScottPlot.Plottables.Rectangle selectionRect;
        private System.Windows.Forms.Label overlayLabel;
        private NumericUpDown numericUpDownStep;
        private ScottPlot.Plottables.Marker robotMarker;
        private Coordinates selectionStart;
        private Coordinates selectionEnd;









        // Create a logger for use in this class
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        readonly HardwareProtocolClient itf;

        readonly double[] jogValues = new double[9];     // 6 for the robot arm, 3 for the gripper - joint or cartesian [-100..100] 

        /// <summary>
        /// Constructor
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            ConfigureLayout();

            

            ApplyTheme(this);

            formsPlot1.Plot.Clear();
            scatterPlot = formsPlot1.Plot.Add.Scatter(new double[] { }, new double[] { });
            formsPlot1.Refresh();
            formsPlot1.MouseDown += FormsPlot1_MouseDown;
            formsPlot1.MouseMove += FormsPlot1_MouseMove;
            formsPlot1.MouseUp += FormsPlot1_MouseUp;

            // Initialize robot marker
            // Initialize robot marker
            // Initialize robot marker
            robotMarker = formsPlot1.Plot.Add.Marker(0, 0, MarkerShape.FilledCircle, 10, Colors.Red);
            robotMarker = formsPlot1.Plot.Add.Marker(0, 0, MarkerShape.FilledCircle, 10, Colors.Red);
            formsPlot1.Plot.Axes.SetLimits(0, 500, 0, 500); // Set fixed axis range from 0 to 500
            
            formsPlot1.UserInputProcessor.Disable();

            // Configure axis labels
            formsPlot1.Plot.XLabel("X Axis");
            formsPlot1.Plot.YLabel("Y Axis");

            // Configure grid lines
            formsPlot1.Plot.Grid.MajorLineColor = ScottPlot.Color.FromHex("#808080"); // Gray grid lines
            formsPlot1.Plot.Grid.MajorLineWidth = 1;
            formsPlot1.Plot.Grid.MinorLineColor = ScottPlot.Color.FromHex("#C0C0C0"); // Lighter gray for minor grid
            formsPlot1.Plot.Grid.MinorLineWidth = 1;

            // Configure tick marks
            formsPlot1.Plot.Axes.Bottom.MajorTickStyle.Length = 5;
            formsPlot1.Plot.Axes.Bottom.MajorTickStyle.Width = 1;
            formsPlot1.Plot.Axes.Bottom.MinorTickStyle.Length = 3;
            formsPlot1.Plot.Axes.Bottom.MinorTickStyle.Width = 1;
            formsPlot1.Plot.Axes.Left.MajorTickStyle.Length = 5;
            formsPlot1.Plot.Axes.Left.MajorTickStyle.Width = 1;
            formsPlot1.Plot.Axes.Left.MinorTickStyle.Length = 3;
            formsPlot1.Plot.Axes.Left.MinorTickStyle.Width = 1;



            formsPlot1.Refresh();

            formsPlot1.Refresh();

            formsPlot1.Refresh();

           







            this.Icon = new Icon("1631388142127.ico");

            // Subscribe to the Resize event
            


            System.Globalization.CultureInfo culInf = new System.Globalization.CultureInfo("en-US");
            Application.CurrentCulture = culInf;

            buttonJogXPlus.Text = "A1+"; buttonJogXMinus.Text = "A1-";
            buttonJogYPlus.Text = "A2+"; buttonJogYMinus.Text = "A2-";
            buttonJogZPlus.Text = "A3+"; buttonJogZMinus.Text = "A3-";
            buttonJogAMinus.Text = "A4+"; buttonJogAPlus.Text = "A4-";
            buttonJogBPlus.Text = "A5+"; buttonJogBMinus.Text = "A5-";
            buttonJogCPlus.Text = "A6+"; buttonJogCMinus.Text = "A6-";
           

            timer1.Interval = 100;
            timer1.Enabled = true;
            log.Info("NKcontrolsApp CRI test client");


            formsPlot1.Plot.Clear();
            scatterPlot = formsPlot1.Plot.Add.Scatter(new double[] { }, new double[] { });
            formsPlot1.Refresh();



            itf = new HardwareProtocolClient();



        }

        /// <summary>
        /// UI update timer method
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer1_Tick(object sender, EventArgs e)
        {



            if (itf.flagConnected)
            {
                labelConnectionStatus.Text = "Connected";
            }
            else
            {
                labelConnectionStatus.Text = "Not connected";
            }

            // Create joints position text
            string jointsString = "Joints SetPoint:";
            string jointsCurrentString = "Joints Current:";
            for (int i = 0; i < 7; i++)
            {
                jointsString += System.Environment.NewLine;
                jointsString += itf.posJointsSetPoint[i].ToString("0.0");
                jointsCurrentString += System.Environment.NewLine;
                jointsCurrentString += itf.posJointsCurrent[i].ToString("0.0");
            }
            labelPositionJoints.Text = jointsString;
            labelPositionJointsCurrent.Text = jointsCurrentString;

            // Create cart position text
            string posString = "Position Cart:";
            for (int i = 0; i < 6; i++)
            {
                posString += System.Environment.NewLine;
                posString += itf.posCartesian[i].ToString("0.0");
            }
            labelPositionCart.Text = posString;

            // Create other info text
            string overrideString = "Override: " + itf.overrideValue.ToString("0.0");
            string currentAllString = "CurrentAll [mA]: " + itf.currentAll.ToString();
            string SupplyVoltageString = "Supply [mV]: " + itf.supplyVoltage.ToString();
            string EStopString = "EStop: " + itf.emergencyStopStatus.ToString();
            string CntString = "Cnt: " + itf.statusCnt.ToString();

            // Show the error states, in combination and every single error code
            labelCnt.Text = CntString;
            labelEStop.Text = EStopString;

            labelOverride.Text = overrideString;
            labelErrorStatus.Text = itf.errorString;
            labelError123.Text = "123: " + itf.errorCodes[0] + " " + itf.errorCodes[1] + " " + itf.errorCodes[2];
            labelError456.Text = "456: " + itf.errorCodes[3] + " " + itf.errorCodes[4] + " " + itf.errorCodes[5];
            labelError789.Text = "789: " + itf.errorCodes[6] + " " + itf.errorCodes[7] + " " + itf.errorCodes[8];

            // updates the log message box at the bottom
            try
            {
                if (ListViewAppender.instance != null)
                {
                    while (ListViewAppender.instance.nrNewMessages > 0)
                    {
                        textBoxLogMessages.AppendText(ListViewAppender.instance.GetMessage());
                        textBoxLogMessages.AppendText("\r\n");
                    }
                }
            }
            catch (Exception)
            {
                ;
            }
            double currentX = itf.posCartesian[0];
            double currentY = itf.posCartesian[1];

            // Add the new data points to the lists
            posXData.Add(currentX);
            posYData.Add(currentY);

            // Trim the lists if they exceed maxPoints
            if (posXData.Count > maxPoints)
            {
                int removeCount = posXData.Count - maxPoints;
                posXData.RemoveRange(0, removeCount);
                posYData.RemoveRange(0, removeCount);
            }

            // Remove the previous scatter plot if it exists
            if (scatterPlot != null)
                formsPlot1.Plot.Remove(scatterPlot);

            // Create a new scatter plot with the updated (trimmed) data
            scatterPlot = formsPlot1.Plot.Add.Scatter(posXData.ToArray(), posYData.ToArray());

            // Refresh the plot to display the new data
            formsPlot1.Refresh();

        }

        public class ButtonOriginalData { public Size OriginalSize { get; set; } 
        public Point OriginalLocation { get; set; } 
        public System.Drawing.Color OriginalBackColor { get; set; } }

        private void ApplyTheme(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button btn)
                { // Set professional colors using a light blue & green scheme.
                  btn.BackColor = System.Drawing.Color.LimeGreen; // or use a professional green like ForestGreen
                  btn.ForeColor = System.Drawing.Color.White; 
                  btn.FlatStyle = FlatStyle.Flat; 
                  btn.Font = new Font("Segoe UI", 9, System.Drawing.FontStyle.Regular);

                    
        // Save original properties for animation purposes.
        btn.Tag = new ButtonOriginalData
        {
            OriginalSize = btn.Size,
            OriginalLocation = btn.Location,
            OriginalBackColor = btn.BackColor
        };

                    // Attach hover events for visual feedback.
                    btn.MouseEnter += Button_MouseEnter;
                    btn.MouseLeave += Button_MouseLeave;
                }
                else if (c is TextBox txt)
                {
                    txt.BackColor = System.Drawing.Color.White;
                    txt.ForeColor = System.Drawing.Color.Black;
                    txt.Font = new Font("Segoe UI", 9, System.Drawing.FontStyle.Regular);
                }
                else if (c is System.Windows.Forms.Label lbl)
                {
                    lbl.BackColor = System.Drawing.Color.LightSkyBlue;
                    lbl.ForeColor = System.Drawing.Color.Black;
                    lbl.Font = new Font("Segoe UI", 9, System.Drawing.FontStyle.Regular);
                }
                else if (c is Panel || c is GroupBox)
                {
                    c.BackColor = System.Drawing.Color.LightSkyBlue;
                    c.ForeColor = System.Drawing.Color.Black;
                }

                // Recursively apply the theme to child controls.
                if (c.Controls.Count > 0)
                {
                    ApplyTheme(c);
                }
            }
        }

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is ButtonOriginalData originalData)
            { // Change button color on hover (using a darker tone).
             btn.BackColor = ControlPaint.Dark(originalData.OriginalBackColor);

                
            // Slightly enlarge the button (e.g., 5% larger).
    int newWidth = (int)(originalData.OriginalSize.Width * 1.05);
                int newHeight = (int)(originalData.OriginalSize.Height * 1.05);
                btn.Size = new Size(newWidth, newHeight);

                // Adjust the location so the enlargement is centered.
                int deltaWidth = newWidth - originalData.OriginalSize.Width;
                int deltaHeight = newHeight - originalData.OriginalSize.Height;
                btn.Location = new Point(originalData.OriginalLocation.X - deltaWidth / 2,
                                         originalData.OriginalLocation.Y - deltaHeight / 2);
            }
        }
        private void Button_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is ButtonOriginalData originalData)
            { // Revert the button to its original properties.
              btn.BackColor = originalData.OriginalBackColor; 
              btn.Size = originalData.OriginalSize; 
              btn.Location = originalData.OriginalLocation; } }

                // // Helper method: Smooth slide transition for a control (like a panel). 
                // This method gradually moves the control from its current location to a target location.
        private void SlideControl(Control control, Point targetLocation, int duration = 300) 
        {
            // duration in milliseconds; update every 10 ms
            Timer timer = new Timer(); 
            Point startLocation = control.Location; 
            int steps = duration / 10; 
            int currentStep = 0;

                
                timer.Interval = 10;
                timer.Tick += (s, e) =>
                {
                    currentStep++;
                    float progress = (float)currentStep / steps;
                    int newX = startLocation.X + (int)((targetLocation.X - startLocation.X) * progress);
                    int newY = startLocation.Y + (int)((targetLocation.Y - startLocation.Y) * progress);
                    control.Location = new Point(newX, newY);
                    if (currentStep >= steps)
                    {
                        timer.Stop();
                        timer.Dispose();
                    }
                };
                timer.Start();
        }

// // Optional helper:

        //Fade-in effect for a Form (since controls generally don’t support opacity).
        private void FadeInForm(Form form, int duration = 300) 
        { 
            form.Opacity = 0; 
            Timer timer = new Timer(); 
            int steps = duration / 10; 
            int currentStep = 0; 
            timer.Interval = 10; 
            timer.Tick += (s, e) => 
            { 
                currentStep++; 
                form.Opacity = (double)currentStep / steps; 
                if (currentStep >= steps) 
                { timer.Stop(); timer.Dispose(); 
                } 
            }; 
            timer.Start(); }
        private void ConfigureLayout()
        {
            // --- Create Panels ---
            // Create a left panel for your group boxes
            Panel panelLeft = new Panel();
            panelLeft.AutoScroll = true;
            panelLeft.Name = "panelLeft";
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Width = 340; // Set an appropriate width for your controls
            
            // Create a bottom panel for your log TextBox
            Panel panelBottom = new Panel();
            panelBottom.AutoScroll = true;
            panelBottom.Name = "panelBottom";
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Height = 100; // Set an appropriate height for log display

            // Create a right panel to occupy the rest of the space
            Panel panelRight = new Panel();
            panelRight.AutoScroll = true;
            panelRight.Name = "panelRight";
            panelRight.Dock = DockStyle.Fill;

            // --- Add Panels to the Form ---
            // The order of addition can affect docking. Add the Fill panel first.
            this.Controls.Add(panelRight);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelLeft);

            // --- Reassign Existing Controls to New Panels ---
            // Move groupBox1 and groupBox2 into panelLeft
            panelLeft.Controls.Add(groupBox1);
            panelLeft.Controls.Add(groupBox2);
            // Option 1: Dock them to the top so they stack vertically
            groupBox1.Dock = DockStyle.Top;
            groupBox2.Dock = DockStyle.Top;
            // Option 2: If you prefer specific spacing, you can set their Location manually:
            // groupBox1.Location = new Point(10, 10);
            // groupBox2.Location = new Point(10, groupBox1.Bottom + 10);

            // Move textBoxLogMessages into panelBottom and let it fill that panel
            panelBottom.Controls.Add(textBoxLogMessages);
            textBoxLogMessages.Dock = DockStyle.Fill;

            // Move tabControl1 into panelRight and set it to fill the area
            panelRight.Controls.Add(tabControl1);
            tabControl1.Dock = DockStyle.Fill;

            // If formsPlot1 is inside one of the tab pages, ensure it is docked:
            // formsPlot1.Dock = DockStyle.Fill;
        }









        /// <summary>
        /// Established the CRI interface connection to the CRI server
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonItfConnect_Click(object sender, EventArgs e)
        {
            itf.IPAddress = textBoxIPAddress.Text;
            itf.Port = (int)textBoxPort.Value;
            if (!itf.GetConnectionStatus())
            {
                itf.Connect();
                log.Info("Interface: Connecting...");
            }
            else
            {
                log.Info("Interface: already connected");
            }
        }


        //******************** REGION JOG **********************
        #region jog

        /// <summary>
        /// Handles the jog X+ button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogXPlus_Click(object sender, EventArgs e)
        {
            jogValues[0] = Math.Min(jogValues[0] + 10.0, 100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog X- button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogXMinus_Click(object sender, EventArgs e)
        {
            jogValues[0] = Math.Max(jogValues[0] - 10.0, -100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog Y+ button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogYPlus_Click(object sender, EventArgs e)
        {
            jogValues[1] = Math.Min(jogValues[1] + 10.0, 100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog Y- button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogYMinus_Click(object sender, EventArgs e)
        {
            jogValues[1] = Math.Max(jogValues[1] - 10.0, -100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog Z+ button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogZPlus_Click(object sender, EventArgs e)
        {
            jogValues[2] = Math.Min(jogValues[2] + 10.0, 100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog Z- button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogZMinus_Click(object sender, EventArgs e)
        {
            jogValues[2] = Math.Max(jogValues[2] - 10.0, -100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog A- button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogAMinus_Click(object sender, EventArgs e)
        {
            jogValues[3] = Math.Max(jogValues[3] - 10.0, -100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog A+ button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogAPlus_Click(object sender, EventArgs e)
        {
            jogValues[3] = Math.Min(jogValues[3] + 10.0, 100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog B- button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogBMinus_Click(object sender, EventArgs e)
        {
            jogValues[4] = Math.Max(jogValues[4] - 10.0, -100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog B+ button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogBPlus_Click(object sender, EventArgs e)
        {
            jogValues[4] = Math.Min(jogValues[4] + 10.0, 100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog C- button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogCMinus_Click(object sender, EventArgs e)
        {
            jogValues[5] = Math.Max(jogValues[5] - 10.0, -100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog C+ button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogCPlus_Click(object sender, EventArgs e)
        {
            jogValues[5] = Math.Min(jogValues[5] + 10.0, 100.0);
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog stop button (sets all jog values to 0)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogStop_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 9; i++)
                jogValues[i] = 0.0;
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog velocity override - button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogOverrideMinus_Click(object sender, EventArgs e)
        {
            double ovr = itf.overrideValue;
            ovr = Math.Max(ovr - 10.0, 0.0);
            itf.SetOverride(ovr);
        }

        /// <summary>
        /// Handles the jog velocity override + button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonJogOverridePlus_Click(object sender, EventArgs e)
        {
            double ovr = itf.overrideValue;
            ovr = Math.Min(ovr + 10.0, 100.0);
            itf.SetOverride(ovr);
        }

        /// <summary>
        /// Handles the jog gripper open button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonGripperOpen_Click(object sender, EventArgs e)
        {
            jogValues[6] = 100.0;
            itf.SetJogValues(jogValues);
        }

        /// <summary>
        /// Handles the jog gripper close button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonGripperClose_Click(object sender, EventArgs e)
        {
            jogValues[6] = -100.0;
            itf.SetJogValues(jogValues);
        }

        #endregion

        /// <summary>
        /// Handles the move relative send button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonMoveRelativeSend_Click(object sender, EventArgs e)
        {
            double x = double.Parse(textBoxMoveRelativeX.Text);
            double y = double.Parse(textBoxMoveRelativeY.Text);
            double a = double.Parse(textBoxMoveRelativeA.Text);
            double vel = double.Parse(textBoxMoveRelVel.Text);

            itf.SendAddRelativeLin(x, y, a, vel);
        }

        /// <summary>
        /// Handles the move joint send button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonMoveJointSend_Click(object sender, EventArgs e)
        {
            double[] j = new double[6];
            j[0] = double.Parse(textBoxMoveJoint1.Text);            // for later applications checking the user input makes sense
            j[1] = double.Parse(textBoxMoveJoint2.Text);
            j[2] = double.Parse(textBoxMoveJoint3.Text);
            j[3] = double.Parse(textBoxMoveJoint4.Text);
            j[4] = double.Parse(textBoxMoveJoint5.Text);
            j[5] = double.Parse(textBoxMoveJoint6.Text);

            double vel = double.Parse(textBoxMoveJointVel.Text);

            itf.SendAddJoint(j, vel);
        }


        /// <summary>
        /// Get the text of the button and send the according command to the CRI server
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSendCmd(object sender, EventArgs e)
        {
            if (!itf.GetConnectionStatus())
            {
                log.Error("Send Command: Cannot send while not connected!");
                return;
            }

            string buttonText = ((System.Windows.Forms.ButtonBase)sender).Text;
            string cmdText = "none";
            switch (buttonText)
            {
                case "Connect": cmdText = "CMD Connect"; break;
                case "Disconnect": cmdText = "CMD Disconnect"; break;
                case "Zero Joints": cmdText = "CMD SetJointsToZero"; break;
                case "Reset": cmdText = "CMD Reset"; break;
                case "Enable": cmdText = "CMD Enable"; break;
                case "Disable": cmdText = "CMD Disable"; break;
                case "Set Joints to Zero": cmdText = "CMD SetJointsToZero"; break;
                case "Reference J1": cmdText = "CMD ReferenceSingleJoint 0"; break;
                case "Reference All Joints": cmdText = "CMD ReferenceAllJoints "; break;

                case "Start": cmdText = "CMD StartProgram"; break;
                case "Stop": cmdText = "CMD StopProgram"; break;
                case "Pause": cmdText = "CMD PauseProgram"; break;
                case "Delete Prog": cmdText = "CMD DeleteProgram"; break;

                case "Open Grp": cmdText = "PROG 55 GRIPPER 100.0 0.0 0.0"; break;
                case "Close Grp": cmdText = "PROG 66 GRIPPER 0.0 0.0 0.0"; break;
                case "Wait 1s": cmdText = "PROG 77 WAIT 1000"; break;
                case "DOut21 true": cmdText = "PROG 88 DOUT 20 true"; break;
                case "DOut21 false": cmdText = "PROG 88 DOUT 20 false"; break;

                case "Shutdown RobotControl": cmdText = "SYSTEM Shutdown 99"; break;

            }
            itf.SendCommand(cmdText);
        }

        /// <summary>
        /// Handles the load program button (to load a program on the robot control)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonLoadProg_Click(object sender, EventArgs e)
        {
            if (!itf.GetConnectionStatus()) 
            { 
                log.Error("Send Command: Cannot send while not connected!"); 
                return; 
            }      
            // Get the filename from the combobox exactly as in the working example.   
            string programFile = comboBoxProgramSelect.SelectedItem.ToString().Trim();      
            // Build the command exactly as the working example does—with one space after the command token.   
            string cmdText = "CMD LoadProgram " + programFile;      
            // Send the command without any appended newline.   
            itf.SendCommand(cmdText);   
            log.Info("Loading program: " + programFile);


        }
        /// <summary>
        /// Handles the send program button (to transmit a program to the robot control)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonCmdSendProgram_Click(object sender, EventArgs e) 
        { 
            if (comboBoxProgramSelect.SelectedItem == null) 
            {
                MessageBox.Show("Please select a program file."); 
                return; 
            }
            string progName = comboBoxProgramSelect.SelectedItem.ToString().Trim(); 
            StreamReader sr = new StreamReader(progName); 
            int nrOfLines = 0; 
            while (!sr.EndOfStream)
            { 
                sr.ReadLine(); 
                nrOfLines++; 
            }
            sr.Close(); string msg = "CMD UploadFileInit " + "Programs/" + progName + " " + nrOfLines; itf.SendCommand(msg); 
            sr = new StreamReader(progName); 
            while (!sr.EndOfStream) 
            { 
                string line = sr.ReadLine(); 
                msg = "CMD UploadFileLine " + line; itf.SendCommand(msg); 
                System.Threading.Thread.Sleep(10); 
            }
            sr.Close(); 
            itf.SendCommand("CMD UploadFileFinish");
        }

        /// <summary>
        /// Handles the motion type checkbox for joint motion
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxJoint_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxJoint.Checked)
            {
                checkBoxCartBase.Checked = false;
                checkBoxCartTool.Checked = false;
                checkBoxPlatform.Checked = false;

                buttonJogXPlus.Text = "A1+"; buttonJogXMinus.Text = "A1-";
                buttonJogYPlus.Text = "A2+"; buttonJogYMinus.Text = "A2-";
                buttonJogZPlus.Text = "A3+"; buttonJogZMinus.Text = "A3-";
                buttonJogAPlus.Text = "A4+"; buttonJogAMinus.Text = "A4-";
                buttonJogBPlus.Text = "A5+"; buttonJogBMinus.Text = "A5-";
                buttonJogCPlus.Text = "A6+"; buttonJogCMinus.Text = "A6-";

                itf.SendCommand("CMD MotionTypeJoint");
            }
        }

        /// <summary>
        /// Handles the motion type checkbox for cartesian base motion
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxCartBase_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxCartBase.Checked)
            {
                checkBoxJoint.Checked = false;
                checkBoxCartTool.Checked = false;
                checkBoxPlatform.Checked = false;


                buttonJogXPlus.Text = "X+"; buttonJogXMinus.Text = "X-";
                buttonJogYPlus.Text = "Y+"; buttonJogYMinus.Text = "Y-";
                buttonJogZPlus.Text = "Z+"; buttonJogZMinus.Text = "Z-";
                buttonJogAPlus.Text = "A+"; buttonJogAMinus.Text = "A-";
                buttonJogBPlus.Text = "B+"; buttonJogBMinus.Text = "B-";
                buttonJogCPlus.Text = "C+"; buttonJogCMinus.Text = "C-";

                itf.SendCommand("CMD MotionTypeCartBase");
            }
        }

        /// <summary>
        /// Handles the motion type checkbox for cartesian tool motion
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxCartTool_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxCartTool.Checked)
            {
                checkBoxCartBase.Checked = false;
                checkBoxJoint.Checked = false;
                checkBoxPlatform.Checked = false;

                buttonJogXPlus.Text = "X+"; buttonJogXMinus.Text = "X-";
                buttonJogYPlus.Text = "Y+"; buttonJogYMinus.Text = "Y-";
                buttonJogZPlus.Text = "Z+"; buttonJogZMinus.Text = "Z-";
                buttonJogAPlus.Text = "A+"; buttonJogAMinus.Text = "A-";
                buttonJogBPlus.Text = "B+"; buttonJogBMinus.Text = "B-";
                buttonJogCPlus.Text = "C+"; buttonJogCMinus.Text = "C-";

                itf.SendCommand("CMD MotionTypeCartTool");
            }
        }

        /// <summary>
        /// Handles the motion type checkbox for platform motion
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxPlatform_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxPlatform.Checked)
            {
                checkBoxCartBase.Checked = false;
                checkBoxJoint.Checked = false;
                checkBoxCartTool.Checked = false;

                buttonJogXPlus.Text = "Forward"; buttonJogXMinus.Text = "Backward";
                buttonJogYPlus.Text = "Right-Lat"; buttonJogYMinus.Text = "Left-Lat";
                buttonJogZPlus.Text = "Right-Rot"; buttonJogZMinus.Text = "Left-Rot";
                buttonJogAPlus.Text = "NC"; buttonJogAMinus.Text = "NC";
                buttonJogBPlus.Text = "NC"; buttonJogBMinus.Text = "NC";
                buttonJogCPlus.Text = "NC"; buttonJogCMinus.Text = "NC";

                itf.SendCommand("CMD MotionTypePlatform");
            }
        }

        /// <summary>
        /// Handles the window close button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            itf.StopCRIClient();        // Necessary to allow a clean closing of the communication line
        }

        /// <summary>
        /// Change the digital output 0
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxDOut0_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxDOut0.Checked)
                itf.SendCommand("CMD DOUT 0 true");
            else
                itf.SendCommand("CMD DOUT 0 false");
        }

        /// <summary>
        /// Change the digital output 1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxDout1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxDout1.Checked)
                itf.SendCommand("CMD DOUT 1 true");
            else
                itf.SendCommand("CMD DOUT 1 false");
        }

        /// <summary>
        /// Requests a number variable by name
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonRequestNrVar_Click(object sender, EventArgs e)
        {
            string nm = textBoxVarNameNr.Text;
            string msg = "VAR GetNrVariable " + nm;
            itf.SendCommand(msg);
        }

        /// <summary>
        /// Requests a position variable by name
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonRequestPosVar_Click(object sender, EventArgs e)
        {
            string nm = textBoxVarNamePos.Text;
            string msg = "VAR GetPosVariable " + nm;
            itf.SendCommand(msg);
        }

        /// <summary>
        /// Sets a number variable
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSetNrVar_Click(object sender, EventArgs e)
        {
            string nm = textBoxVarNameNr.Text;
            string msg = "VAR SetVariableSingle " + nm + " " + textBoxNrVarValue.Text;
            itf.SendCommand(msg);
        }

        /// <summary>
        /// Sets the joint values of a position variable
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSetPosVarJoint_Click(object sender, EventArgs e)
        {
            string nm = textBoxVarNamePos.Text;
            string value = textBoxPosVarJointValue.Text;
            string valueExt = textBoxPosVarExtValues.Text;
            string msg = "VAR SetVariablePosJoint " + nm + " " + value + " " + valueExt;
            itf.SendCommand(msg);
        }

        /// <summary>
        /// Sets the cartesian values of a position variable
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSetPosVarCart_Click(object sender, EventArgs e)
        {
            string nm = textBoxVarNamePos.Text;
            string value = textBoxPosVarCartValue.Text;
            string valueExt = textBoxPosVarExtValues.Text;
            string msg = "VAR SetVariablePosCart " + nm + " " + value + " " + valueExt;
            itf.SendCommand(msg);

        }

        /// <summary>
        /// Handles the show alive messages checkbox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxShowAliveMessages_CheckedChanged(object sender, EventArgs e)
        {
            itf.flagHideAliveMessages = checkBoxHideAliveMessages.Checked;
        }

        /// <summary>
        /// Handles the hide status messages checkbox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxHideStatusMessages_CheckedChanged(object sender, EventArgs e)
        {
            itf.flagHideBasicStatusMessages = checkBoxHideStatusMessages.Checked;
        }

        /// <summary>
        /// Handles the hide unknown messages checkbox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxHideUnknownMessages_CheckedChanged(object sender, EventArgs e)
        {
            itf.flagHideUnknownMessages = checkBoxHideUnknownMessages.Checked;
        }

        /// <summary>
        /// Handles the hide further status messages checkbox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxHideFurtherStatusMessages_CheckedChanged(object sender, EventArgs e)
        {
            itf.flagHideFurtherStatusMessages = checkBoxHideFurtherStatusMessages.Checked;
        }

        /// <summary>
        /// Handles the hide platform messages checkbox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxHidePlatformMessages_CheckedChanged(object sender, EventArgs e)
        {
            itf.flagHidePlatformStatusMessages = checkBoxHidePlatformMessages.Checked;
        }

        /// <summary>
        /// Handles the send custom command button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSendCustomCommand_Click(object sender, EventArgs e)
        {
            string userCommand = ((TextBox)textBoxCustomCommand).Text;
            itf.SendCommand(userCommand);
        }

        /// <summary>
        /// Handles the custom command text box
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBoxCustomCommand_TextChanged(object sender, EventArgs e)
        {
            string userCommand = ((TextBox)textBoxCustomCommand).Text;
            labelCustomCommand.Text = "Command: \"CRISTART 123 " + userCommand + " CRIEND\"";
        }

        /// <summary>
        /// Handles the disconnect button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonDisconnect_Click(object sender, EventArgs e)
        {
            itf.Disconnect();
        }

        /// <summary>
        /// Handles the move to by joint motion button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonMoveToJoint_Click(object sender, EventArgs e)
        {
            double.TryParse(tbMoveToJ1.Text, out double j1);
            double.TryParse(tbMoveToJ2.Text, out double j2);
            double.TryParse(tbMoveToJ3.Text, out double j3);
            double.TryParse(tbMoveToJ4.Text, out double j4);
            double.TryParse(tbMoveToJ5.Text, out double j5);
            double.TryParse(tbMoveToJ6.Text, out double j6);
            double.TryParse(tbMoveToVelPerc.Text, out double velperc);

            string userCommand = string.Format("CMD Move Joint {0} {1} {2} {3} {4} {5} 0 0 0 {6}", j1, j2, j3, j4, j5, j6, velperc);
            itf.SendCommand(userCommand);
        }

        /// <summary>
        /// Handles the move to by relative joint motion button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonMoveToRelativeJoint_Click(object sender, EventArgs e)
        {
            double.TryParse(tbMoveToJ1.Text, out double j1);
            double.TryParse(tbMoveToJ2.Text, out double j2);
            double.TryParse(tbMoveToJ3.Text, out double j3);
            double.TryParse(tbMoveToJ4.Text, out double j4);
            double.TryParse(tbMoveToJ5.Text, out double j5);
            double.TryParse(tbMoveToJ6.Text, out double j6);
            double.TryParse(tbMoveToVelPerc.Text, out double velperc);

            string userCommand = string.Format("CMD Move RelativeJoint {0} {1} {2} {3} {4} {5} 0 0 0 {6}", j1, j2, j3, j4, j5, j6, velperc);
            itf.SendCommand(userCommand);
        }

        /// <summary>
        /// Handles the move to by cartesian motion button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonMoveToCart_Click(object sender, EventArgs e)
        {
            double.TryParse(tbMoveToX.Text, out double x);
            double.TryParse(tbMoveToY.Text, out double y);
            double.TryParse(tbMoveToZ.Text, out double z);
            double.TryParse(tbMoveToA.Text, out double a);
            double.TryParse(tbMoveToB.Text, out double b);
            double.TryParse(tbMoveToC.Text, out double c);
            double.TryParse(tbMoveToVelMms.Text, out double velmms);

            string userCommand = string.Format("CMD Move Cart {0} {1} {2} {3} {4} {5} 0 0 0 {6}", x, y, z, a, b, c, velmms);
            itf.SendCommand(userCommand);
        }

        /// <summary>
        /// Handles the move to by relative cartesian base motion button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonMoveToRelativeBase_Click(object sender, EventArgs e)
        {
            double.TryParse(tbMoveToX.Text, out double x);
            double.TryParse(tbMoveToY.Text, out double y);
            double.TryParse(tbMoveToZ.Text, out double z);
            double.TryParse(tbMoveToA.Text, out double a);
            double.TryParse(tbMoveToB.Text, out double b);
            double.TryParse(tbMoveToC.Text, out double c);
            double.TryParse(tbMoveToVelMms.Text, out double velmms);

            string userCommand = string.Format("CMD Move RelativeBase {0} {1} {2} {3} {4} {5} 0 0 0 {6}", x, y, z, a, b, c, velmms);
            itf.SendCommand(userCommand);
        }

        /// <summary>
        /// Handles the move to by relative cartesian tool motion button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonMoveToRelativeTool_Click(object sender, EventArgs e)
        {
            double.TryParse(tbMoveToX.Text, out double x);
            double.TryParse(tbMoveToY.Text, out double y);
            double.TryParse(tbMoveToZ.Text, out double z);
            double.TryParse(tbMoveToA.Text, out double a);
            double.TryParse(tbMoveToB.Text, out double b);
            double.TryParse(tbMoveToC.Text, out double c);
            double.TryParse(tbMoveToVelMms.Text, out double velmms);

            string userCommand = string.Format("CMD Move RelativeTool {0} {1} {2} {3} {4} {5} 0 0 0 {6}", x, y, z, a, b, c, velmms);
            itf.SendCommand(userCommand);
        }

        /// <summary>
        /// Handles the move stop button (stops a move-to motion)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonMoveToStop_Click(object sender, EventArgs e)
        {
            itf.SendCommand("CMD Move Stop");
        }

        /// <summary>
        /// Handles the set CRI connection active button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSetActive_Click(object sender, EventArgs e)
        {
            itf.SendCommand("CMD SetActive true");
        }
      



        private void buttonForward_MouseDown(object sender, MouseEventArgs e)
        {
            // Move forward: positive Y axis
            double speed = (double)numericUpDownY.Value;
            jogValues[1] = speed;
            itf.SetJogValues(jogValues);
        }
        private void buttonForward_MouseUp(object sender, MouseEventArgs e)
        {
            // Stop forward movement by zeroing the Y value
            jogValues[1] = 0;
            itf.SetJogValues(jogValues);
        }

        // BACKWARD
        private void buttonBackward_MouseDown(object sender, MouseEventArgs e)
        {
            // Move backward: negative Y axis
            double speed = (double)numericUpDownY.Value;
            jogValues[1] = -speed;
            itf.SetJogValues(jogValues);
        }
        private void buttonBackward_MouseUp(object sender, MouseEventArgs e)
        {
            // Stop backward movement by zeroing the Y value
            jogValues[1] = 0;
            itf.SetJogValues(jogValues);
        }

        // RIGHT
        private void buttonRight_MouseDown(object sender, MouseEventArgs e)
        {
            // Move right: positive X axis
            double speed = (double)numericUpDownX.Value;
            jogValues[0] = speed;
            itf.SetJogValues(jogValues);
        }
        private void buttonRight_MouseUp(object sender, MouseEventArgs e)
        {
            // Stop right movement by zeroing the X value
            jogValues[0] = 0;
            itf.SetJogValues(jogValues);
        }

        // LEFT
        private void buttonLeft_MouseDown(object sender, MouseEventArgs e)
        {
            // Move left: negative X axis
            double speed = (double)numericUpDownX.Value;
            jogValues[0] = -speed;
            itf.SetJogValues(jogValues);
        }
        private void buttonLeft_MouseUp(object sender, MouseEventArgs e)
        {
            // Stop left movement by zeroing the X value
            jogValues[0] = 0;
            itf.SetJogValues(jogValues);
        }

        private void buttonStop_Click(object sender, EventArgs e)
        { // Stop movement by zeroing the x and y jog
            jogValues[0] = 0;
            jogValues[1] = 0;
            itf.SetJogValues(jogValues);
        }
        private void buttonAddSteps_Click(object sender, EventArgs e)
        { 
            // Suppose the user has already defined the initial and final positions 
            // You may retrieve these from other UI controls or variables. 
            // For demonstration, let’s assume:
            double startX = double.Parse(textBoxStartX.Text); 
            // you need to add such controls
            double startY = double.Parse(textBoxStartY.Text); 
            double endX = double.Parse(textBoxEndX.Text); 
            double endY = double.Parse(textBoxEndY.Text); 
            double vel = double.Parse(textBoxMoveRelVel.Text); 
            // use an appropriate velocity value

            
            // Get the step size from the NumericUpDown control
            double stepSize = (double)numericUpDownStep.Value;

            // Calculate the total distance using Euclidean distance (or simply one axis if appropriate)
            double totalDistance = Math.Sqrt(Math.Pow(endX - startX, 2) + Math.Pow(endY - startY, 2));

            // Determine the number of steps (round up so that the final step exactly reaches end position)
            int steps = (int)Math.Ceiling(totalDistance / stepSize);

            // Compute incremental distances for each step
            double deltaX = (endX - startX) / steps;
            double deltaY = (endY - startY) / steps;

            // Build the sequence of relative moves (here we assume a 2D move; extend as needed)
            for (int i = 0; i < steps; i++)
            {
                // You can use your existing method to add a relative linear move.
                // For example, this sends a command relative to the last position:
                itf.SendAddRelativeLin(deltaX, deltaY, 0.0, vel);
                System.Threading.Thread.Sleep(50); // slight pause between commands, if needed
            }

            // Optionally, send a confirmation or update the UI
            MessageBox.Show($"Added {steps} scan steps (step size: {stepSize}) to the program.");
        }
        private void GenerateRectangularScanProgramWithSubdivisions(
     double startX, double startY,
     double endX, double endY,
     double velPercent,
     double horizontalStep, double verticalStep)
        {
            int nextNr = 1;

            // Create the Program element with Header exactly as in automode.xml
            var program = new XElement("Program",
                new XElement("Header",
                    new XAttribute("RobotName", "igus Gantry"),
                    new XAttribute("RobotType", "DLE-RG-001373"),
                    new XAttribute("GripperType", ""),
                    new XAttribute("Software", "iRC V902-14-003"),
                    new XAttribute("VelocitySetting", "0")
                ),
                new XElement("Loop",
                    new XAttribute("Nr", nextNr++),
                    new XAttribute("Mode", "Count"),
                    new XAttribute("Times", "1"),
                    new XAttribute("Descr", "start scanner ")
                )
            );

            // Always add the very first point (start position)
            program.Add(CreateJointElement(nextNr++, velPercent, startX, startY, "Start point"));

            double diffX = endX - startX;
            double diffY = endY - startY;
            double signY = Math.Sign(diffY);  // +1 or -1

            // Number of full rows (each exactly verticalStep apart)
            double totalVertical = Math.Abs(diffY);
            int fullRows = (int)(totalVertical / verticalStep);
            double leftover = totalVertical - (fullRows * verticalStep);

            // Helper function to subdivide a horizontal move
            void AddHorizontalPass(double fromX, double toX, double fixedY, string descrPrefix)
            {
                double distanceX = toX - fromX;
                int stepsH = (int)Math.Ceiling(Math.Abs(distanceX) / horizontalStep);
                if (stepsH < 1) stepsH = 1;
                for (int i = 1; i <= stepsH; i++)
                {
                    double currentX = fromX + distanceX * i / stepsH;
                    program.Add(CreateJointElement(nextNr++, velPercent, currentX, fixedY,
                        $"{descrPrefix}, step {i}"));
                }
            }

            // Current row Y
            double currentY = startY;

            // For each full row: forward + back, then vertical step
            for (int row = 0; row < fullRows; row++)
            {
                // Forward pass (startX → endX) at currentY
                AddHorizontalPass(startX, endX, currentY, $"Row {row + 1} forward");
                // Back pass (endX → startX) at currentY
                AddHorizontalPass(endX, startX, currentY, $"Row {row + 1} back");

                // Now move vertically up or down exactly verticalStep to next row
                currentY += signY * verticalStep;
                program.Add(CreateJointElement(nextNr++, velPercent, startX, currentY,
                    $"Vertical step to row {row + 2}"));
            }

            // If there's leftover vertical distance, do one more "leftover" row
            if (leftover > 0)
            {
                // Forward + back at the leftover row
                AddHorizontalPass(startX, endX, currentY, "Leftover row forward");
                AddHorizontalPass(endX, startX, currentY, "Leftover row back");

                // Move vertically the leftover distance
                currentY += signY * leftover;
                program.Add(CreateJointElement(nextNr++, velPercent, startX, currentY,
                    "Vertical step to final Y"));
            }
            else
            {
                // If no leftover, we are already at the final row's Y 
                // (startY + fullRows*verticalStep), but it might not be exactly endY if 
                // the user input was perfectly divisible. We'll ensure we go exactly to endY:
                if (Math.Abs(currentY - endY) > 0.00001)
                {
                    program.Add(CreateJointElement(nextNr++, velPercent, startX, endY, "Vertical to final Y"));
                    currentY = endY;
                }
            }

            // Now do one final horizontal pass at endY from startX to endX 
            // so that we end exactly at (endX, endY)
            if (Math.Abs(currentY - endY) > 0.00001)
            {
                // If there's still a mismatch, correct it (should be rare)
                program.Add(CreateJointElement(nextNr++, velPercent, startX, endY,
                    "Vertical to final Y (correction)"));
            }
            AddHorizontalPass(startX, endX, endY, "Final row to endX");

            // EndLoop element exactly as in automode.xml
            program.Add(new XElement("EndLoop",
                 new XAttribute("Nr", nextNr++),
                 new XAttribute("Descr", "stop scanner")
            ));

            // Save the generated XML
            var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), program);
            string filePath = "automode_generated_1D.xml";
            doc.Save(filePath);

            int totalSteps = nextNr - 2; // rough count of Joint elements
            MessageBox.Show($"Rectangular scan program generated with {totalSteps} moves.\nSaved to {filePath}.");
        }




        // Helper method to create a Joint element with the given final position and description.
        private XElement CreateJointElement(int nr, double velPercent, double a1, double a2, string descr) 
        {
            return 
            new XElement("Joint", new XAttribute("AbortCondition", "False"), 
            new XAttribute("Nr", nr.ToString()), new XAttribute("Source", "Numerical"), 
            new XAttribute("velPercent", velPercent.ToString("0")), new XAttribute("acc", "50"), 
            new XAttribute("smooth", "0"), new XAttribute("a1", a1.ToString("0.0")), 
            new XAttribute("a2", a2.ToString("0.0")), new XAttribute("a3", "0"), 
            new XAttribute("a4", "0"), new XAttribute("a5", "0"), 
            new XAttribute("a6", "0"), new XAttribute("e1", "0"), 
            new XAttribute("e2", "0"), new XAttribute("e3", "0"), 
            new XAttribute("Descr", descr) ); 
        }
        private void buttonGenerateSubdividedProgram_Click(object sender, EventArgs e)
        {
            
            // Assuming you have TextBoxes for startX, startY, endX, endY and velocity input,
            // and two new NumericUpDown controls for horizontal and vertical step sizes.
            double startX = double.Parse(textBoxStartX.Text);
            double startY = double.Parse(textBoxStartY.Text);
            double endX = double.Parse(textBoxEndX.Text);
            double endY = double.Parse(textBoxEndY.Text);
            double velPercent = double.Parse(textBoxVelPercent.Text);

            // Make sure these controls exist and are named accordingly.
            double horizontalStep = (double)numericUpDownHorizontalStep.Value;
            double verticalStep = (double)numericUpDownVerticalStep.Value;

            GenerateRectangularScanProgramWithSubdivisions(startX, startY, endX, endY, velPercent, horizontalStep, verticalStep);
        }
        private void GenerateZigZagProgram(double startX, double startY, double endX, double endY, double velPercent, double horizontalStep, double verticalStep)
        { // Calculate number of rows based on the vertical distance so that the final row uses endY exactly.
          int numRows = (int)Math.Ceiling(Math.Abs(endY - startY) / verticalStep) + 1;

            
var doc = new XDocument(
    new XDeclaration("1.0", "utf-8", "yes"),
    new XElement("Program",
        new XElement("Header",
            new XAttribute("RobotName", "igus Gantry"),
            new XAttribute("RobotType", "DLE-RG-001373"),
            new XAttribute("GripperType", ""),
            new XAttribute("Software", "iRC V902-14-003"),
            new XAttribute("VelocitySetting", "0")
        ),
        // Use the proper loop settings.
        new XElement("Loop",
            new XAttribute("Nr", "1"),
            new XAttribute("Mode", "Count"),
            new XAttribute("Times", "1"),
            new XAttribute("Descr", "Zigzag scan start")
        )
    )
);

            int jointNr = 2; // starting joint number after header and loop

            // ***** INITIAL MOVE TO STARTING POINT *****
            // This joint moves the robot from its current location to the user-specified starting point.
            XElement initialJoint = new XElement("Joint",
                 new XAttribute("AbortCondition", "False"),
                 new XAttribute("Nr", jointNr.ToString()),
                 new XAttribute("Source", "Numerical"),
                 new XAttribute("velPercent", velPercent.ToString("0")),
                 new XAttribute("acc", "50"),
                 new XAttribute("smooth", "0"),
                 new XAttribute("a1", startX.ToString("0.0")),
                 new XAttribute("a2", startY.ToString("0.0")),
                 new XAttribute("a3", "0"),
                 new XAttribute("a4", "0"),
                 new XAttribute("a5", "0"),
                 new XAttribute("a6", "0"),
                 new XAttribute("e1", "0"),
                 new XAttribute("e2", "0"),
                 new XAttribute("e3", "0"),
                 new XAttribute("Descr", "Move to starting point")
            );
            doc.Root.Add(initialJoint);
            jointNr++;

            // ***** GENERATE ZIGZAG PATH *****
            // For each row, the horizontal moves go from one X-end to the other, and a transition joint (if needed) moves to the next row.
            for (int row = 0; row < numRows; row++)
            {
                // For the final row, force currentY to be exactly endY.
                double currentY = (row == numRows - 1) ? endY : startY + row * verticalStep;
                if ((endY - startY) >= 0)
                    currentY = Math.Min(currentY, endY);
                else
                    currentY = Math.Max(currentY, endY);

                // Determine horizontal start and end positions for this row based on row parity.
                double rowStartX, rowEndX;
                if (row % 2 == 0)
                {
                    // Even row: move left-to-right.
                    rowStartX = startX;
                    rowEndX = endX;
                }
                else
                {
                    // Odd row: move right-to-left.
                    rowStartX = endX;
                    rowEndX = startX;
                }

                // For the first row, the robot is already at the starting point (from the initial joint).
                // For subsequent rows, the preceding transition joint (added below) will have positioned the robot at the correct start.
                double horizontalDistance = Math.Abs(rowEndX - rowStartX);
                int stepsInRow = (int)Math.Ceiling(horizontalDistance / horizontalStep);
                if (stepsInRow < 1)
                    stepsInRow = 1;

                // Generate horizontal moves for this row.
                for (int step = 0; step < stepsInRow; step++)
                {
                    double targetX;
                    if (row % 2 == 0)
                    {
                        // Even row: increasing X.
                        double candidate = rowStartX + horizontalStep * (step + 1);
                        targetX = (candidate > rowEndX) ? rowEndX : candidate;
                    }
                    else
                    {
                        // Odd row: decreasing X.
                        double candidate = rowStartX - horizontalStep * (step + 1);
                        targetX = (candidate < rowEndX) ? rowEndX : candidate;
                    }
                    XElement joint = new XElement("Joint",
                        new XAttribute("AbortCondition", "False"),
                        new XAttribute("Nr", jointNr.ToString()),
                        new XAttribute("Source", "Numerical"),
                        new XAttribute("velPercent", velPercent.ToString("0")),
                        new XAttribute("acc", "50"),
                        new XAttribute("smooth", "0"),
                        new XAttribute("a1", targetX.ToString("0.0")),
                        new XAttribute("a2", currentY.ToString("0.0")),
                        new XAttribute("a3", "0"),
                        new XAttribute("a4", "0"),
                        new XAttribute("a5", "0"),
                        new XAttribute("a6", "0"),
                        new XAttribute("e1", "0"),
                        new XAttribute("e2", "0"),
                        new XAttribute("e3", "0"),
                        new XAttribute("Descr", $"Row {row + 1} Step {step + 1}")
                    );
                    doc.Root.Add(joint);
                    jointNr++;
                }

                // Add a transition move if this is not the last row.
                if (row < numRows - 1)
                {
                    double nextY = (row + 1 == numRows - 1) ? endY : startY + (row + 1) * verticalStep;
                    if ((endY - startY) >= 0)
                        nextY = Math.Min(nextY, endY);
                    else
                        nextY = Math.Max(nextY, endY);

                    // Transition move: keep X at the row’s end so the robot is correctly positioned for the next row.
                    double transitionX = rowEndX;
                    XElement transition = new XElement("Joint",
                        new XAttribute("AbortCondition", "False"),
                        new XAttribute("Nr", jointNr.ToString()),
                        new XAttribute("Source", "Numerical"),
                        new XAttribute("velPercent", velPercent.ToString("0")),
                        new XAttribute("acc", "50"),
                        new XAttribute("smooth", "0"),
                        new XAttribute("a1", transitionX.ToString("0.0")),
                        new XAttribute("a2", nextY.ToString("0.0")),
                        new XAttribute("a3", "0"),
                        new XAttribute("a4", "0"),
                        new XAttribute("a5", "0"),
                        new XAttribute("a6", "0"),
                        new XAttribute("e1", "0"),
                        new XAttribute("e2", "0"),
                        new XAttribute("e3", "0"),
                        new XAttribute("Descr", $"Transition from Row {row + 1} to Row {row + 2}")
                    );
                    doc.Root.Add(transition);
                    jointNr++;
                }
            }

            // Mark the end of the loop.
            doc.Root.Add(new XElement("EndLoop",
                 new XAttribute("Nr", jointNr.ToString()),
                 new XAttribute("Descr", "Zigzag scan end")
            ));

            string filePath = "automode_generated_2D.xml";
            doc.Save(filePath);
            MessageBox.Show($"Zigzag scan program generated with {numRows} rows and saved to {filePath}.");
        }

        private void buttonGenerateZigZagProgram_Click(object sender, EventArgs e)
        {
            // Assuming you have TextBoxes for startX, startY, endX, endY and velocity input,
            // and two new NumericUpDown controls for horizontal and vertical step sizes.
            double startX = double.Parse(textBoxStartX.Text);
            double startY = double.Parse(textBoxStartY.Text);
            double endX = double.Parse(textBoxEndX.Text);
            double endY = double.Parse(textBoxEndY.Text);
            double velPercent = double.Parse(textBoxVelPercent.Text);

            // Make sure these controls exist and are named accordingly.
            double horizontalStep = (double)numericUpDownHorizontalStep.Value;
            double verticalStep = (double)numericUpDownVerticalStep.Value;

            GenerateZigZagProgram(startX, startY, endX, endY, velPercent, horizontalStep, verticalStep);
        }
        private void FormsPlot1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var clickCoord = formsPlot1.Plot.GetCoordinates(e.X, e.Y);
                if (clickCoord.X >= 0 && clickCoord.X <= 500 && clickCoord.Y >= 0 && clickCoord.Y <= 500)
                {
                    MoveRobotTo(clickCoord);
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                isSelecting = true;
                selectionStart = formsPlot1.Plot.GetCoordinates(e.X, e.Y);
                selectionRectangle = formsPlot1.Plot.Add.Rectangle(selectionStart.X, selectionStart.Y, selectionStart.X, selectionStart.Y);
                selectionRectangle.FillColor = Colors.LightBlue;
                selectionRectangle.LineColor = Colors.Blue;
                selectionRectangle.LineWidth = 1;
                formsPlot1.Refresh();
            }
        }

        private void FormsPlot1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isSelecting)
            {
                selectionEnd = formsPlot1.Plot.GetCoordinates(e.X, e.Y);
                selectionRectangle.CoordinateRect = new ScottPlot.CoordinateRect(selectionStart, selectionEnd);
                formsPlot1.Refresh();
            }
        }

        private void FormsPlot1_MouseUp(object sender, MouseEventArgs e)
        {
            if (isSelecting)
            {
                isSelecting = false;

                // Update textboxes with start and end coordinates
                textBoxStartX.Text = selectionStart.X.ToString("0.00");
                textBoxStartY.Text = selectionStart.Y.ToString("0.00");
                textBoxEndX.Text = selectionEnd.X.ToString("0.00");
                textBoxEndY.Text = selectionEnd.Y.ToString("0.00");

                // Calculate initial horizontal step as (EndX - StartX)
                numericUpDownHorizontalStep.Value = (decimal)(selectionEnd.X - selectionStart.X);
            }
        }

        private void MoveRobotTo(Coordinates target)
        {
            // Update marker position
            robotMarker.X = target.X;
            robotMarker.Y = target.Y;
            formsPlot1.Refresh();

            // Send movement command to the robot using the correct format
            string moveCommand = $"CMD Move Cart {target.X} {target.Y} 0 0 0 0 0 0 0 100";
            itf.SendCommand(moveCommand);
        }

        private void RunZigZagPattern(Coordinates start, Coordinates end)
        {
            double stepSize = 5.0;
            double xMin = Math.Max(0, Math.Min(start.X, end.X));
            double xMax = Math.Min(500, Math.Max(start.X, end.X));
            double yMin = Math.Max(0, Math.Min(start.Y, end.Y));
            double yMax = Math.Min(500, Math.Max(start.Y, end.Y));

            var pathXs = new System.Collections.Generic.List<double>();
            var pathYs = new System.Collections.Generic.List<double>();
            bool leftToRight = true;

            for (double y = yMax; y >= yMin; y -= stepSize)
            {
                if (leftToRight)
                {
                    pathXs.Add(xMin);
                    pathYs.Add(y);
                    pathXs.Add(xMax);
                    pathYs.Add(y);
                }
                else
                {
                    pathXs.Add(xMax);
                    pathYs.Add(y);
                    pathXs.Add(xMin);
                    pathYs.Add(y);
                }
                leftToRight = !leftToRight;
            }

            formsPlot1.Plot.Add.Scatter(pathXs.ToArray(), pathYs.ToArray(), Colors.Green);
            formsPlot1.Refresh();

            // Send movement commands for each zigzag point
            foreach (var (x, y) in pathXs.Zip(pathYs, Tuple.Create))
            {
                string moveCommand = $"CMD Move Cart {x} {y} 0 0 0 0 0 0 0 100";
                itf.SendCommand(moveCommand);
                System.Threading.Thread.Sleep(500); // Small delay for movement execution
            }
        }

        private void ResetGraph()
        {
            formsPlot1.Plot.Clear();
            formsPlot1.Plot.Axes.SetLimits(0, 500, 0, 500); // Reset to original axis limits
            robotMarker = formsPlot1.Plot.Add.Marker(0, 0, MarkerShape.FilledCircle, 10, Colors.Red);
            formsPlot1.Refresh();
        }

        private void buttonResetGraph_Click(object sender, EventArgs e)
        {
            ResetGraph();
        }
    }
}



    

