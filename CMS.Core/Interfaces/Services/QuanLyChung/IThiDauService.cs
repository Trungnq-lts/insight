using CMS.Core.DTOs;
using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IThiDauService
    {
        Task<BaiDau> GenBaiThi();
        Task<List<CodeMau>> GenCodeMau(int BaiDauId);
        Task<List<TestCase>> GenUnitTest(int BaiDauId);
        Task<CompilationResult> Runcode(RunCodeDTO runCodeDTO);
    }
}
