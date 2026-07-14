

import { VideoBaiGiangDTO } from '@/models/VideoBaiGiangDTO';
import { ChiTietMonHocDTO } from '@/models/ChiTietMonHocDTO'; 

export interface VideoSessionDTO { 
    id: number;
    videoBaiGiangId: number;
    chiTietMonHocId: number;
    guid: string;
    hocVienId: number;
    startTime: Date;
    createdTime: Date;
    expireTime: Date;
    videoBaiGiang: VideoBaiGiangDTO;
    chiTietMonHoc: ChiTietMonHocDTO;
}