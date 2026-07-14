

import { KhoaHocDTO } from '@/models/KhoaHocDTO';
import { MonHocDTO } from '@/models/MonHocDTO'; 

export interface KhoaMonHocDTO { 
    id: number;
    khoaHocId: number;
    monHocId: number;
    soThuTu: number;
    khoaHoc: KhoaHocDTO;
    monHoc: MonHocDTO;
}