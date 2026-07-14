import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { HocVienDTO } from '@/models/HocVienDTO';
import { DangKyHocDTO } from '@/models/DangKyHocDTO';

class HocVienApi extends BaseApi {
    tuyenSinhHocVien(hocVienDTO: HocVienDTO) {
        return new Promise<HocVienDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/HocVien/dangkytuyensinh`, hocVienDTO)
                .then((response) => {
                    resolve(response.data);
                }).catch((error) => {
                    reject(error);
                })
        });
    }
}
export default new HocVienApi();
