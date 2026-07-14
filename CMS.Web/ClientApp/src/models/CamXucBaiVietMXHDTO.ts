

import { TaiKhoanMXHDTO } from '@/models/TaiKhoanMXHDTO';
import { BaiVietMXHDTO } from '@/models/BaiVietMXHDTO'; 

export interface CamXucBaiVietMXHDTO { 
    id: number;
    taiKhoanMXHId: number;
    baiVietMXHId: number;
    loaiCamXuc: number;
    thoiGianTao: Date;
    thoiGianCapNhat: Date;
    taiKhoanMXH: TaiKhoanMXHDTO;
    baiVietMXH: BaiVietMXHDTO;
}