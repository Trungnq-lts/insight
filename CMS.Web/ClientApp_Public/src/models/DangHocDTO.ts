

import { DangKyHocDTO } from '@/models/DangKyHocDTO'; 

export interface DangHocDTO { 
    id: number;
    tienHocPhi: number;
    tenDangHoc: string;
    dangKyHoc: DangKyHocDTO[];
}