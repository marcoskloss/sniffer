using PacketSniffer.Models;

namespace PacketSniffer.Forms
{
    public partial class SummaryForm : Form
    {
        private readonly SessionSummary _summary;

        public SummaryForm(SessionSummary summary)
        {
            InitializeComponent();

            _summary = summary;

            LoadSummary();
        }

        private void LoadSummary()
        {
            totalValueLabel.Text = _summary.Total.ToString();
            tcpValueLabel.Text = _summary.Tcp.ToString();
            udpValueLabel.Text = _summary.Udp.ToString();
            httpValueLabel.Text = _summary.Http.ToString();
            quicValueLabel.Text = _summary.Quic.ToString();
            icmpValueLabel.Text = _summary.Icmp.ToString();
            icmpv6ValueLabel.Text = _summary.Icmpv6.ToString();
            ipv6ValueLabel.Text = _summary.Ipv6.ToString();
            othersValueLabel.Text = _summary.Others.ToString();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
