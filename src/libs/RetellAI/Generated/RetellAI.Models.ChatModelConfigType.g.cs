
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ChatModelConfigType
    {
        /// <summary>
        ///
        /// </summary>
        Cascading,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatModelConfigTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatModelConfigType value)
        {
            return value switch
            {
                ChatModelConfigType.Cascading => "cascading",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatModelConfigType? ToEnum(string value)
        {
            return value switch
            {
                "cascading" => ChatModelConfigType.Cascading,
                _ => null,
            };
        }
    }
}