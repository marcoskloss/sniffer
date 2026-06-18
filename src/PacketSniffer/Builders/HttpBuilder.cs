using System.Text;
using PacketDotNet;
using PacketSniffer.Builders.Abstractions;
using PacketSniffer.Enums;
using PacketSniffer.Models;
using PacketSniffer.Resources;

namespace PacketSniffer.Builders
{
    public class HttpBuilder : IApplicationBuilder<TcpPacket>
    {
        private const int MaxUriLength = 2048;

        private static readonly byte[][] HttpMethods =
        [
            "GET "u8.ToArray(),
            "POST "u8.ToArray(),
            "PUT "u8.ToArray(),
            "DELETE "u8.ToArray(),
            "HEAD "u8.ToArray(),
            "OPTIONS "u8.ToArray(),
            "PATCH "u8.ToArray()
        ];

        private static readonly byte[] HttpResponsePrefix10 = "HTTP/1.0 "u8.ToArray();
        private static readonly byte[] HttpResponsePrefix11 = "HTTP/1.1 "u8.ToArray();

        public PacketRecord? TryBuild(IPPacket ip, TcpPacket tcp)
        {
            byte[]? payload = tcp.PayloadData;

            if (payload is null || payload.Length < 4)
                return null;

            bool isRequest = IsHttpRequest(payload);
            bool isResponse = !isRequest && IsHttpResponse(payload);

            if (!isRequest && !isResponse)
                return null;

            string text = Encoding.ASCII.GetString(payload);
            string[] lines = text.Split("\r\n");

            List<string>? httpSection = isRequest
                ? ParseRequestLine(lines[0])
                : ParseStatusLine(lines[0]);

            if (httpSection is null)
                return null;

            // Extract Host and User-Agent headers
            string? host = ExtractHeader(lines, "Host:");
            string? userAgent = ExtractHeader(lines, "User-Agent:");

            if (host is not null)
                httpSection.Add($"{SnifferLabels.HttpHost}: {host}");

            if (userAgent is not null)
                httpSection.Add($"{SnifferLabels.HttpUserAgent}: {userAgent}");

            string summary = string.Format(
                SnifferLabels.PortSummary,
                tcp.SourcePort,
                tcp.DestinationPort);

            var sections = IpSectionHelper.Build(ip, Protocols.HTTP);

            sections[SnifferLabels.SectionTcpHeader] =
            [
                $"{SnifferLabels.SourcePort}: {tcp.SourcePort}",
                $"{SnifferLabels.DestinationPort}: {tcp.DestinationPort}",
                $"{SnifferLabels.SequenceNumber}: {tcp.SequenceNumber}",
                $"{SnifferLabels.AckNumber}: {tcp.AcknowledgmentNumber}",
                $"{SnifferLabels.WindowSize}: {tcp.WindowSize}"
            ];

            sections[SnifferLabels.SectionHttpHeader] = httpSection;

            return PacketRecord.Create(
                Protocols.HTTP,
                ip.SourceAddress.ToString(),
                ip.DestinationAddress.ToString(),
                summary,
                sections);
        }

        private static List<string>? ParseRequestLine(string firstLine)
        {
            // Split into at most 3 tokens: method, URI, version
            string[] tokens = firstLine.Split(' ', 3);

            if (tokens.Length < 3)
                return null;

            string method = tokens[0];
            string uri = tokens[1].Length > MaxUriLength
                ? tokens[1][..MaxUriLength]
                : tokens[1];
            string version = tokens[2];

            return
            [
                $"{SnifferLabels.HttpMethod}: {method}",
                $"{SnifferLabels.HttpUri}: {uri}",
                $"{SnifferLabels.HttpVersion}: {version}"
            ];
        }

        private static List<string>? ParseStatusLine(string firstLine)
        {
            // Split into at most 3 tokens: version, status code, reason phrase
            string[] tokens = firstLine.Split(' ', 3);

            if (tokens.Length < 3)
                return null;

            string version = tokens[0];
            string statusCode = tokens[1];
            string reasonPhrase = tokens[2];

            return
            [
                $"{SnifferLabels.HttpVersion}: {version}",
                $"{SnifferLabels.HttpStatusCode}: {statusCode}",
                $"{SnifferLabels.HttpReasonPhrase}: {reasonPhrase}"
            ];
        }

        private static string? ExtractHeader(string[] lines, string headerName)
        {
            foreach (string line in lines)
            {
                if (line.StartsWith(headerName, StringComparison.OrdinalIgnoreCase))
                {
                    return line[headerName.Length..].TrimStart();
                }
            }

            return null;
        }

        private static bool IsHttpRequest(byte[] payload)
        {
            foreach (byte[] method in HttpMethods)
            {
                if (payload.Length >= method.Length &&
                    payload.AsSpan(0, method.Length).SequenceEqual(method))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsHttpResponse(byte[] payload)
        {
            if (payload.Length < HttpResponsePrefix10.Length)
                return false;

            ReadOnlySpan<byte> start = payload.AsSpan(0, HttpResponsePrefix10.Length);

            return start.SequenceEqual(HttpResponsePrefix10) ||
                   start.SequenceEqual(HttpResponsePrefix11);
        }
    }
}
