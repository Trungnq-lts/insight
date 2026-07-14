

import { KhoaHocDTO } from '@/models/KhoaHocDTO';
import { DeThiDTO } from './DeThiDTO'; 

export interface HienThiDeThiDTO { 
    id: number;
    khoaHocId: number;
    deThiId: number;
    khoaHoc: KhoaHocDTO;
    deThi: DeThiDTO;
}