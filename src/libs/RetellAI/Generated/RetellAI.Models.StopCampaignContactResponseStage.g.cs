
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum StopCampaignContactResponseStage
    {
        /// <summary>
        ///
        /// </summary>
        Stopped,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class StopCampaignContactResponseStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this StopCampaignContactResponseStage value)
        {
            return value switch
            {
                StopCampaignContactResponseStage.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static StopCampaignContactResponseStage? ToEnum(string value)
        {
            return value switch
            {
                "stopped" => StopCampaignContactResponseStage.Stopped,
                _ => null,
            };
        }
    }
}