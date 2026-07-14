

import { ThongTinDTO } from '@/models/ThongTinDTO'; 

export interface MucThongTinDTO { 
    id: number;
    tenMuc: string;
    icon: string;
    isPublicCreate: boolean,
    thongTin: ThongTinDTO[];
}