using Svg;
using SharpPcap;
using PacketSniffer.Builders;
using PacketSniffer.Core;
using PacketSniffer.Models;
using PacketSniffer.Resources;

namespace PacketSniffer.Forms
{
    public partial class SnifferForm : Form
    {
        private readonly ICaptureDevice _device;
        private readonly PacketProcessor _processor;
        private readonly FlowTracker _flowTracker;
        private readonly List<PacketRecord> _allRecords = [];

        private bool _isRunning;

        public bool ReturnToInterfaceSelection { get; private set; }

        public SnifferForm(ICaptureDevice device)
        {
            InitializeComponent();

            SetButtonIcon(summaryButton, SnifferIcons.report);

            _device = device;

            var seqTracker = new SeqTracker();
            _flowTracker = new FlowTracker();

            _processor = new PacketProcessor(
                new TcpBuilder(seqTracker),
                new UdpBuilder(),
                new IcmpBuilder(),
                new ICMPv6Builder(),
                new IPv6Builder(),
                new HttpBuilder(),
                new QuicBuilder(),
                _flowTracker
            );

            _processor.PacketParsed += OnPacketParsed;
            _flowTracker.FlowUpdated += OnFlowUpdated;

            InitializeProtocolFilter();
        }

        private void InitializeProtocolFilter()
        {
            protocolFilterCombo.Items.Add(SnifferLabels.FilterAll);
            protocolFilterCombo.Items.Add("TCP");
            protocolFilterCombo.Items.Add("UDP");
            protocolFilterCombo.Items.Add("HTTP");
            protocolFilterCombo.Items.Add("QUIC");
            protocolFilterCombo.Items.Add("ICMP");
            protocolFilterCombo.Items.Add("ICMPv6");
            protocolFilterCombo.Items.Add("IPv6");
            protocolFilterCombo.SelectedIndex = 0;
        }

        private void startStopButton_Click(object sender, EventArgs e)
        {
            _isRunning = !_isRunning;

            if (_isRunning)
            {
                _processor.Reset();
                flowsGrid.Rows.Clear();

                _device.OnPacketArrival += _processor.OnPacketArrival;
                _device.Open(DeviceModes.Promiscuous);
                _device.StartCapture();

                startStopButton.Text = SnifferLabels.StopButton;
            }
            else
                PauseCapture();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            if (_isRunning)
                PauseCapture();

            ReturnToInterfaceSelection = true;
            Close();
        }

        private void OnPacketParsed(PacketRecord entry)
        {
            if (InvokeRequired)
            {
                Invoke(() => AddRow(entry));
                return;
            }

            AddRow(entry);
        }

        private void AddRow(PacketRecord entry)
        {
            _allRecords.Add(entry);

            if (!MatchesFilter(entry))
                return;

            var shouldAutoScroll =
                logsGrid.RowCount == 0 ||
                logsGrid.FirstDisplayedScrollingRowIndex + logsGrid.DisplayedRowCount(false)
                >= logsGrid.RowCount - 1;

            var rowIndex = logsGrid.Rows.Add(
                entry.Time,
                entry.Protocol,
                entry.Source,
                entry.Destination,
                entry.Summary);

            if (shouldAutoScroll)
                logsGrid.FirstDisplayedScrollingRowIndex = rowIndex;
        }

        private void OnFlowUpdated(FlowRecord flow)
        {
            if (InvokeRequired)
            {
                Invoke(() => UpdateFlowGrid(flow));
                return;
            }

            UpdateFlowGrid(flow);
        }

        private void UpdateFlowGrid(FlowRecord flow)
        {
            var flowLabelHex = $"0x{flow.FlowLabel:X5}";

            foreach (DataGridViewRow row in flowsGrid.Rows)
            {
                if (row.Cells[0].Value?.ToString() == flowLabelHex &&
                    row.Cells[1].Value?.ToString() == flow.Source &&
                    row.Cells[2].Value?.ToString() == flow.Destination)
                {
                    row.Cells[3].Value = flow.PacketCount;
                    row.Cells[5].Value = flow.LastSeen.ToString("HH:mm:ss");
                    row.Cells[6].Value = flow.Duration;

                    return;
                }
            }

            var shouldAutoScroll =
                flowsGrid.RowCount == 0 ||
                flowsGrid.FirstDisplayedScrollingRowIndex + flowsGrid.DisplayedRowCount(false)
                >= flowsGrid.RowCount - 1;

            var rowIndex = flowsGrid.Rows.Add(
                flowLabelHex,
                flow.Source,
                flow.Destination,
                flow.PacketCount,
                flow.FirstSeen.ToString("HH:mm:ss"),
                flow.LastSeen.ToString("HH:mm:ss"),
                flow.Duration);

            if (shouldAutoScroll)
                flowsGrid.FirstDisplayedScrollingRowIndex = rowIndex;
        }

        private bool MatchesFilter(PacketRecord entry)
        {
            if (protocolFilterCombo.SelectedIndex <= 0)
                return true;

            var selected = protocolFilterCombo.SelectedItem?.ToString();
            return string.Equals(entry.Protocol.ToString(), selected, StringComparison.OrdinalIgnoreCase);
        }

        private void protocolFilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            logsGrid.Rows.Clear();

            foreach (var entry in _allRecords)
            {
                if (MatchesFilter(entry))
                    logsGrid.Rows.Add(
                        entry.Time,
                        entry.Protocol,
                        entry.Source,
                        entry.Destination,
                        entry.Summary);
            }

            if (logsGrid.RowCount > 0)
                logsGrid.FirstDisplayedScrollingRowIndex = logsGrid.RowCount - 1;
        }

        private void mainTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            detailsTreeView.Nodes.Clear();
        }

        private void summaryButton_Click(object sender, EventArgs e)
        {
            if (_isRunning)
                PauseCapture();

            using var summaryForm = new SummaryForm(_processor.SessionSummary);

            summaryForm.ShowDialog(this);
        }

        private void logsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var visibleIndex = 0;
            PacketRecord? entry = null;

            foreach (var record in _allRecords)
            {
                if (!MatchesFilter(record))
                    continue;

                if (visibleIndex == e.RowIndex)
                {
                    entry = record;
                    break;
                }

                visibleIndex++;
            }

            if (entry is null)
                return;

            detailsTreeView.Nodes.Clear();

            foreach (var (sectionName, fields) in entry.Sections)
            {
                var sectionNode = detailsTreeView.Nodes.Add(sectionName);

                foreach (var field in fields)
                    sectionNode.Nodes.Add(field);
            }
        }

        private void PauseCapture()
        {
            _device.StopCapture();
            _device.OnPacketArrival -= _processor.OnPacketArrival;
            _device.Close();

            _isRunning = false;
            startStopButton.Text = SnifferLabels.StartButton;
        }

        private void SetButtonIcon(Button button, byte[] icon, int size = 22)
        {
            using var stream = new MemoryStream(icon);

            var svg = SvgDocument.Open<SvgDocument>(stream);

            button.Image = svg.Draw(size, size);
            button.ImageAlign = ContentAlignment.MiddleCenter;
        }
    }
}
