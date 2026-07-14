using CMS.Core.Entities;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class MauTinNhanService : IMauTinNhanService
    {
        private readonly IRepository<MauTinNhan> _mauTinNhanRepository;
        private readonly IRepository<TinNhan> _tinNhanRepository;
        public MauTinNhanService(IRepository<MauTinNhan> mauTinNhanRepository,
                                 IRepository<TinNhan> tinNhanRepository)
        {
            _mauTinNhanRepository = mauTinNhanRepository;
            _tinNhanRepository = tinNhanRepository;
        }
        public IQueryable<MauTinNhan> GetMauTinNhan(string keywords)
        {
            var query = _mauTinNhanRepository.TableUntracked
                                             .Include(x => x.Creator)
                                             .Include(x => x.Updater)
                                             .Include(x => x.TinNhans)
                                             .AsNoTracking();

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(mauTinNhan =>
                        mauTinNhan.TenMau.ToLower().Contains(keywords.ToLower())
                    );
            }
            return query;
        }

        public async Task<MauTinNhan> GetMauTinNhanById(int id)
        {
            return await _mauTinNhanRepository.TableUntracked
                                              .Include(x => x.Creator)
                                              .Include(x => x.Updater)
                                              .Include(x => x.TinNhans)
                                              .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task CreateMauTinNhan(MauTinNhan mauTinNhan, int creatorId)
        {
            mauTinNhan.CreatorId = creatorId;
            mauTinNhan.CreatedTime = DateTime.Now;
            var lstMessage = mauTinNhan.TinNhans;
            mauTinNhan.TinNhans = null;
            await _mauTinNhanRepository.AddAsync(mauTinNhan);
            if (!lstMessage.IsNullOrEmpty())
            {
                foreach (var mess in lstMessage)
                {
                    mess.MauTinNhanId = mauTinNhan.Id;
                    mess.CreatorId = creatorId;
                    mess.CreatedTime = DateTime.Now;
                    await _tinNhanRepository.AddAsync(mess);
                }
            }
        }
        public async Task UpdateMauTinNhan(MauTinNhan mauTinNhan, int updaterId)
        {
            if (mauTinNhan.TinNhans.IsNullOrEmpty())
            {
                var currLstMess = _tinNhanRepository.TableUntracked
                    .Where(x => x.MauTinNhanId == mauTinNhan.Id);
                await _tinNhanRepository.DeleteRangeAsync(currLstMess);
            }
            else
            {
                var currLstMess = _tinNhanRepository.TableUntracked
                    .Where(x => x.MauTinNhanId == mauTinNhan.Id).ToList();
                var lstMessDelete = new List<TinNhan>();
                foreach (var mess in currLstMess)
                {
                    if (!mauTinNhan.TinNhans.Any(x => x.Id == mess.Id))
                    {
                        lstMessDelete.Add(mess);
                    }
                    else
                    {
                        var dapAnMoi = mauTinNhan.TinNhans.FirstOrDefault(x => x.Id == mess.Id);
                        mess.NoiDung = dapAnMoi.NoiDung;
                        mess.ThuTu = dapAnMoi.ThuTu;
                        mess.UpdatedTime = DateTime.Now;
                        mess.UpdaterId = updaterId;
                        await _tinNhanRepository.UpdateAsync(mess);
                    }
                }
                await _tinNhanRepository.DeleteRangeAsync(lstMessDelete);
                foreach (var mess in mauTinNhan.TinNhans)
                {
                    if (!currLstMess.Any(x => x.Id == mess.Id))
                    {
                        mess.MauTinNhanId = mauTinNhan.Id;
                        mess.CreatorId = updaterId;
                        mess.CreatedTime = DateTime.Now;
                        await _tinNhanRepository.AddAsync(mess);
                    }
                }
            }
            mauTinNhan.UpdatedTime = DateTime.Now;
            mauTinNhan.UpdaterId = updaterId;
            mauTinNhan.TinNhans = null;
            await _mauTinNhanRepository.UpdateAsync(mauTinNhan);
        }
        public async Task DeleteMauTinNhan(int id)
        {
            var currLstMess = _tinNhanRepository.TableUntracked.Where(x => x.MauTinNhanId == id).AsEnumerable();
            if (currLstMess != null) await _tinNhanRepository.DeleteRangeAsync(currLstMess);
            var mauTinNhan = await _mauTinNhanRepository.GetByIdAsync(id);
            await _mauTinNhanRepository.DeleteAsync(mauTinNhan);
        }
        public async Task DeleteMauTinNhanByHocVienId(int hocVienId)
        {
            var danhSachMauTinNhanCuaToi = _mauTinNhanRepository.TableUntracked.Where(x => x.CreatorId == hocVienId || x.UpdaterId == hocVienId)?.ToList();
            if (danhSachMauTinNhanCuaToi != null || danhSachMauTinNhanCuaToi.Count != 0)
            {
                foreach (var mauTinNhan in danhSachMauTinNhanCuaToi)
                {
                    await DeleteMauTinNhan(mauTinNhan.Id);
                }
            }
        }
    }
}