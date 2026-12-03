using System.ComponentModel.DataAnnotations;

namespace SimpleSimulator;

public class UdpTransmissionOptions
{
    [Required]
    public string Host { get; set; } = "127.0.0.1";

    [Range(1, 65535)]
    public int Port { get; set; } = 30000;
}
