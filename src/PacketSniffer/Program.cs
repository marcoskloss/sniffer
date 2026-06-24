using PacketSniffer.Forms;
using PacketSniffer.Infrastructure;
using PacketSniffer.Resources;

namespace PacketSniffer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            if (!NpcapValidator.IsAvailable())
            {
                MessageBox.Show(
                    SnifferExceptions.MissingNpcapInstallationException,
                    "Missing dependency",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Application.Run(new SelectInterfaceForm());
        }
    }
}
