

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { KhoCauHoiDTO } from '@/models/TestOnline/KhoCauHoiDTO';
export interface GetKhoCauHoiParams extends Pagination {
   keywords? : string
}

class KhoCauHoiApi extends BaseApi {
    
    getKhoCauHoi(getKhoCauHoiParams: GetKhoCauHoiParams) {
        return new Promise<PaginatedResponse<KhoCauHoiDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/KhoCauHoi`, { params: getKhoCauHoiParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getKhoCauHoiById(id: number) {
        return new Promise<KhoCauHoiDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/KhoCauHoi/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createKhoCauHoi(khoCauHoiDTO: KhoCauHoiDTO) {
        return new Promise<KhoCauHoiDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/KhoCauHoi`,khoCauHoiDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateKhoCauHoi(id: number, khoCauHoiDTO: KhoCauHoiDTO) {
        return new Promise<KhoCauHoiDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/KhoCauHoi/${id}`,khoCauHoiDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteKhoCauHoi(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/KhoCauHoi/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new KhoCauHoiApi();
