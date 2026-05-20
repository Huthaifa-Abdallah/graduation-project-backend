namespace Application.Abstractions
{
    /// <summary>
    /// Centralised, strongly-typed keys for the AppSettings table.
    /// Use these constants everywhere instead of raw strings.
    /// </summary>
    public static class AppSettingKeys
    {
        /// <summary>Number of tokens awarded to a reader per hour of reading time.</summary>
        public const string TokensPerHour = "TokensPerHour";

        /// <summary>Maximum discount percentage an author can apply.</summary>
        public const string MaxDiscountPercentage = "MaxDiscountPercentage";

        /// <summary>Number of tokens equivalent to a single USD.</summary>
        public const string TokensPerUSD = "TokensPerUSD";
    }
}
