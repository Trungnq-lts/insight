

import { TaiKhoanMXHDTO } from '@/models/TaiKhoanMXHDTO';
import { BinhLuanBaiVietMXHDTO } from '@/models/BinhLuanBaiVietMXHDTO'; 

export interface CamXucBinhLuanMXHDTO { 
    id: number;
    taiKhoanMXHId: number;
    binhLuanBaiVietMXHId: number;
    loaiCamXuc: number;
    thoiGianTao: Date;
    thoiGianCapNhat: Date;
    taiKhoanMXH: TaiKhoanMXHDTO;
    binhLuanBaiVietMXH: BinhLuanBaiVietMXHDTO;
}