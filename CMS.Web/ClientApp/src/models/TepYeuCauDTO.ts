

import { ChiTietTepLamDTO } from '@/models/ChiTietTepLamDTO';
import { BaiTapDTO } from '@/models/BaiTapDTO'; 

export interface TepYeuCauDTO { 
    id: number;
    baiTapId: number;
    tenTep: string;
    ngonNgu: string;
    goiYLam: string;
    yeuCau: string;
    baiGiaiMau: string;
    chiTietTepLam: ChiTietTepLamDTO[];
    baiTap: BaiTapDTO;
}