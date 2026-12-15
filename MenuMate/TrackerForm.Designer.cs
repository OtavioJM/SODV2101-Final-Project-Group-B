namespace MenuMate
{
    partial class TrackerForm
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
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblOrderNum = new Label();
            lblSeparate = new Label();
            lblMenuMate = new Label();
            timerTrack = new System.Windows.Forms.Timer(components);
            lblStatus = new Label();
            trackerBar = new LiveTrackerBar();
            lblReadyIn = new Label();
            trackerCirclePreparing = new TrackerCircle();
            btnClose = new Button();
            trackerCircleReceived = new TrackerCircle();
            trackerCircleReady = new TrackerCircle();
            trackerCirclePickedUp = new TrackerCircle();
            flwPnlReceipt = new FlowLayoutPanel();
            lblReceipt = new Label();
            lblLastUpdated = new Label();
            lblStage1 = new Label();
            lblStage2 = new Label();
            lblStage3 = new Label();
            lblStage4 = new Label();
            pnlHeader.SuspendLayout();
            flwPnlReceipt.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(47, 107, 79);
            pnlHeader.Controls.Add(lblOrderNum);
            pnlHeader.Controls.Add(lblSeparate);
            pnlHeader.Controls.Add(lblMenuMate);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(742, 50);
            pnlHeader.TabIndex = 1;
            // 
            // lblOrderNum
            // 
            lblOrderNum.AutoSize = true;
            lblOrderNum.Font = new Font("Segoe UI Semilight", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOrderNum.ForeColor = SystemColors.Control;
            lblOrderNum.Location = new Point(115, 13);
            lblOrderNum.Name = "lblOrderNum";
            lblOrderNum.Size = new Size(180, 23);
            lblOrderNum.TabIndex = 2;
            lblOrderNum.Text = "Order #[orderNumber]";
            lblOrderNum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSeparate
            // 
            lblSeparate.AutoSize = true;
            lblSeparate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSeparate.ForeColor = SystemColors.Control;
            lblSeparate.Location = new Point(103, 13);
            lblSeparate.Name = "lblSeparate";
            lblSeparate.Size = new Size(16, 23);
            lblSeparate.TabIndex = 1;
            lblSeparate.Text = "|";
            // 
            // lblMenuMate
            // 
            lblMenuMate.AutoSize = true;
            lblMenuMate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMenuMate.ForeColor = SystemColors.Control;
            lblMenuMate.Location = new Point(12, 13);
            lblMenuMate.Name = "lblMenuMate";
            lblMenuMate.Size = new Size(96, 23);
            lblMenuMate.TabIndex = 0;
            lblMenuMate.Text = "MenuMate";
            lblMenuMate.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timerTrack
            // 
            timerTrack.Interval = 3000;
            timerTrack.Tick += timerTrack_Tick;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(229, 98);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(278, 41);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "[Status Goes Here]";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // trackerBar
            // 
            trackerBar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            trackerBar.Location = new Point(95, 257);
            trackerBar.Name = "trackerBar";
            trackerBar.Size = new Size(555, 21);
            trackerBar.TabIndex = 5;
            // 
            // lblReadyIn
            // 
            lblReadyIn.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblReadyIn.AutoSize = true;
            lblReadyIn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReadyIn.ForeColor = Color.FromArgb(232, 131, 58);
            lblReadyIn.Location = new Point(257, 139);
            lblReadyIn.Name = "lblReadyIn";
            lblReadyIn.Size = new Size(218, 23);
            lblReadyIn.TabIndex = 7;
            lblReadyIn.Text = "Ready in about N minutes";
            // 
            // trackerCirclePreparing
            // 
            trackerCirclePreparing.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            trackerCirclePreparing.Location = new Point(214, 193);
            trackerCirclePreparing.Name = "trackerCirclePreparing";
            trackerCirclePreparing.Size = new Size(35, 35);
            trackerCirclePreparing.TabIndex = 8;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.BackColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.FromArgb(232, 131, 58);
            btnClose.Location = new Point(565, 392);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(165, 29);
            btnClose.TabIndex = 9;
            btnClose.Text = "Back to Menu";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // trackerCircleReceived
            // 
            trackerCircleReceived.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            trackerCircleReceived.Location = new Point(82, 193);
            trackerCircleReceived.Name = "trackerCircleReceived";
            trackerCircleReceived.Size = new Size(35, 35);
            trackerCircleReceived.TabIndex = 10;
            trackerCircleReceived.Text = "trackerCirclePreparing";
            // 
            // trackerCircleReady
            // 
            trackerCircleReady.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            trackerCircleReady.Location = new Point(491, 193);
            trackerCircleReady.Name = "trackerCircleReady";
            trackerCircleReady.Size = new Size(35, 35);
            trackerCircleReady.TabIndex = 11;
            // 
            // trackerCirclePickedUp
            // 
            trackerCirclePickedUp.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            trackerCirclePickedUp.Location = new Point(632, 193);
            trackerCirclePickedUp.Name = "trackerCirclePickedUp";
            trackerCirclePickedUp.Size = new Size(35, 35);
            trackerCirclePickedUp.TabIndex = 12;
            // 
            // flwPnlReceipt
            // 
            flwPnlReceipt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            flwPnlReceipt.AutoScroll = true;
            flwPnlReceipt.BackColor = SystemColors.ControlLightLight;
            flwPnlReceipt.Controls.Add(lblReceipt);
            flwPnlReceipt.Location = new Point(0, 284);
            flwPnlReceipt.Name = "flwPnlReceipt";
            flwPnlReceipt.Size = new Size(327, 149);
            flwPnlReceipt.TabIndex = 13;
            // 
            // lblReceipt
            // 
            lblReceipt.AutoSize = true;
            lblReceipt.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReceipt.Location = new Point(3, 0);
            lblReceipt.Name = "lblReceipt";
            lblReceipt.Size = new Size(72, 20);
            lblReceipt.TabIndex = 0;
            lblReceipt.Text = "Receipt";
            // 
            // lblLastUpdated
            // 
            lblLastUpdated.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblLastUpdated.AutoSize = true;
            lblLastUpdated.BackColor = Color.Silver;
            lblLastUpdated.Location = new Point(565, 369);
            lblLastUpdated.Name = "lblLastUpdated";
            lblLastUpdated.Size = new Size(165, 20);
            lblLastUpdated.TabIndex = 14;
            lblLastUpdated.Text = "Last updated h:mm:ss tt";
            // 
            // lblStage1
            // 
            lblStage1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblStage1.AutoSize = true;
            lblStage1.Location = new Point(66, 232);
            lblStage1.Name = "lblStage1";
            lblStage1.Size = new Size(69, 20);
            lblStage1.TabIndex = 15;
            lblStage1.Text = "Received";
            // 
            // lblStage2
            // 
            lblStage2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblStage2.AutoSize = true;
            lblStage2.Location = new Point(196, 232);
            lblStage2.Name = "lblStage2";
            lblStage2.Size = new Size(73, 20);
            lblStage2.TabIndex = 16;
            lblStage2.Text = "Preparing";
            // 
            // lblStage3
            // 
            lblStage3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblStage3.AutoSize = true;
            lblStage3.Location = new Point(484, 232);
            lblStage3.Name = "lblStage3";
            lblStage3.Size = new Size(50, 20);
            lblStage3.TabIndex = 17;
            lblStage3.Text = "Ready";
            // 
            // lblStage4
            // 
            lblStage4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lblStage4.AutoSize = true;
            lblStage4.Location = new Point(614, 232);
            lblStage4.Name = "lblStage4";
            lblStage4.Size = new Size(75, 20);
            lblStage4.TabIndex = 18;
            lblStage4.Text = "Picked Up";
            // 
            // TrackerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 433);
            Controls.Add(lblStage4);
            Controls.Add(lblStage3);
            Controls.Add(lblStage2);
            Controls.Add(lblStage1);
            Controls.Add(lblLastUpdated);
            Controls.Add(flwPnlReceipt);
            Controls.Add(trackerCirclePickedUp);
            Controls.Add(trackerCircleReady);
            Controls.Add(trackerCircleReceived);
            Controls.Add(btnClose);
            Controls.Add(trackerCirclePreparing);
            Controls.Add(lblReadyIn);
            Controls.Add(trackerBar);
            Controls.Add(lblStatus);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(760, 480);
            Name = "TrackerForm";
            Text = "TrackerForm";
            FormClosing += TrackerForm_FormClosing;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            flwPnlReceipt.ResumeLayout(false);
            flwPnlReceipt.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblOrderNum;
        private Label lblSeparate;
        private Label lblMenuMate;
        private System.Windows.Forms.Timer timerTrack;
        private Label lblStatus;
        private LiveTrackerBar trackerBar;
        private Label lblReadyIn;
        private TrackerCircle trackerCirclePreparing;
        private Button btnClose;
        private TrackerCircle trackerCircleReceived;
        private TrackerCircle trackerCircleReady;
        private TrackerCircle trackerCirclePickedUp;
        private FlowLayoutPanel flwPnlReceipt;
        private Label lblReceipt;
        private Label lblLastUpdated;
        private Label lblStage1;
        private Label lblStage2;
        private Label lblStage3;
        private Label lblStage4;
    }
}