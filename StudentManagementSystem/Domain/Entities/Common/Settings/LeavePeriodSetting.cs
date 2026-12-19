namespace Domain.Entities.Common.Settings
{
    public class LeavePeriodSetting
    {
        public const string SectionName = "LeavePeriodSetting";
        public TimeSpan EarliestAllowedTime { get; set; }
        public TimeSpan LatestAllowedTime { get; set; }
    }
}
