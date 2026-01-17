
namespace OneEuresysTemplate
{
    partial class FormMain
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.systemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logInToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.languageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.englishToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chineeseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.informationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStrip_Authority = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip_AuthorityVal = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip_Grabber = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip_Camera = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip_PixelPosition = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip_PixelPosValue = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip_Pixel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip_PixelValue = new System.Windows.Forms.ToolStripStatusLabel();
            this.hswin = new HalconDotNet.HSmartWindowControl();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.toolStripBtn_CamSetting = new System.Windows.Forms.ToolStripButton();
            this.toolStripBtn_Live = new System.Windows.Forms.ToolStripButton();
            this.toolStripBtn_Stop = new System.Windows.Forms.ToolStripButton();
            this.toolStripBtn_SoftTrig = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.tsstxtID = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.tsstxtSN = new System.Windows.Forms.ToolStripTextBox();
            this.tsstxtIsMatch = new System.Windows.Forms.ToolStripTextBox();
            this.lblSideWidth = new System.Windows.Forms.Label();
            this.btnInspectOnce = new System.Windows.Forms.Button();
            this.lblChippingTHS = new System.Windows.Forms.Label();
            this.lblBaliTHS = new System.Windows.Forms.Label();
            this.nudAreaChipping = new System.Windows.Forms.NumericUpDown();
            this.nudAreaBali = new System.Windows.Forms.NumericUpDown();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.tlpRight = new System.Windows.Forms.TableLayoutPanel();
            this.tlpStatus = new System.Windows.Forms.TableLayoutPanel();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grbMain = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkIsIDCompare = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.grbComm = new System.Windows.Forms.GroupBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.txtPLCIP = new System.Windows.Forms.TextBox();
            this.lblPLCIP = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblDevice = new System.Windows.Forms.Label();
            this.txtPCIP = new System.Windows.Forms.TextBox();
            this.lblPCIP = new System.Windows.Forms.Label();
            this.txtDevice = new System.Windows.Forms.TextBox();
            this.chkString = new System.Windows.Forms.CheckBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.txtData = new System.Windows.Forms.TextBox();
            this.btnWrite = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.grbGeneralSettings = new System.Windows.Forms.GroupBox();
            this.chkIsComm = new System.Windows.Forms.CheckBox();
            this.lblIsComm = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.chkFlipCol = new System.Windows.Forms.CheckBox();
            this.chkFlipRow = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkImageInvert = new System.Windows.Forms.CheckBox();
            this.nudPixelSize = new System.Windows.Forms.NumericUpDown();
            this.nudDistance = new System.Windows.Forms.NumericUpDown();
            this.lblPixelSize = new System.Windows.Forms.Label();
            this.grbChipping = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label9 = new System.Windows.Forms.Label();
            this.nudCornerRTMax = new System.Windows.Forms.NumericUpDown();
            this.chkCornerChipLTEnable = new System.Windows.Forms.CheckBox();
            this.chkCornerChipRTEnable = new System.Windows.Forms.CheckBox();
            this.nudCornerLTMax = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.chkCornerChipRBEnable = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.nudCornerRBMax = new System.Windows.Forms.NumericUpDown();
            this.chkCornerChipLBEnable = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.nudCornerLBMax = new System.Windows.Forms.NumericUpDown();
            this.chkChipEnable = new System.Windows.Forms.CheckBox();
            this.grbBali = new System.Windows.Forms.GroupBox();
            this.chkBaliEnable = new System.Windows.Forms.CheckBox();
            this.tlpCount = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblYield = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.tlpRecipe = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbRecipe = new System.Windows.Forms.ComboBox();
            this.btnSaveAs = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAreaChipping)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAreaBali)).BeginInit();
            this.tlpMain.SuspendLayout();
            this.tlpRight.SuspendLayout();
            this.tlpStatus.SuspendLayout();
            this.grbMain.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grbComm.SuspendLayout();
            this.grbGeneralSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPixelSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistance)).BeginInit();
            this.grbChipping.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCornerRTMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCornerLTMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCornerRBMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCornerLBMax)).BeginInit();
            this.grbBali.SuspendLayout();
            this.tlpCount.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tlpRecipe.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            resources.ApplyResources(this.menuStrip1, "menuStrip1");
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.systemToolStripMenuItem,
            this.settingToolStripMenuItem,
            this.languageToolStripMenuItem,
            this.settingsToolStripMenuItem,
            this.informationToolStripMenuItem});
            this.menuStrip1.Name = "menuStrip1";
            // 
            // systemToolStripMenuItem
            // 
            this.systemToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.logInToolStripMenuItem,
            this.logOutToolStripMenuItem});
            this.systemToolStripMenuItem.Name = "systemToolStripMenuItem";
            resources.ApplyResources(this.systemToolStripMenuItem, "systemToolStripMenuItem");
            // 
            // logInToolStripMenuItem
            // 
            this.logInToolStripMenuItem.Name = "logInToolStripMenuItem";
            resources.ApplyResources(this.logInToolStripMenuItem, "logInToolStripMenuItem");
            this.logInToolStripMenuItem.Click += new System.EventHandler(this.logInToolStripMenuItem_Click);
            // 
            // logOutToolStripMenuItem
            // 
            this.logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            resources.ApplyResources(this.logOutToolStripMenuItem, "logOutToolStripMenuItem");
            this.logOutToolStripMenuItem.Click += new System.EventHandler(this.logOutToolStripMenuItem_Click);
            // 
            // settingToolStripMenuItem
            // 
            resources.ApplyResources(this.settingToolStripMenuItem, "settingToolStripMenuItem");
            this.settingToolStripMenuItem.Name = "settingToolStripMenuItem";
            this.settingToolStripMenuItem.Click += new System.EventHandler(this.settingToolStripMenuItem_Click);
            // 
            // languageToolStripMenuItem
            // 
            this.languageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.englishToolStripMenuItem,
            this.chineeseToolStripMenuItem});
            this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            resources.ApplyResources(this.languageToolStripMenuItem, "languageToolStripMenuItem");
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            resources.ApplyResources(this.englishToolStripMenuItem, "englishToolStripMenuItem");
            this.englishToolStripMenuItem.Click += new System.EventHandler(this.englishToolStripMenuItem_Click);
            // 
            // chineeseToolStripMenuItem
            // 
            this.chineeseToolStripMenuItem.Name = "chineeseToolStripMenuItem";
            resources.ApplyResources(this.chineeseToolStripMenuItem, "chineeseToolStripMenuItem");
            this.chineeseToolStripMenuItem.Click += new System.EventHandler(this.chineeseToolStripMenuItem_Click);
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            resources.ApplyResources(this.settingsToolStripMenuItem, "settingsToolStripMenuItem");
            this.settingsToolStripMenuItem.Click += new System.EventHandler(this.settingsToolStripMenuItem_Click);
            // 
            // informationToolStripMenuItem
            // 
            this.informationToolStripMenuItem.Name = "informationToolStripMenuItem";
            resources.ApplyResources(this.informationToolStripMenuItem, "informationToolStripMenuItem");
            this.informationToolStripMenuItem.Click += new System.EventHandler(this.infomationToolStripMenuItem_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStrip_Authority,
            this.toolStrip_AuthorityVal,
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2,
            this.toolStripStatusLabel3,
            this.toolStrip_Grabber,
            this.toolStripStatusLabel4,
            this.toolStrip_Camera,
            this.toolStrip_PixelPosition,
            this.toolStrip_PixelPosValue,
            this.toolStrip_Pixel,
            this.toolStrip_PixelValue});
            resources.ApplyResources(this.statusStrip1, "statusStrip1");
            this.statusStrip1.Name = "statusStrip1";
            // 
            // toolStrip_Authority
            // 
            this.toolStrip_Authority.Name = "toolStrip_Authority";
            resources.ApplyResources(this.toolStrip_Authority, "toolStrip_Authority");
            // 
            // toolStrip_AuthorityVal
            // 
            this.toolStrip_AuthorityVal.Name = "toolStrip_AuthorityVal";
            resources.ApplyResources(this.toolStrip_AuthorityVal, "toolStrip_AuthorityVal");
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            resources.ApplyResources(this.toolStripStatusLabel1, "toolStripStatusLabel1");
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            resources.ApplyResources(this.toolStripStatusLabel2, "toolStripStatusLabel2");
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            resources.ApplyResources(this.toolStripStatusLabel3, "toolStripStatusLabel3");
            // 
            // toolStrip_Grabber
            // 
            this.toolStrip_Grabber.Name = "toolStrip_Grabber";
            resources.ApplyResources(this.toolStrip_Grabber, "toolStrip_Grabber");
            // 
            // toolStripStatusLabel4
            // 
            this.toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            resources.ApplyResources(this.toolStripStatusLabel4, "toolStripStatusLabel4");
            // 
            // toolStrip_Camera
            // 
            this.toolStrip_Camera.Name = "toolStrip_Camera";
            resources.ApplyResources(this.toolStrip_Camera, "toolStrip_Camera");
            // 
            // toolStrip_PixelPosition
            // 
            this.toolStrip_PixelPosition.Name = "toolStrip_PixelPosition";
            resources.ApplyResources(this.toolStrip_PixelPosition, "toolStrip_PixelPosition");
            // 
            // toolStrip_PixelPosValue
            // 
            this.toolStrip_PixelPosValue.Name = "toolStrip_PixelPosValue";
            resources.ApplyResources(this.toolStrip_PixelPosValue, "toolStrip_PixelPosValue");
            // 
            // toolStrip_Pixel
            // 
            this.toolStrip_Pixel.Name = "toolStrip_Pixel";
            resources.ApplyResources(this.toolStrip_Pixel, "toolStrip_Pixel");
            // 
            // toolStrip_PixelValue
            // 
            this.toolStrip_PixelValue.Name = "toolStrip_PixelValue";
            resources.ApplyResources(this.toolStrip_PixelValue, "toolStrip_PixelValue");
            // 
            // hswin
            // 
            resources.ApplyResources(this.hswin, "hswin");
            this.hswin.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.hswin.HDoubleClickToFitContent = true;
            this.hswin.HDrawingObjectsModifier = HalconDotNet.HSmartWindowControl.DrawingObjectsModifier.None;
            this.hswin.HImagePart = new System.Drawing.Rectangle(0, 0, 720, 540);
            this.hswin.HKeepAspectRatio = true;
            this.hswin.HMoveContent = true;
            this.hswin.HZoomContent = HalconDotNet.HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            this.hswin.Name = "hswin";
            this.hswin.WindowSize = new System.Drawing.Size(1306, 1014);
            this.hswin.HMouseMove += new HalconDotNet.HMouseEventHandler(this.hSmartWindowControl1_HMouseMove);
            // 
            // btnLoadImage
            // 
            resources.ApplyResources(this.btnLoadImage, "btnLoadImage");
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // toolStripBtn_CamSetting
            // 
            resources.ApplyResources(this.toolStripBtn_CamSetting, "toolStripBtn_CamSetting");
            this.toolStripBtn_CamSetting.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripBtn_CamSetting.Name = "toolStripBtn_CamSetting";
            this.toolStripBtn_CamSetting.Click += new System.EventHandler(this.toolStripBtn_CamSetting_Click);
            // 
            // toolStripBtn_Live
            // 
            resources.ApplyResources(this.toolStripBtn_Live, "toolStripBtn_Live");
            this.toolStripBtn_Live.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripBtn_Live.Name = "toolStripBtn_Live";
            this.toolStripBtn_Live.Click += new System.EventHandler(this.toolStripBtn_Live_Click);
            // 
            // toolStripBtn_Stop
            // 
            resources.ApplyResources(this.toolStripBtn_Stop, "toolStripBtn_Stop");
            this.toolStripBtn_Stop.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripBtn_Stop.Name = "toolStripBtn_Stop";
            this.toolStripBtn_Stop.Click += new System.EventHandler(this.toolStripBtn_Stop_Click);
            // 
            // toolStripBtn_SoftTrig
            // 
            resources.ApplyResources(this.toolStripBtn_SoftTrig, "toolStripBtn_SoftTrig");
            this.toolStripBtn_SoftTrig.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripBtn_SoftTrig.Name = "toolStripBtn_SoftTrig";
            this.toolStripBtn_SoftTrig.Click += new System.EventHandler(this.toolStripBtn_SoftTrig_Click);
            // 
            // toolStrip1
            // 
            resources.ApplyResources(this.toolStrip1, "toolStrip1");
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripBtn_CamSetting,
            this.toolStripBtn_Live,
            this.toolStripBtn_Stop,
            this.toolStripBtn_SoftTrig,
            this.toolStripLabel1,
            this.tsstxtID,
            this.toolStripLabel2,
            this.tsstxtSN,
            this.tsstxtIsMatch});
            this.toolStrip1.Name = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            resources.ApplyResources(this.toolStripLabel1, "toolStripLabel1");
            // 
            // tsstxtID
            // 
            this.tsstxtID.Name = "tsstxtID";
            resources.ApplyResources(this.tsstxtID, "tsstxtID");
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            resources.ApplyResources(this.toolStripLabel2, "toolStripLabel2");
            // 
            // tsstxtSN
            // 
            this.tsstxtSN.Name = "tsstxtSN";
            resources.ApplyResources(this.tsstxtSN, "tsstxtSN");
            // 
            // tsstxtIsMatch
            // 
            this.tsstxtIsMatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tsstxtIsMatch.Name = "tsstxtIsMatch";
            resources.ApplyResources(this.tsstxtIsMatch, "tsstxtIsMatch");
            // 
            // lblSideWidth
            // 
            resources.ApplyResources(this.lblSideWidth, "lblSideWidth");
            this.lblSideWidth.Name = "lblSideWidth";
            // 
            // btnInspectOnce
            // 
            resources.ApplyResources(this.btnInspectOnce, "btnInspectOnce");
            this.btnInspectOnce.Name = "btnInspectOnce";
            this.btnInspectOnce.UseVisualStyleBackColor = true;
            this.btnInspectOnce.Click += new System.EventHandler(this.btnInspectOnce_Click);
            // 
            // lblChippingTHS
            // 
            resources.ApplyResources(this.lblChippingTHS, "lblChippingTHS");
            this.lblChippingTHS.Name = "lblChippingTHS";
            // 
            // lblBaliTHS
            // 
            resources.ApplyResources(this.lblBaliTHS, "lblBaliTHS");
            this.lblBaliTHS.Name = "lblBaliTHS";
            // 
            // nudAreaChipping
            // 
            this.nudAreaChipping.DecimalPlaces = 2;
            this.nudAreaChipping.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            resources.ApplyResources(this.nudAreaChipping, "nudAreaChipping");
            this.nudAreaChipping.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nudAreaChipping.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudAreaChipping.Name = "nudAreaChipping";
            this.nudAreaChipping.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            // 
            // nudAreaBali
            // 
            this.nudAreaBali.DecimalPlaces = 2;
            this.nudAreaBali.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            resources.ApplyResources(this.nudAreaBali, "nudAreaBali");
            this.nudAreaBali.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nudAreaBali.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudAreaBali.Name = "nudAreaBali";
            this.nudAreaBali.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            // 
            // tlpMain
            // 
            resources.ApplyResources(this.tlpMain, "tlpMain");
            this.tlpMain.Controls.Add(this.hswin, 0, 0);
            this.tlpMain.Controls.Add(this.tlpRight, 1, 0);
            this.tlpMain.Name = "tlpMain";
            // 
            // tlpRight
            // 
            resources.ApplyResources(this.tlpRight, "tlpRight");
            this.tlpRight.Controls.Add(this.tlpStatus, 0, 0);
            this.tlpRight.Controls.Add(this.grbMain, 0, 3);
            this.tlpRight.Controls.Add(this.tlpCount, 0, 1);
            this.tlpRight.Controls.Add(this.tlpRecipe, 0, 2);
            this.tlpRight.Name = "tlpRight";
            // 
            // tlpStatus
            // 
            resources.ApplyResources(this.tlpStatus, "tlpStatus");
            this.tlpStatus.Controls.Add(this.lblResult, 1, 0);
            this.tlpStatus.Controls.Add(this.lblStatus, 0, 0);
            this.tlpStatus.Name = "tlpStatus";
            // 
            // lblResult
            // 
            resources.ApplyResources(this.lblResult, "lblResult");
            this.lblResult.BackColor = System.Drawing.SystemColors.Control;
            this.lblResult.ForeColor = System.Drawing.Color.White;
            this.lblResult.Name = "lblResult";
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.BackColor = System.Drawing.Color.Red;
            this.lblStatus.Name = "lblStatus";
            // 
            // grbMain
            // 
            this.grbMain.Controls.Add(this.groupBox1);
            this.grbMain.Controls.Add(this.grbComm);
            this.grbMain.Controls.Add(this.grbGeneralSettings);
            this.grbMain.Controls.Add(this.grbChipping);
            this.grbMain.Controls.Add(this.grbBali);
            this.grbMain.Controls.Add(this.btnInspectOnce);
            this.grbMain.Controls.Add(this.btnLoadImage);
            resources.ApplyResources(this.grbMain, "grbMain");
            this.grbMain.Name = "grbMain";
            this.grbMain.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkIsIDCompare);
            this.groupBox1.Controls.Add(this.label6);
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // chkIsIDCompare
            // 
            resources.ApplyResources(this.chkIsIDCompare, "chkIsIDCompare");
            this.chkIsIDCompare.Name = "chkIsIDCompare";
            this.chkIsIDCompare.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // grbComm
            // 
            this.grbComm.Controls.Add(this.lblPort);
            this.grbComm.Controls.Add(this.txtPort);
            this.grbComm.Controls.Add(this.txtPLCIP);
            this.grbComm.Controls.Add(this.lblPLCIP);
            this.grbComm.Controls.Add(this.label7);
            this.grbComm.Controls.Add(this.lblDevice);
            this.grbComm.Controls.Add(this.txtPCIP);
            this.grbComm.Controls.Add(this.lblPCIP);
            this.grbComm.Controls.Add(this.txtDevice);
            this.grbComm.Controls.Add(this.chkString);
            this.grbComm.Controls.Add(this.btnConnect);
            this.grbComm.Controls.Add(this.txtData);
            this.grbComm.Controls.Add(this.btnWrite);
            this.grbComm.Controls.Add(this.btnRead);
            resources.ApplyResources(this.grbComm, "grbComm");
            this.grbComm.Name = "grbComm";
            this.grbComm.TabStop = false;
            // 
            // lblPort
            // 
            resources.ApplyResources(this.lblPort, "lblPort");
            this.lblPort.Name = "lblPort";
            // 
            // txtPort
            // 
            resources.ApplyResources(this.txtPort, "txtPort");
            this.txtPort.Name = "txtPort";
            // 
            // txtPLCIP
            // 
            resources.ApplyResources(this.txtPLCIP, "txtPLCIP");
            this.txtPLCIP.Name = "txtPLCIP";
            // 
            // lblPLCIP
            // 
            resources.ApplyResources(this.lblPLCIP, "lblPLCIP");
            this.lblPLCIP.Name = "lblPLCIP";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // lblDevice
            // 
            resources.ApplyResources(this.lblDevice, "lblDevice");
            this.lblDevice.Name = "lblDevice";
            // 
            // txtPCIP
            // 
            resources.ApplyResources(this.txtPCIP, "txtPCIP");
            this.txtPCIP.Name = "txtPCIP";
            // 
            // lblPCIP
            // 
            resources.ApplyResources(this.lblPCIP, "lblPCIP");
            this.lblPCIP.Name = "lblPCIP";
            // 
            // txtDevice
            // 
            resources.ApplyResources(this.txtDevice, "txtDevice");
            this.txtDevice.Name = "txtDevice";
            // 
            // chkString
            // 
            resources.ApplyResources(this.chkString, "chkString");
            this.chkString.Name = "chkString";
            this.chkString.UseVisualStyleBackColor = true;
            // 
            // btnConnect
            // 
            resources.ApplyResources(this.btnConnect, "btnConnect");
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // txtData
            // 
            resources.ApplyResources(this.txtData, "txtData");
            this.txtData.Name = "txtData";
            // 
            // btnWrite
            // 
            resources.ApplyResources(this.btnWrite, "btnWrite");
            this.btnWrite.Name = "btnWrite";
            this.btnWrite.UseVisualStyleBackColor = true;
            this.btnWrite.Click += new System.EventHandler(this.btnWrite_Click);
            // 
            // btnRead
            // 
            resources.ApplyResources(this.btnRead, "btnRead");
            this.btnRead.Name = "btnRead";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // grbGeneralSettings
            // 
            this.grbGeneralSettings.Controls.Add(this.chkIsComm);
            this.grbGeneralSettings.Controls.Add(this.lblIsComm);
            this.grbGeneralSettings.Controls.Add(this.label3);
            this.grbGeneralSettings.Controls.Add(this.chkFlipCol);
            this.grbGeneralSettings.Controls.Add(this.chkFlipRow);
            this.grbGeneralSettings.Controls.Add(this.label1);
            this.grbGeneralSettings.Controls.Add(this.chkImageInvert);
            this.grbGeneralSettings.Controls.Add(this.nudPixelSize);
            this.grbGeneralSettings.Controls.Add(this.nudDistance);
            this.grbGeneralSettings.Controls.Add(this.lblPixelSize);
            this.grbGeneralSettings.Controls.Add(this.lblSideWidth);
            resources.ApplyResources(this.grbGeneralSettings, "grbGeneralSettings");
            this.grbGeneralSettings.Name = "grbGeneralSettings";
            this.grbGeneralSettings.TabStop = false;
            // 
            // chkIsComm
            // 
            resources.ApplyResources(this.chkIsComm, "chkIsComm");
            this.chkIsComm.Name = "chkIsComm";
            this.chkIsComm.UseVisualStyleBackColor = true;
            this.chkIsComm.CheckedChanged += new System.EventHandler(this.chkIsComm_CheckedChanged);
            // 
            // lblIsComm
            // 
            resources.ApplyResources(this.lblIsComm, "lblIsComm");
            this.lblIsComm.Name = "lblIsComm";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // chkFlipCol
            // 
            resources.ApplyResources(this.chkFlipCol, "chkFlipCol");
            this.chkFlipCol.Name = "chkFlipCol";
            this.chkFlipCol.UseVisualStyleBackColor = true;
            // 
            // chkFlipRow
            // 
            resources.ApplyResources(this.chkFlipRow, "chkFlipRow");
            this.chkFlipRow.Name = "chkFlipRow";
            this.chkFlipRow.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // chkImageInvert
            // 
            resources.ApplyResources(this.chkImageInvert, "chkImageInvert");
            this.chkImageInvert.Checked = true;
            this.chkImageInvert.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkImageInvert.Name = "chkImageInvert";
            this.chkImageInvert.UseVisualStyleBackColor = true;
            // 
            // nudPixelSize
            // 
            this.nudPixelSize.DecimalPlaces = 3;
            this.nudPixelSize.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            resources.ApplyResources(this.nudPixelSize, "nudPixelSize");
            this.nudPixelSize.Name = "nudPixelSize";
            this.nudPixelSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudDistance
            // 
            this.nudDistance.DecimalPlaces = 3;
            this.nudDistance.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            resources.ApplyResources(this.nudDistance, "nudDistance");
            this.nudDistance.Maximum = new decimal(new int[] {
            20000,
            0,
            0,
            0});
            this.nudDistance.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudDistance.Name = "nudDistance";
            this.nudDistance.Value = new decimal(new int[] {
            10700,
            0,
            0,
            0});
            // 
            // lblPixelSize
            // 
            resources.ApplyResources(this.lblPixelSize, "lblPixelSize");
            this.lblPixelSize.Name = "lblPixelSize";
            // 
            // grbChipping
            // 
            this.grbChipping.Controls.Add(this.tableLayoutPanel2);
            this.grbChipping.Controls.Add(this.chkChipEnable);
            this.grbChipping.Controls.Add(this.lblChippingTHS);
            this.grbChipping.Controls.Add(this.nudAreaChipping);
            resources.ApplyResources(this.grbChipping, "grbChipping");
            this.grbChipping.Name = "grbChipping";
            this.grbChipping.TabStop = false;
            // 
            // tableLayoutPanel2
            // 
            resources.ApplyResources(this.tableLayoutPanel2, "tableLayoutPanel2");
            this.tableLayoutPanel2.Controls.Add(this.label9, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.nudCornerRTMax, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.chkCornerChipLTEnable, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.chkCornerChipRTEnable, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.nudCornerLTMax, 2, 2);
            this.tableLayoutPanel2.Controls.Add(this.label5, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.chkCornerChipRBEnable, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label10, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.nudCornerRBMax, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.chkCornerChipLBEnable, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.label8, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.nudCornerLBMax, 2, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // nudCornerRTMax
            // 
            this.nudCornerRTMax.DecimalPlaces = 2;
            resources.ApplyResources(this.nudCornerRTMax, "nudCornerRTMax");
            this.nudCornerRTMax.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudCornerRTMax.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCornerRTMax.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudCornerRTMax.Name = "nudCornerRTMax";
            this.nudCornerRTMax.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // chkCornerChipLTEnable
            // 
            resources.ApplyResources(this.chkCornerChipLTEnable, "chkCornerChipLTEnable");
            this.chkCornerChipLTEnable.Name = "chkCornerChipLTEnable";
            this.chkCornerChipLTEnable.UseVisualStyleBackColor = true;
            // 
            // chkCornerChipRTEnable
            // 
            resources.ApplyResources(this.chkCornerChipRTEnable, "chkCornerChipRTEnable");
            this.chkCornerChipRTEnable.Name = "chkCornerChipRTEnable";
            this.chkCornerChipRTEnable.UseVisualStyleBackColor = true;
            // 
            // nudCornerLTMax
            // 
            this.nudCornerLTMax.DecimalPlaces = 2;
            resources.ApplyResources(this.nudCornerLTMax, "nudCornerLTMax");
            this.nudCornerLTMax.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudCornerLTMax.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCornerLTMax.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudCornerLTMax.Name = "nudCornerLTMax";
            this.nudCornerLTMax.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // chkCornerChipRBEnable
            // 
            resources.ApplyResources(this.chkCornerChipRBEnable, "chkCornerChipRBEnable");
            this.chkCornerChipRBEnable.Name = "chkCornerChipRBEnable";
            this.chkCornerChipRBEnable.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // nudCornerRBMax
            // 
            this.nudCornerRBMax.DecimalPlaces = 2;
            resources.ApplyResources(this.nudCornerRBMax, "nudCornerRBMax");
            this.nudCornerRBMax.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudCornerRBMax.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCornerRBMax.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudCornerRBMax.Name = "nudCornerRBMax";
            this.nudCornerRBMax.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // chkCornerChipLBEnable
            // 
            resources.ApplyResources(this.chkCornerChipLBEnable, "chkCornerChipLBEnable");
            this.chkCornerChipLBEnable.Name = "chkCornerChipLBEnable";
            this.chkCornerChipLBEnable.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // nudCornerLBMax
            // 
            this.nudCornerLBMax.DecimalPlaces = 2;
            resources.ApplyResources(this.nudCornerLBMax, "nudCornerLBMax");
            this.nudCornerLBMax.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudCornerLBMax.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCornerLBMax.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudCornerLBMax.Name = "nudCornerLBMax";
            this.nudCornerLBMax.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // chkChipEnable
            // 
            resources.ApplyResources(this.chkChipEnable, "chkChipEnable");
            this.chkChipEnable.Checked = true;
            this.chkChipEnable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkChipEnable.Name = "chkChipEnable";
            this.chkChipEnable.UseVisualStyleBackColor = true;
            this.chkChipEnable.CheckedChanged += new System.EventHandler(this.chkChipEnable_CheckedChanged);
            // 
            // grbBali
            // 
            this.grbBali.Controls.Add(this.chkBaliEnable);
            this.grbBali.Controls.Add(this.nudAreaBali);
            this.grbBali.Controls.Add(this.lblBaliTHS);
            resources.ApplyResources(this.grbBali, "grbBali");
            this.grbBali.Name = "grbBali";
            this.grbBali.TabStop = false;
            // 
            // chkBaliEnable
            // 
            resources.ApplyResources(this.chkBaliEnable, "chkBaliEnable");
            this.chkBaliEnable.Checked = true;
            this.chkBaliEnable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBaliEnable.Name = "chkBaliEnable";
            this.chkBaliEnable.UseVisualStyleBackColor = true;
            this.chkBaliEnable.CheckedChanged += new System.EventHandler(this.chkBaliEnable_CheckedChanged);
            // 
            // tlpCount
            // 
            resources.ApplyResources(this.tlpCount, "tlpCount");
            this.tlpCount.Controls.Add(this.tableLayoutPanel1, 1, 0);
            this.tlpCount.Controls.Add(this.label4, 0, 0);
            this.tlpCount.Controls.Add(this.btnReset, 2, 0);
            this.tlpCount.Name = "tlpCount";
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.lblYield, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblCount, 0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // lblYield
            // 
            resources.ApplyResources(this.lblYield, "lblYield");
            this.lblYield.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblYield.Name = "lblYield";
            // 
            // lblCount
            // 
            resources.ApplyResources(this.lblCount, "lblCount");
            this.lblCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCount.Name = "lblCount";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // btnReset
            // 
            resources.ApplyResources(this.btnReset, "btnReset");
            this.btnReset.Name = "btnReset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // tlpRecipe
            // 
            resources.ApplyResources(this.tlpRecipe, "tlpRecipe");
            this.tlpRecipe.Controls.Add(this.label2, 0, 0);
            this.tlpRecipe.Controls.Add(this.cmbRecipe, 1, 0);
            this.tlpRecipe.Controls.Add(this.btnSaveAs, 2, 0);
            this.tlpRecipe.Name = "tlpRecipe";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // cmbRecipe
            // 
            resources.ApplyResources(this.cmbRecipe, "cmbRecipe");
            this.cmbRecipe.FormattingEnabled = true;
            this.cmbRecipe.Name = "cmbRecipe";
            this.cmbRecipe.SelectedIndexChanged += new System.EventHandler(this.cmbRecipe_SelectedIndexChanged);
            this.cmbRecipe.Click += new System.EventHandler(this.cmbRecipe_Click);
            // 
            // btnSaveAs
            // 
            resources.ApplyResources(this.btnSaveAs, "btnSaveAs");
            this.btnSaveAs.Name = "btnSaveAs";
            this.btnSaveAs.UseVisualStyleBackColor = true;
            this.btnSaveAs.Click += new System.EventHandler(this.btnSaveAs_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 10000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // FormMain
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tlpMain);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.KeyPreview = true;
            this.Name = "FormMain";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAreaChipping)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAreaBali)).EndInit();
            this.tlpMain.ResumeLayout(false);
            this.tlpRight.ResumeLayout(false);
            this.tlpStatus.ResumeLayout(false);
            this.tlpStatus.PerformLayout();
            this.grbMain.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grbComm.ResumeLayout(false);
            this.grbComm.PerformLayout();
            this.grbGeneralSettings.ResumeLayout(false);
            this.grbGeneralSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPixelSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistance)).EndInit();
            this.grbChipping.ResumeLayout(false);
            this.grbChipping.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCornerRTMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCornerLTMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCornerRBMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCornerLBMax)).EndInit();
            this.grbBali.ResumeLayout(false);
            this.grbBali.PerformLayout();
            this.tlpCount.ResumeLayout(false);
            this.tlpCount.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tlpRecipe.ResumeLayout(false);
            this.tlpRecipe.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem systemToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logInToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem languageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem englishToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem chineeseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem informationToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStrip_Authority;
        private System.Windows.Forms.ToolStripStatusLabel toolStrip_AuthorityVal;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private HalconDotNet.HSmartWindowControl hswin;
        private System.Windows.Forms.ToolStripStatusLabel toolStrip_PixelPosition;
        private System.Windows.Forms.ToolStripStatusLabel toolStrip_PixelPosValue;
        private System.Windows.Forms.ToolStripStatusLabel toolStrip_Pixel;
        private System.Windows.Forms.ToolStripStatusLabel toolStrip_PixelValue;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel toolStrip_Grabber;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel4;
        private System.Windows.Forms.ToolStripStatusLabel toolStrip_Camera;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.ToolStripButton toolStripBtn_CamSetting;
        private System.Windows.Forms.ToolStripButton toolStripBtn_Live;
        private System.Windows.Forms.ToolStripButton toolStripBtn_Stop;
        private System.Windows.Forms.ToolStripButton toolStripBtn_SoftTrig;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.Label lblSideWidth;
        private System.Windows.Forms.Button btnInspectOnce;
        private System.Windows.Forms.Label lblChippingTHS;
        private System.Windows.Forms.Label lblBaliTHS;
        private System.Windows.Forms.NumericUpDown nudAreaChipping;
        private System.Windows.Forms.NumericUpDown nudAreaBali;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpRight;
        private System.Windows.Forms.TableLayoutPanel tlpStatus;
        private System.Windows.Forms.GroupBox grbMain;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.NumericUpDown nudPixelSize;
        private System.Windows.Forms.Label lblPixelSize;
        private System.Windows.Forms.NumericUpDown nudDistance;
        private System.Windows.Forms.GroupBox grbBali;
        private System.Windows.Forms.GroupBox grbChipping;
        private System.Windows.Forms.CheckBox chkChipEnable;
        private System.Windows.Forms.CheckBox chkBaliEnable;
        private System.Windows.Forms.TableLayoutPanel tlpCount;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnReset;
    private System.Windows.Forms.ToolStripLabel toolStripLabel1;
    private System.Windows.Forms.ToolStripTextBox tsstxtID;
    private System.Windows.Forms.ToolStripLabel toolStripLabel2;
    private System.Windows.Forms.ToolStripTextBox tsstxtSN;
    private System.Windows.Forms.ToolStripTextBox tsstxtIsMatch;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudCornerLTMax;
        private System.Windows.Forms.CheckBox chkImageInvert;
        private System.Windows.Forms.TableLayoutPanel tlpRecipe;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbRecipe;
        private System.Windows.Forms.Button btnSaveAs;
        private System.Windows.Forms.GroupBox grbGeneralSettings;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkFlipRow;
        private System.Windows.Forms.CheckBox chkFlipCol;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDevice;
        private System.Windows.Forms.Button btnWrite;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.TextBox txtData;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.GroupBox grbComm;
        private System.Windows.Forms.Label lblPCIP;
        private System.Windows.Forms.TextBox txtPCIP;
        private System.Windows.Forms.CheckBox chkString;
        private System.Windows.Forms.Label lblDevice;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtPLCIP;
        private System.Windows.Forms.Label lblPLCIP;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblIsComm;
        private System.Windows.Forms.CheckBox chkIsComm;
      private System.Windows.Forms.CheckBox chkIsIDCompare;
      private System.Windows.Forms.Label label6;
      private System.Windows.Forms.GroupBox groupBox1;
      private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
      private System.Windows.Forms.Label lblYield;
      private System.Windows.Forms.Label label10;
      private System.Windows.Forms.NumericUpDown nudCornerRBMax;
      private System.Windows.Forms.Label label9;
      private System.Windows.Forms.NumericUpDown nudCornerRTMax;
      private System.Windows.Forms.Label label8;
      private System.Windows.Forms.NumericUpDown nudCornerLBMax;
      private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
      private System.Windows.Forms.CheckBox chkCornerChipRBEnable;
      private System.Windows.Forms.CheckBox chkCornerChipLBEnable;
      private System.Windows.Forms.CheckBox chkCornerChipLTEnable;
      private System.Windows.Forms.CheckBox chkCornerChipRTEnable;
      private System.Windows.Forms.Timer timer1;
   }
}

