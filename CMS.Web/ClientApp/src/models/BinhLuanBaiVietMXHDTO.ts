

import { TaiKhoanMXHDTO } from '@/models/TaiKhoanMXHDTO';
import { BaiVietMXHDTO } from '@/models/BaiVietMXHDTO';
import { CamXucBinhLuanMXHDTO } from '@/models/CamXucBinhLuanMXHDTO'; 

export interface BinhLuanBaiVietMXHDTO { 
    id: number;
    taiKhoanMXHId: number;
    baiVietMXHId: number;
    noiDungBinhLuan: string;
    thoiGianTao: Date;
    thoiGianCapNhat: Date;
    soLuongCamXuc: number;
    deleted: boolean;
    taiKhoanMXH: TaiKhoanMXHDTO;
    baiVietMXH: BaiVietMXHDTO;
    camXucBinhLuanMXH: CamXucBinhLuanMXHDTO[];
}