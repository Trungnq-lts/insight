

import { HocVienDTO } from '@/models/HocVienDTO'; 

export interface LichHocDTO { 
    id: number;
    hocVienId: number;
    thu: number;
    isActive: boolean;
    ca: number;
    hocVien: HocVienDTO;
    thoiGianDangKy?: Date,
    thoiGianCapNhat?: Date,
}