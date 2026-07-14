namespace CMS.Core.Features
{
    public interface ISEOable
    {
        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }

        public string MetaRobots { get; set; }

        public string MetaUrl { get; set; }
        public string MetaImage { get; set; }

    }
}
