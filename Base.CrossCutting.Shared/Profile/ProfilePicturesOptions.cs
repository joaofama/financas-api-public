namespace Base.CrossCutting.Shared.Profile
{
    public class ProfilePicturesOptions
    {
        public string BaseUrl { get; set; } = null!;
        public string RelativePath { get; set; } = null!;
        public long MaxSizeKb { get; set; }
        public string[] AllowedExtensions { get; set; } = [];
    }
}
