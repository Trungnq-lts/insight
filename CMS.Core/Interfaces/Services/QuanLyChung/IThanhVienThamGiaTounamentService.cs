using CMS.Core.DTOs;
using CMS.Core.Entities;
using CMS.Core.Entities.TaskManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IThanhVienThamGiaTournament

    {
        IQueryable<DoiThu> GetPageThanhVienThamGia(string? keywords, int? tournaMentId = null);
    }
}
