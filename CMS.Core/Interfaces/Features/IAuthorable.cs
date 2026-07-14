using System;

namespace CMS.Core.Interfaces.Features
{
    public interface IAuthorable
    {
        int CreatorId { get; set; }
        int? UpdaterId { get; set; }
        DateTime CreatedTime { get; set; }
        DateTime? UpdatedTime { get; set; }
    }
}
