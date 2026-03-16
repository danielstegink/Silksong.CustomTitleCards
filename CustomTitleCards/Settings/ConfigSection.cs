namespace CustomTitleCards.Settings
{
    /// <summary>
    /// Groups keys and their texts into a single collection
    /// </summary>
    internal class ConfigSection
    {
        /// <summary>
        /// Stores the Keys
        /// </summary>
        internal string[] Keys = new string[3];

        /// <summary>
        /// Stores the texts
        /// </summary>
        internal string[] Texts = new string[3];

        /// <summary>
        /// Combines the texts into a single text
        /// </summary>
        /// <returns></returns>
        internal string CompleteString()
        {
            return string.Join(" ", Texts).Replace("  ", " ").Trim();
        }
    }
}