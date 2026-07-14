

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { LoaiHocLieuDTO } from '@/models/LoaiHocLieuDTO';
export interface GetLoaiHocLieuParams extends Pagination {
    keywords?: string,
    chiTietMonId?: number
}

class LoaiHocLieuApi extends BaseApi {
    
    getLoaiHocLieu(getLoaiHocLieuParams: GetLoaiHocLieuParams) {
        return new Promise<PaginatedResponse<LoaiHocLieuDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/LoaiHocLieu`, { params: getLoaiHocLieuParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getLoaiHocLieuById(id: number) {
        return new Promise<LoaiHocLieuDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/LoaiHocLieu/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createLoaiHocLieu(loaiHocLieuDTO: LoaiHocLieuDTO) {
        return new Promise<LoaiHocLieuDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/LoaiHocLieu`,loaiHocLieuDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateLoaiHocLieu(id: number, loaiHocLieuDTO: LoaiHocLieuDTO) {
        return new Promise<LoaiHocLieuDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/LoaiHocLieu/${id}`,loaiHocLieuDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteLoaiHocLieu(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/LoaiHocLieu/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new LoaiHocLieuApi();
