

import { KhoaHocDTO } from '@/models/KhoaHocDTO';
import { GoiChuongTrinhDTO } from '@/models/GoiChuongTrinhDTO'; 

export interface GoiKhoaHocDTO { 
    id: number;
    khoaHocId: number;
    goiChuongTrinhId: number;
    moTa: string;
    giaThanh: number;
    thuTu: number;
    khoaHoc: KhoaHocDTO;
    goiChuongTrinh: GoiChuongTrinhDTO;
    showMoTa: boolean;
}