

import { LoaiHocLieuDTO } from '@/models/LoaiHocLieuDTO'; 
import { ChiTietMonHocDTO } from '@/models/ChiTietMonHocDTO'; 

export interface HocLieuChiTietMonDTO { 
    id: number;
    loaiHocLieuId: number;
    chiTietMonHocId: number;
    linkFile: string;
    loaiHocLieu: LoaiHocLieuDTO;
    chiTietMonHoc: ChiTietMonHocDTO;
}