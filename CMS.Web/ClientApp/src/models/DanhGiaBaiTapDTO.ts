

import { HocVienDTO } from '@/models/HocVienDTO';
import { BaiTapDTO } from '@/models/BaiTapDTO'; 

export interface DanhGiaBaiTapDTO { 
    id: number;
    hocVienId: number;
    baiTapId: number;
    tieuDe: string;
    noiDung: string;
    diemDanhGia: number;
    thoiGianDanhGia: Date;
    hocVien: HocVienDTO;
    // baiTap: BaiTapDTO;
}