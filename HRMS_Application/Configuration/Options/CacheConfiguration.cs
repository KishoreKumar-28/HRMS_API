namespace HRMS_Application.Configuration.Options
{
    /// <summary>
    /// Configuration options for memory cache settings.
    /// </summary>
    public class CacheConfiguration
    {
        /// <summary>
        /// The configuration section name in appsettings.json.
        /// </summary>
        public const string SectionName = "CacheConfiguration";

        /// <summary>
        /// Gets or sets the default absolute expiration time in seconds.
        /// If set, cache entries will expire after this duration regardless of access.
        /// </summary>
        public int? DefaultAbsoluteExpirationSeconds { get; set; }

        /// <summary>
        /// Gets or sets the default sliding expiration time in seconds.
        /// If set, cache entries will expire if not accessed within this duration.
        /// </summary>
        public int? DefaultSlidingExpirationSeconds { get; set; }

        /// <summary>
        /// Gets or sets the size limit for the cache (optional).
        /// If set, limits the total size of cached items.
        /// </summary>
        public long? SizeLimit { get; set; }

        /// <summary>
        /// Gets the default absolute expiration as a TimeSpan.
        /// </summary>
        public TimeSpan? DefaultAbsoluteExpiration =>
            DefaultAbsoluteExpirationSeconds.HasValue
                ? TimeSpan.FromSeconds(DefaultAbsoluteExpirationSeconds.Value)
                : null;

        /// <summary>
        /// Gets the default sliding expiration as a TimeSpan.
        /// </summary>
        public TimeSpan? DefaultSlidingExpiration =>
            DefaultSlidingExpirationSeconds.HasValue
                ? TimeSpan.FromSeconds(DefaultSlidingExpirationSeconds.Value)
                : null;
    }
}
