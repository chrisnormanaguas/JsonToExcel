namespace JsonToExcel
{
    partial class JsonToExcel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JsonToExcel));
            label1 = new Label();
            txtRootFolder = new TextBox();
            btnBrowse = new Button();
            btnConvert = new Button();
            progressBar = new ProgressBar();
            lstLog = new ListBox();
            statusStrip1 = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 9.900001F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, 11);
            label1.Margin = new Padding(1, 0, 1, 0);
            label1.Name = "label1";
            label1.Size = new Size(90, 17);
            label1.TabIndex = 0;
            label1.Text = "Source Path:";
            // 
            // txtRootFolder
            // 
            txtRootFolder.BorderStyle = BorderStyle.FixedSingle;
            txtRootFolder.Font = new Font("Microsoft Sans Serif", 9.900001F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRootFolder.Location = new Point(101, 10);
            txtRootFolder.Margin = new Padding(1);
            txtRootFolder.Name = "txtRootFolder";
            txtRootFolder.ReadOnly = true;
            txtRootFolder.Size = new Size(219, 22);
            txtRootFolder.TabIndex = 1;
            txtRootFolder.TabStop = false;
            // 
            // btnBrowse
            // 
            btnBrowse.Font = new Font("Microsoft Sans Serif", 9.900001F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBrowse.Location = new Point(327, 6);
            btnBrowse.Margin = new Padding(1);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(149, 25);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnConvert
            // 
            btnConvert.Font = new Font("Microsoft Sans Serif", 9.900001F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConvert.Location = new Point(478, 6);
            btnConvert.Margin = new Padding(1);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(149, 25);
            btnConvert.TabIndex = 3;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(17, 40);
            progressBar.Margin = new Padding(1);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(610, 24);
            progressBar.TabIndex = 4;
            // 
            // lstLog
            // 
            lstLog.Font = new Font("Microsoft Sans Serif", 9.900001F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstLog.FormattingEnabled = true;
            lstLog.HorizontalScrollbar = true;
            lstLog.Location = new Point(17, 66);
            lstLog.Margin = new Padding(1);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(613, 292);
            lstLog.TabIndex = 5;
            lstLog.KeyDown += lstLog_KeyDown;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(40, 40);
            statusStrip1.Items.AddRange(new ToolStripItem[] { statusLabel });
            statusStrip1.Location = new Point(0, 372);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(0, 0, 6, 0);
            statusStrip1.Size = new Size(644, 22);
            statusStrip1.TabIndex = 6;
            statusStrip1.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(0, 0);
            // 
            // JsonToExcel
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(644, 394);
            Controls.Add(statusStrip1);
            Controls.Add(lstLog);
            Controls.Add(progressBar);
            Controls.Add(btnConvert);
            Controls.Add(btnBrowse);
            Controls.Add(txtRootFolder);
            Controls.Add(label1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(1);
            MaximizeBox = false;
            Name = "JsonToExcel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Json File To Excel File Converter";
            Load += JsonToExcel_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRootFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}

