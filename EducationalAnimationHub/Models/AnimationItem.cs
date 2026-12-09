namespace EducationalAnimationHub.Models
{
    public class AnimationItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string ShortSummary { get; set; } = string.Empty;
        public string DetailedExplanation { get; set; } = string.Empty;
        public string KeyTakeaways { get; set; } = string.Empty;
        public string LocalFilePath { get; set; } = string.Empty;
        public string SourceAttribution { get; set; } = string.Empty;
        public string LicenseInfo { get; set; } = string.Empty;
        public bool IsFavorite { get; set; }
    }
}
