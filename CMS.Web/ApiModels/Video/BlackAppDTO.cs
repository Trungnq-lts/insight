using CMS.Core.Entities.VideoPlayer;
namespace CMS.Web.ApiModels
{
    public class BlackAppDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public static BlackAppDTO FromEntity(BlackApp item)
        {
            return new BlackAppDTO()
            {
                Id = item.Id,
                Name = item.Name,
            };
        }
        public BlackApp ToEntity()
        {
            return new BlackApp()
            {
                Id = this.Id,
                Name = this.Name,
            };
        }
    }
}