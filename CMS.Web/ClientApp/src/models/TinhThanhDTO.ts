

import { QuanHuyenDTO } from '@/models/QuanHuyenDTO'; 

export interface TinhThanhDTO { 
    id: number;
    tenTinhThanh: string;
    quanHuyen: QuanHuyenDTO[];
}