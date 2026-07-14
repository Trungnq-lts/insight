

import { GoiKhoaHocDTO } from '@/models/GoiKhoaHocDTO'; 

export interface GoiChuongTrinhDTO { 
    id: number;
    tenGoiChuongTrinh: string;
    goiKhoaHoc: GoiKhoaHocDTO[];
}