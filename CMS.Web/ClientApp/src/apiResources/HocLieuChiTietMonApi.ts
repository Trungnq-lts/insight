

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { HocLieuChiTietMonDTO } from '@/models/HocLieuChiTietMonDTO';
export interface GetHocLieuChiTietMonParams extends Pagination {
    keywords?: string;
    chiTietMonHocId?: number;
}

class HocLieuChiTietMonApi extends BaseApi {
    
    getHocLieuChiTietMon(getHocLieuChiTietMonParams: GetHocLieuChiTietMonParams) {
        return new Promise<PaginatedResponse<HocLieuChiTietMonDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/HocLieuChiTietMon`, { params: getHocLieuChiTietMonParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getHocLieuChiTietMonById(id: number) {
        return new Promise<HocLieuChiTietMonDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/HocLieuChiTietMon/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createHocLieuChiTietMon(hocLieuChiTietMonDTO: HocLieuChiTietMonDTO) {
        return new Promise<HocLieuChiTietMonDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/HocLieuChiTietMon`,hocLieuChiTietMonDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateHocLieuChiTietMon(id: number, hocLieuChiTietMonDTO: HocLieuChiTietMonDTO) {
        return new Promise<HocLieuChiTietMonDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/HocLieuChiTietMon/${id}`,hocLieuChiTietMonDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteHocLieuChiTietMon(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/HocLieuChiTietMon/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new HocLieuChiTietMonApi();
