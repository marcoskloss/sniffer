using PacketSniffer.Resources;

namespace PacketSniffer.Forms
{
    partial class SummaryForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel cardPanel;
        private Label titleLabel;
        private Label subtitleLabel;
        private TableLayoutPanel summaryTable;
        private Button closeButton;

        private Label totalValueLabel;
        private Label tcpValueLabel;
        private Label udpValueLabel;
        private Label httpValueLabel;
        private Label quicValueLabel;
        private Label icmpValueLabel;
        private Label icmpv6ValueLabel;
        private Label ipv6ValueLabel;
        private Label othersValueLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cardPanel = new Panel();
            titleLabel = new Label();
            subtitleLabel = new Label();
            summaryTable = new TableLayoutPanel();
            closeButton = new Button();

            totalValueLabel = new Label();
            tcpValueLabel = new Label();
            udpValueLabel = new Label();
            httpValueLabel = new Label();
            quicValueLabel = new Label();
            icmpValueLabel = new Label();
            icmpv6ValueLabel = new Label();
            ipv6ValueLabel = new Label();
            othersValueLabel = new Label();

            SuspendLayout();

            // 
            // cardPanel
            // 
            cardPanel.BackColor = Color.White;
            cardPanel.Controls.Add(titleLabel);
            cardPanel.Controls.Add(subtitleLabel);
            cardPanel.Controls.Add(summaryTable);
            cardPanel.Controls.Add(closeButton);
            cardPanel.Location = new Point(30, 30);
            cardPanel.Name = "cardPanel";
            cardPanel.Size = new Size(360, 455);
            cardPanel.TabIndex = 0;

            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(31, 41, 55);
            titleLabel.Location = new Point(25, 22);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(177, 25);
            titleLabel.Text = "Session Summary";

            // 
            // subtitleLabel
            // 
            subtitleLabel.AutoSize = true;
            subtitleLabel.Font = new Font("Segoe UI", 9F);
            subtitleLabel.ForeColor = Color.FromArgb(107, 114, 128);
            subtitleLabel.Location = new Point(27, 55);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new Size(209, 15);
            subtitleLabel.Text = SnifferLabels.SummaryFormCardSubtitle;

            // 
            // summaryTable
            // 
            summaryTable.ColumnCount = 2;
            summaryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            summaryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            summaryTable.Location = new Point(25, 95);
            summaryTable.Name = "summaryTable";
            summaryTable.RowCount = 9;
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            summaryTable.Size = new Size(310, 279);
            summaryTable.TabIndex = 2;

            AddSummaryRow(summaryTable, 0, "Total", totalValueLabel);
            AddSummaryRow(summaryTable, 1, "TCP", tcpValueLabel);
            AddSummaryRow(summaryTable, 2, "UDP", udpValueLabel);
            AddSummaryRow(summaryTable, 3, "HTTP", httpValueLabel);
            AddSummaryRow(summaryTable, 4, "QUIC", quicValueLabel);
            AddSummaryRow(summaryTable, 5, "ICMP", icmpValueLabel);
            AddSummaryRow(summaryTable, 6, "ICMPv6", icmpv6ValueLabel);
            AddSummaryRow(summaryTable, 7, "IPv6", ipv6ValueLabel);
            AddSummaryRow(summaryTable, 8, "Others", othersValueLabel);

            // 
            // closeButton
            // 
            closeButton.BackColor = Color.White;
            closeButton.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            closeButton.FlatAppearance.BorderSize = 1;
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            closeButton.ForeColor = Color.Black;
            closeButton.Location = new Point(205, 400);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(130, 38);
            closeButton.TabIndex = 3;
            closeButton.Text = SnifferLabels.CloseButton;
            closeButton.UseVisualStyleBackColor = false;
            closeButton.Click += closeButton_Click;

            // 
            // SummaryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 243, 243);
            ClientSize = new Size(420, 520);
            Controls.Add(cardPanel);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SummaryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = SnifferLabels.SummaryFormCardTitle;

            ResumeLayout(false);
        }

        private void AddSummaryRow(
            TableLayoutPanel table,
            int rowIndex,
            string protocol,
            Label valueLabel)
        {
            var protocolLabel = new Label
            {
                Text = protocol,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 85, 99),
                BackColor = Color.White
            };

            valueLabel.Text = "0";
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.TextAlign = ContentAlignment.MiddleCenter;
            valueLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            valueLabel.ForeColor = Color.FromArgb(31, 41, 55);
            valueLabel.BackColor = Color.FromArgb(249, 250, 251);

            table.Controls.Add(protocolLabel, 0, rowIndex);
            table.Controls.Add(valueLabel, 1, rowIndex);
        }
    }
}