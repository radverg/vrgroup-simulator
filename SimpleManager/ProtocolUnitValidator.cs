using Net.Protocols.SSP;

namespace SimpleManager;

/// <summary>
/// Validation of received protocol units according to requirements (2.1.1 Protocol Unit validation)
/// </summary>
public static class ProtocolUnitValidator
{
    /// <summary>
    /// Returns reason why the protocol unit is invalid, or null if it is valid
    /// </summary>
    public static string? Validate(ProtocolUnit pu, ProtocolVersion supportedVersion) =>
        pu switch
        {
            { Header: null } => "missing header",
            // Oneof guarantees at most one payload. Payload unknown to this application is skipped
            // by the parser, so None means either missing or unsupported payload.
            { PayloadCase: ProtocolUnit.PayloadOneofCase.None } => "missing or unsupported payload",
            _ when pu.Header.ProtocolVersion != supportedVersion =>
                $"unsupported protocol version {pu.Header.ProtocolVersion}",
            _ when pu.Header.PuType != ExpectedPuType(pu.PayloadCase) =>
                $"PU type {pu.Header.PuType} does not match payload {pu.PayloadCase}",
            // Entity cannot be identified without its ID
            { PayloadCase: ProtocolUnit.PayloadOneofCase.EntityStateUpdate, EntityStateUpdate.EntityId: null } =>
                "missing entity ID",
            _ => null
        };

    private static PUType? ExpectedPuType(ProtocolUnit.PayloadOneofCase payloadCase) =>
        payloadCase switch
        {
            ProtocolUnit.PayloadOneofCase.EntityStateUpdate => PUType.EntityStateUpdate,
            _ => null
        };
}
