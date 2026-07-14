

import { HocVienDTO } from '@/models/HocVienDTO'; 
import { DiemDanhHocVienDTO } from './DiemDanhHocVienDTO';

export interface LichHocDTO { 
    id: number;
    hocVienId: number;
    thu: number;
    isActive: boolean;
    ca: number;
    hocVien: HocVienDTO;
    thoiGianDangKy?: Date,
    thoiGianCapNhat?: Date,
    diemDanhHocVien: DiemDanhHocVienDTO[];
}