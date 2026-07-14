

import { ChiTietTepLamDTO } from '@/models/ChiTietTepLamDTO';
import { HocVienDTO } from '@/models/HocVienDTO';
import { BaiTapDTO } from '@/models/BaiTapDTO'; 

export interface LamBaiTapDTO { 
    id: number;
    hocVienId: number;
    baiTapId: number;
    soLanSai: number;
    tinhTrang: number;
    ngayHoanThanh: Date;
    chiTietTepLam: ChiTietTepLamDTO[];
    hocVien: HocVienDTO;
    baiTap: BaiTapDTO;
}