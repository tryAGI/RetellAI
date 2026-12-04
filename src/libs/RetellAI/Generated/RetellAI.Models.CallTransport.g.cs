
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Media transport recorded for the call. New web calls use `gateway`. Historical call records can still contain `livekit`.<br/>
    /// Example: gateway
    /// </summary>
    public enum CallTransport
    {
        /// <summary>
        ///
        /// </summary>
        Gateway,
        /// <summary>
        ///
        /// </summary>
        Livekit,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CallTransportExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CallTransport value)
        {
            return value switch
            {
                CallTransport.Gateway => "gateway",
                CallTransport.Livekit => "livekit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CallTransport? ToEnum(string value)
        {
            return value switch
            {
                "gateway" => CallTransport.Gateway,
                "livekit" => CallTransport.Livekit,
                _ => null,
            };
        }
    }
}