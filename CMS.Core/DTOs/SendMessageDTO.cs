using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.DTOs
{
    public class SendMessageDTO
    {
        public BaiTap baiTap { get; set; }
        public string baiLam { get; set; }
        public ChiTietMonHoc chiTietMonHoc { get; set; }
        public MonHoc monHoc { get; set; }
    }
}
