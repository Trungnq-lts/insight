

import { HocLieuChiTietMonDTO } from '@/models/HocLieuChiTietMonDTO'; 

export interface LoaiHocLieuDTO { 
    id: number;
    tenLoai: string;
    moTa: string;
    hocLieuChiTietMon: HocLieuChiTietMonDTO[];
}