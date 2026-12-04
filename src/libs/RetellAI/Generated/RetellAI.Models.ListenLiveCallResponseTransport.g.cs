
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ListenLiveCallResponseTransport
    {
        /// <summary>
        ///
        /// </summary>
        Gateway,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListenLiveCallResponseTransportExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListenLiveCallResponseTransport value)
        {
            return value switch
            {
                ListenLiveCallResponseTransport.Gateway => "gateway",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListenLiveCallResponseTransport? ToEnum(string value)
        {
            return value switch
            {
                "gateway" => ListenLiveCallResponseTransport.Gateway,
                _ => null,
            };
        }
    }
}