

import { BaiTapDTO } from '@/models/BaiTapDTO';
import { MonHocDTO } from '@/models/MonHocDTO'; 
import { HocLieuChiTietMonDTO } from '@/models/HocLieuChiTietMonDTO'; 

export interface ChiTietMonHocDTO { 
    id: number;
    monHocId: number;
    soThuTuHoc: number;
    tenChiTietMonHoc: string;
    tenMon: string;
    tongSoBaiTap: number;
    kyHieu: string;
    soBaiCanDat: number;
    trangThai: boolean;
    hocLieu: string;
    videoBaiGiangId: number;
    baiTap: BaiTapDTO[];
    hocLieuChiTietMon: HocLieuChiTietMonDTO[];
    monHoc: MonHocDTO;
}