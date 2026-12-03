using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace SimpleManager;

public class UdpListenOptions
{
    /// <summary>
    /// IP address or network interface name to listen on
    /// </summary>
    [Required]
    public string Host { get; set; } = "127.0.0.1";

    [Range(1, 65535)]
    public int Port { get; set; } = 30000;

    /// <summary>
    /// Requirements allow network interface instead of IP address, in that case its first IPv4 address is used
    /// </summary>
    public IPAddress ResolveAddress()
    {
        if (IPAddress.TryParse(Host, out var address))
            return address;

        var networkInterface = NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault(n => n.Name == Host)
            ?? throw new InvalidOperationException($"'{Host}' is neither IP address nor network interface name");

        return networkInterface.GetIPProperties().UnicastAddresses
            .Select(a => a.Address)
            .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)
            ?? throw new InvalidOperationException($"Network interface '{Host}' has no IPv4 address");
    }
}
