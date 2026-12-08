
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// What the copy takes besides settings. `settings_only` starts the contacts step empty. `settings_and_contacts` also keeps the contact selection. `settings_and_uncontacted_contacts` excludes numbers has been called or texted in the previous campaign.<br/>
    /// Default Value: settings_and_contacts
    /// </summary>
    public enum DuplicateCampaignRequestMode
    {
        /// <summary>
        ///
        /// </summary>
        SettingsAndContacts,
        /// <summary>
        ///
        /// </summary>
        SettingsAndUncontactedContacts,
        /// <summary>
        ///
        /// </summary>
        SettingsOnly,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DuplicateCampaignRequestModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DuplicateCampaignRequestMode value)
        {
            return value switch
            {
                DuplicateCampaignRequestMode.SettingsAndContacts => "settings_and_contacts",
                DuplicateCampaignRequestMode.SettingsAndUncontactedContacts => "settings_and_uncontacted_contacts",
                DuplicateCampaignRequestMode.SettingsOnly => "settings_only",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DuplicateCampaignRequestMode? ToEnum(string value)
        {
            return value switch
            {
                "settings_and_contacts" => DuplicateCampaignRequestMode.SettingsAndContacts,
                "settings_and_uncontacted_contacts" => DuplicateCampaignRequestMode.SettingsAndUncontactedContacts,
                "settings_only" => DuplicateCampaignRequestMode.SettingsOnly,
                _ => null,
            };
        }
    }
}