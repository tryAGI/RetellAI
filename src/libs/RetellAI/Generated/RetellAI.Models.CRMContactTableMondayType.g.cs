
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CRMContactTableMondayType
    {
        /// <summary>
        ///
        /// </summary>
        Monday,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CRMContactTableMondayTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CRMContactTableMondayType value)
        {
            return value switch
            {
                CRMContactTableMondayType.Monday => "monday",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CRMContactTableMondayType? ToEnum(string value)
        {
            return value switch
            {
                "monday" => CRMContactTableMondayType.Monday,
                _ => null,
            };
        }
    }
}