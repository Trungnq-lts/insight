

import { DangKyHocDTO } from '@/models/DangKyHocDTO'; 

export interface DotTuyenSinhDTO { 
    id: number;
    tenDotTuyenSinh: string;
    tuNgay: Date;    
    denNgay: Date;
    isActive: boolean;
    dangKyHoc: DangKyHocDTO[];
}