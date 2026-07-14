import { LinkVideoBaiGiangDTO } from "./LinkVideoBaiGiangDTO";

export interface VideoBaiGiangDTO { 
    id: number;
    tenVideo: string;
    thoiLuong: number;
    tenThuVien: string;
    link: string;
    linkVideoBaiGiang: LinkVideoBaiGiangDTO[]
}