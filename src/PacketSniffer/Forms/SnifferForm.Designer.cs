using PacketSniffer.Resources;

namespace PacketSniffer.Forms
{
    partial class SnifferForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel cardPanel;

        private Label filterLabel;
        private ComboBox protocolFilterCombo;
        private Button summaryButton;
        private Button startStopButton;
        private Button backButton;

        private TabControl mainTabControl;
        private TabPage packetsTabPage;
        private TabPage flowsTabPage;

        private DataGridView logsGrid;
        private DataGridView flowsGrid;

        private TreeView detailsTreeView;
        private Label detailsLabel;

        private DataGridViewTextBoxColumn TimeColumn;
        private DataGridViewTextBoxColumn ProtocolColumn;
        private DataGridViewTextBoxColumn SourceColumn;
        private DataGridViewTextBoxColumn DestinationColumn;
        private DataGridViewTextBoxColumn InfoColumn;

        private DataGridViewTextBoxColumn FlowLabelColumn;
        private DataGridViewTextBoxColumn FlowSourceColumn;
        private DataGridViewTextBoxColumn FlowDestinationColumn;
        private DataGridViewTextBoxColumn FlowPacketCountColumn;
        private DataGridViewTextBoxColumn FlowFirstSeenColumn;
        private DataGridViewTextBoxColumn FlowLastSeenColumn;
        private DataGridViewTextBoxColumn FlowDurationColumn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            cardPanel = new Panel();
            filterLabel = new Label();
            protocolFilterCombo = new ComboBox();
            summaryButton = new Button();
            startStopButton = new Button();
            backButton = new Button();
            mainTabControl = new TabControl();
            packetsTabPage = new TabPage();
            logsGrid = new DataGridView();
            TimeColumn = new DataGridViewTextBoxColumn();
            ProtocolColumn = new DataGridViewTextBoxColumn();
            SourceColumn = new DataGridViewTextBoxColumn();
            DestinationColumn = new DataGridViewTextBoxColumn();
            InfoColumn = new DataGridViewTextBoxColumn();
            flowsTabPage = new TabPage();
            flowsGrid = new DataGridView();
            FlowLabelColumn = new DataGridViewTextBoxColumn();
            FlowSourceColumn = new DataGridViewTextBoxColumn();
            FlowDestinationColumn = new DataGridViewTextBoxColumn();
            FlowPacketCountColumn = new DataGridViewTextBoxColumn();
            FlowFirstSeenColumn = new DataGridViewTextBoxColumn();
            FlowLastSeenColumn = new DataGridViewTextBoxColumn();
            FlowDurationColumn = new DataGridViewTextBoxColumn();
            detailsLabel = new Label();
            detailsTreeView = new TreeView();
            cardPanel.SuspendLayout();
            mainTabControl.SuspendLayout();
            packetsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logsGrid).BeginInit();
            flowsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)flowsGrid).BeginInit();
            SuspendLayout();

            // 
            // cardPanel
            // 
            cardPanel.BackColor = Color.White;
            cardPanel.Controls.Add(filterLabel);
            cardPanel.Controls.Add(protocolFilterCombo);
            cardPanel.Controls.Add(summaryButton);
            cardPanel.Controls.Add(startStopButton);
            cardPanel.Controls.Add(backButton);
            cardPanel.Controls.Add(mainTabControl);
            cardPanel.Controls.Add(detailsLabel);
            cardPanel.Controls.Add(detailsTreeView);
            cardPanel.Location = new Point(40, 35);
            cardPanel.Name = "cardPanel";
            cardPanel.Size = new Size(980, 650);
            cardPanel.TabIndex = 0;

            // 
            // filterLabel
            // 
            filterLabel.AutoSize = true;
            filterLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            filterLabel.ForeColor = Color.FromArgb(75, 85, 99);
            filterLabel.Location = new Point(30, 20);
            filterLabel.Name = "filterLabel";
            filterLabel.Size = new Size(54, 15);
            filterLabel.TabIndex = 4;
            filterLabel.Text = SnifferLabels.Protocol;

            // 
            // protocolFilterCombo
            // 
            protocolFilterCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            protocolFilterCombo.Font = new Font("Segoe UI", 9F);
            protocolFilterCombo.Location = new Point(30, 42);
            protocolFilterCombo.Name = "protocolFilterCombo";
            protocolFilterCombo.Size = new Size(130, 23);
            protocolFilterCombo.TabIndex = 5;
            protocolFilterCombo.SelectedIndexChanged += protocolFilterCombo_SelectedIndexChanged;

            // 
            // summaryButton
            // 
            summaryButton.BackColor = Color.White;
            summaryButton.Cursor = Cursors.Hand;
            summaryButton.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            summaryButton.FlatStyle = FlatStyle.Flat;
            summaryButton.Font = new Font("Segoe UI Emoji", 10F);
            summaryButton.Location = new Point(173, 20);
            summaryButton.Name = "summaryButton";
            summaryButton.Size = new Size(47, 45);
            summaryButton.TabIndex = 8;
            summaryButton.UseVisualStyleBackColor = false;
            summaryButton.Click += summaryButton_Click;

            // 
            // startStopButton
            // 
            startStopButton.BackColor = Color.FromArgb(37, 99, 235);
            startStopButton.FlatAppearance.BorderSize = 0;
            startStopButton.FlatStyle = FlatStyle.Flat;
            startStopButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            startStopButton.ForeColor = Color.White;
            startStopButton.Location = new Point(757, 20);
            startStopButton.Name = "startStopButton";
            startStopButton.Size = new Size(90, 45);
            startStopButton.TabIndex = 0;
            startStopButton.Text = SnifferLabels.StartButton;
            startStopButton.UseVisualStyleBackColor = false;
            startStopButton.Click += startStopButton_Click;

            // 
            // backButton
            // 
            backButton.BackColor = Color.White;
            backButton.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            backButton.ForeColor = Color.Black;
            backButton.Location = new Point(853, 20);
            backButton.Name = "backButton";
            backButton.Size = new Size(90, 45);
            backButton.TabIndex = 7;
            backButton.Text = SnifferLabels.BackButton;
            backButton.UseVisualStyleBackColor = false;
            backButton.Click += backButton_Click;

            // 
            // mainTabControl
            // 
            mainTabControl.Controls.Add(packetsTabPage);
            mainTabControl.Controls.Add(flowsTabPage);
            mainTabControl.Location = new Point(30, 80);
            mainTabControl.Name = "mainTabControl";
            mainTabControl.SelectedIndex = 0;
            mainTabControl.Size = new Size(920, 388);
            mainTabControl.TabIndex = 6;
            mainTabControl.SelectedIndexChanged += mainTabControl_SelectedIndexChanged;

            // 
            // packetsTabPage
            // 
            packetsTabPage.Controls.Add(logsGrid);
            packetsTabPage.Location = new Point(4, 24);
            packetsTabPage.Name = "packetsTabPage";
            packetsTabPage.Padding = new Padding(3);
            packetsTabPage.Size = new Size(912, 360);
            packetsTabPage.TabIndex = 0;
            packetsTabPage.Text = SnifferLabels.TabPackets;
            packetsTabPage.UseVisualStyleBackColor = true;

            // 
            // logsGrid
            // 
            logsGrid.AllowUserToAddRows = false;
            logsGrid.AllowUserToDeleteRows = false;
            logsGrid.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            logsGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            logsGrid.BackgroundColor = Color.White;
            logsGrid.BorderStyle = BorderStyle.None;
            logsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            logsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(75, 85, 99);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(75, 85, 99);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            logsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            logsGrid.ColumnHeadersHeight = 38;
            logsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            logsGrid.Columns.AddRange(new DataGridViewColumn[] { TimeColumn, ProtocolColumn, SourceColumn, DestinationColumn, InfoColumn });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 64, 175);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            logsGrid.DefaultCellStyle = dataGridViewCellStyle3;
            logsGrid.Dock = DockStyle.Fill;
            logsGrid.EnableHeadersVisualStyles = false;
            logsGrid.GridColor = Color.FromArgb(229, 231, 235);
            logsGrid.Location = new Point(3, 3);
            logsGrid.MultiSelect = false;
            logsGrid.Name = "logsGrid";
            logsGrid.ReadOnly = true;
            logsGrid.RowHeadersVisible = false;
            logsGrid.RowTemplate.Height = 34;
            logsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            logsGrid.Size = new Size(906, 354);
            logsGrid.TabIndex = 1;
            logsGrid.CellClick += logsGrid_CellClick;

            // 
            // TimeColumn
            // 
            TimeColumn.HeaderText = SnifferLabels.Time;
            TimeColumn.Name = "TimeColumn";
            TimeColumn.ReadOnly = true;
            TimeColumn.Width = 110;

            // 
            // ProtocolColumn
            // 
            ProtocolColumn.HeaderText = SnifferLabels.Protocol;
            ProtocolColumn.Name = "ProtocolColumn";
            ProtocolColumn.ReadOnly = true;
            ProtocolColumn.Width = 120;

            // 
            // SourceColumn
            // 
            SourceColumn.HeaderText = SnifferLabels.IpSource;
            SourceColumn.Name = "SourceColumn";
            SourceColumn.ReadOnly = true;
            SourceColumn.Width = 170;

            // 
            // DestinationColumn
            // 
            DestinationColumn.HeaderText = SnifferLabels.IpDestination;
            DestinationColumn.Name = "DestinationColumn";
            DestinationColumn.ReadOnly = true;
            DestinationColumn.Width = 170;

            // 
            // InfoColumn
            // 
            InfoColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            InfoColumn.HeaderText = SnifferLabels.Information;
            InfoColumn.Name = "InfoColumn";
            InfoColumn.ReadOnly = true;

            // 
            // flowsTabPage
            // 
            flowsTabPage.Controls.Add(flowsGrid);
            flowsTabPage.Location = new Point(4, 24);
            flowsTabPage.Name = "flowsTabPage";
            flowsTabPage.Padding = new Padding(3);
            flowsTabPage.Size = new Size(912, 360);
            flowsTabPage.TabIndex = 1;
            flowsTabPage.Text = SnifferLabels.TabFlows;
            flowsTabPage.UseVisualStyleBackColor = true;

            // 
            // flowsGrid
            // 
            flowsGrid.AllowUserToAddRows = false;
            flowsGrid.AllowUserToDeleteRows = false;
            flowsGrid.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(249, 250, 251);
            flowsGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            flowsGrid.BackgroundColor = Color.White;
            flowsGrid.BorderStyle = BorderStyle.None;
            flowsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            flowsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(75, 85, 99);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(75, 85, 99);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            flowsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            flowsGrid.ColumnHeadersHeight = 38;
            flowsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            flowsGrid.Columns.AddRange(new DataGridViewColumn[] { FlowLabelColumn, FlowSourceColumn, FlowDestinationColumn, FlowPacketCountColumn, FlowFirstSeenColumn, FlowLastSeenColumn, FlowDurationColumn });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(30, 64, 175);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            flowsGrid.DefaultCellStyle = dataGridViewCellStyle6;
            flowsGrid.Dock = DockStyle.Fill;
            flowsGrid.EnableHeadersVisualStyles = false;
            flowsGrid.GridColor = Color.FromArgb(229, 231, 235);
            flowsGrid.Location = new Point(3, 3);
            flowsGrid.MultiSelect = false;
            flowsGrid.Name = "flowsGrid";
            flowsGrid.ReadOnly = true;
            flowsGrid.RowHeadersVisible = false;
            flowsGrid.RowTemplate.Height = 34;
            flowsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            flowsGrid.Size = new Size(906, 354);
            flowsGrid.TabIndex = 0;

            // 
            // FlowLabelColumn
            // 
            FlowLabelColumn.HeaderText = SnifferLabels.FlowLabelColumn;
            FlowLabelColumn.Name = "FlowLabelColumn";
            FlowLabelColumn.ReadOnly = true;
            FlowLabelColumn.Width = 120;

            // 
            // FlowSourceColumn
            // 
            FlowSourceColumn.HeaderText = SnifferLabels.IpSource;
            FlowSourceColumn.Name = "FlowSourceColumn";
            FlowSourceColumn.ReadOnly = true;
            FlowSourceColumn.Width = 180;

            // 
            // FlowDestinationColumn
            // 
            FlowDestinationColumn.HeaderText = SnifferLabels.IpDestination;
            FlowDestinationColumn.Name = "FlowDestinationColumn";
            FlowDestinationColumn.ReadOnly = true;
            FlowDestinationColumn.Width = 180;

            // 
            // FlowPacketCountColumn
            // 
            FlowPacketCountColumn.HeaderText = SnifferLabels.PacketCount;
            FlowPacketCountColumn.Name = "FlowPacketCountColumn";
            FlowPacketCountColumn.ReadOnly = true;
            FlowPacketCountColumn.Width = 80;

            // 
            // FlowFirstSeenColumn
            // 
            FlowFirstSeenColumn.HeaderText = SnifferLabels.FirstSeen;
            FlowFirstSeenColumn.Name = "FlowFirstSeenColumn";
            FlowFirstSeenColumn.ReadOnly = true;

            // 
            // FlowLastSeenColumn
            // 
            FlowLastSeenColumn.HeaderText = SnifferLabels.LastSeen;
            FlowLastSeenColumn.Name = "FlowLastSeenColumn";
            FlowLastSeenColumn.ReadOnly = true;

            // 
            // FlowDurationColumn
            // 
            FlowDurationColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            FlowDurationColumn.HeaderText = SnifferLabels.FlowDuration;
            FlowDurationColumn.Name = "FlowDurationColumn";
            FlowDurationColumn.ReadOnly = true;

            // 
            // detailsLabel
            // 
            detailsLabel.AutoSize = true;
            detailsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            detailsLabel.ForeColor = Color.FromArgb(75, 85, 99);
            detailsLabel.Location = new Point(30, 482);
            detailsLabel.Name = "detailsLabel";
            detailsLabel.Size = new Size(45, 15);
            detailsLabel.TabIndex = 2;
            detailsLabel.Text = SnifferLabels.Details;

            // 
            // detailsTreeView
            // 
            detailsTreeView.BackColor = Color.White;
            detailsTreeView.BorderStyle = BorderStyle.FixedSingle;
            detailsTreeView.Font = new Font("Consolas", 9.5F);
            detailsTreeView.ForeColor = Color.FromArgb(31, 41, 55);
            detailsTreeView.Location = new Point(30, 500);
            detailsTreeView.Name = "detailsTreeView";
            detailsTreeView.Size = new Size(920, 131);
            detailsTreeView.TabIndex = 2;

            // 
            // SnifferForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 243, 243);
            ClientSize = new Size(1060, 720);
            Controls.Add(cardPanel);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SnifferForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Packet Sniffer";
            cardPanel.ResumeLayout(false);
            cardPanel.PerformLayout();
            mainTabControl.ResumeLayout(false);
            packetsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)logsGrid).EndInit();
            flowsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)flowsGrid).EndInit();
            ResumeLayout(false);
        }
    }
}
