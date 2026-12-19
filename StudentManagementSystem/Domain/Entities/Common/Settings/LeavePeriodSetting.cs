namespace Domain.Entities.Common.Settings
{
    public class LeavePeriodSetting
    {
        public const string SectionName = "LeavePeriodSetting";
        public TimeOnly EarliestAllowedTime { get; set; }
        public TimeOnly LatestAllowedTime { get; set; }
    }
}
