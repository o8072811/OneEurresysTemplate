
namespace OneEuresysTemplate
{
    partial class FormSystemSettings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
         this.txtSavingFolder = new System.Windows.Forms.TextBox();
         this.btnSelectFolder = new System.Windows.Forms.Button();
         this.cmbOriCompressionFormat = new System.Windows.Forms.ComboBox();
         this.btnOK = new System.Windows.Forms.Button();
         this.btnOriCompression = new System.Windows.Forms.Label();
         this.lblSavePath = new System.Windows.Forms.Label();
         this.label1 = new System.Windows.Forms.Label();
         this.nudImageNum = new System.Windows.Forms.NumericUpDown();
         this.btnDrawCompression = new System.Windows.Forms.Label();
         this.cmbDrawCompressionFormat = new System.Windows.Forms.ComboBox();
         ((System.ComponentModel.ISupportInitialize)(this.nudImageNum)).BeginInit();
         this.SuspendLayout();
         // 
         // txtSavingFolder
         // 
         this.txtSavingFolder.Enabled = false;
         this.txtSavingFolder.Location = new System.Drawing.Point(89, 12);
         this.txtSavingFolder.Name = "txtSavingFolder";
         this.txtSavingFolder.ReadOnly = true;
         this.txtSavingFolder.Size = new System.Drawing.Size(225, 22);
         this.txtSavingFolder.TabIndex = 0;
         // 
         // btnSelectFolder
         // 
         this.btnSelectFolder.Location = new System.Drawing.Point(320, 12);
         this.btnSelectFolder.Name = "btnSelectFolder";
         this.btnSelectFolder.Size = new System.Drawing.Size(36, 22);
         this.btnSelectFolder.TabIndex = 1;
         this.btnSelectFolder.Text = "...";
         this.btnSelectFolder.UseVisualStyleBackColor = true;
         this.btnSelectFolder.Click += new System.EventHandler(this.btnSelectFolder_Click);
         // 
         // cmbOriCompressionFormat
         // 
         this.cmbOriCompressionFormat.FormattingEnabled = true;
         this.cmbOriCompressionFormat.Items.AddRange(new object[] {
            "bmp",
            "jpeg 100",
            "jpeg 80",
            "jpeg 60",
            "jpeg 40",
            "jpeg 20"});
         this.cmbOriCompressionFormat.Location = new System.Drawing.Point(89, 51);
         this.cmbOriCompressionFormat.Name = "cmbOriCompressionFormat";
         this.cmbOriCompressionFormat.Size = new System.Drawing.Size(267, 20);
         this.cmbOriCompressionFormat.TabIndex = 2;
         // 
         // btnOK
         // 
         this.btnOK.Location = new System.Drawing.Point(283, 116);
         this.btnOK.Name = "btnOK";
         this.btnOK.Size = new System.Drawing.Size(73, 22);
         this.btnOK.TabIndex = 3;
         this.btnOK.Text = "確定";
         this.btnOK.UseVisualStyleBackColor = true;
         this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
         // 
         // btnOriCompression
         // 
         this.btnOriCompression.AutoSize = true;
         this.btnOriCompression.Location = new System.Drawing.Point(6, 54);
         this.btnOriCompression.Name = "btnOriCompression";
         this.btnOriCompression.Size = new System.Drawing.Size(77, 12);
         this.btnOriCompression.TabIndex = 4;
         this.btnOriCompression.Text = "原圖壓縮格式";
         // 
         // lblSavePath
         // 
         this.lblSavePath.AutoSize = true;
         this.lblSavePath.Location = new System.Drawing.Point(19, 17);
         this.lblSavePath.Name = "lblSavePath";
         this.lblSavePath.Size = new System.Drawing.Size(53, 12);
         this.lblSavePath.TabIndex = 5;
         this.lblSavePath.Text = "存檔路徑";
         // 
         // label1
         // 
         this.label1.AutoSize = true;
         this.label1.Location = new System.Drawing.Point(19, 119);
         this.label1.Name = "label1";
         this.label1.Size = new System.Drawing.Size(53, 12);
         this.label1.TabIndex = 6;
         this.label1.Text = "存圖張數";
         // 
         // nudImageNum
         // 
         this.nudImageNum.Location = new System.Drawing.Point(89, 116);
         this.nudImageNum.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
         this.nudImageNum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
         this.nudImageNum.Name = "nudImageNum";
         this.nudImageNum.Size = new System.Drawing.Size(97, 22);
         this.nudImageNum.TabIndex = 7;
         this.nudImageNum.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
         // 
         // btnDrawCompression
         // 
         this.btnDrawCompression.AutoSize = true;
         this.btnDrawCompression.Location = new System.Drawing.Point(6, 80);
         this.btnDrawCompression.Name = "btnDrawCompression";
         this.btnDrawCompression.Size = new System.Drawing.Size(77, 12);
         this.btnDrawCompression.TabIndex = 9;
         this.btnDrawCompression.Text = "繪圖壓縮格式";
         // 
         // cmbDrawCompressionFormat
         // 
         this.cmbDrawCompressionFormat.FormattingEnabled = true;
         this.cmbDrawCompressionFormat.Items.AddRange(new object[] {
            "bmp",
            "jpeg 100",
            "jpeg 80",
            "jpeg 60",
            "jpeg 40",
            "jpeg 20"});
         this.cmbDrawCompressionFormat.Location = new System.Drawing.Point(89, 77);
         this.cmbDrawCompressionFormat.Name = "cmbDrawCompressionFormat";
         this.cmbDrawCompressionFormat.Size = new System.Drawing.Size(267, 20);
         this.cmbDrawCompressionFormat.TabIndex = 8;
         // 
         // FormSystemSettings
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(370, 150);
         this.Controls.Add(this.btnDrawCompression);
         this.Controls.Add(this.cmbDrawCompressionFormat);
         this.Controls.Add(this.nudImageNum);
         this.Controls.Add(this.label1);
         this.Controls.Add(this.lblSavePath);
         this.Controls.Add(this.btnOriCompression);
         this.Controls.Add(this.btnOK);
         this.Controls.Add(this.cmbOriCompressionFormat);
         this.Controls.Add(this.btnSelectFolder);
         this.Controls.Add(this.txtSavingFolder);
         this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
         this.Name = "FormSystemSettings";
         this.Text = "存圖設定";
         ((System.ComponentModel.ISupportInitialize)(this.nudImageNum)).EndInit();
         this.ResumeLayout(false);
         this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSavingFolder;
        private System.Windows.Forms.Button btnSelectFolder;
        private System.Windows.Forms.ComboBox cmbOriCompressionFormat;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label btnOriCompression;
        private System.Windows.Forms.Label lblSavePath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudImageNum;
      private System.Windows.Forms.Label btnDrawCompression;
      private System.Windows.Forms.ComboBox cmbDrawCompressionFormat;
   }
}