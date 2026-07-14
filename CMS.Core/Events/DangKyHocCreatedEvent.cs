using CMS.Core.Entities;
using CMS.Core.SharedKernel;

namespace CMS.Core.Events
{
    public class DangKyHocCreatedEvent : BaseDomainEvent
    {
        public DangKyHoc DangKyHocCreated { get; set; }

        public DangKyHocCreatedEvent(DangKyHoc dangKyHoc)
        {
            DangKyHocCreated = dangKyHoc;
        }
    }
}
