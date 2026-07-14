

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { ChiTietMonHocDTO } from '@/models/ChiTietMonHocDTO';
export interface GetChiTietMonHocParams extends Pagination {
    keywords?: string,
    monHocId?: number
}

class ChiTietMonHocApi extends BaseApi {
    
    getChiTietMonHocVien(dangKyHocId: number, monHocId : number) {
        return new Promise<ChiTietMonHocDTO[]>((resolve: any, reject: any) => {
            HTTP.get(`api/ChiTietMonHoc/hocvien/khoahoc/${dangKyHocId}/monhoc/${monHocId}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getChiTietMonHoc(getChiTietMonHocParams: GetChiTietMonHocParams) {
        return new Promise<PaginatedResponse<ChiTietMonHocDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/ChiTietMonHoc`, { params: getChiTietMonHocParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getChiTietMonHocById(id: number) {
        return new Promise<ChiTietMonHocDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/ChiTietMonHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createChiTietMonHoc(chiTietMonHocDTO: ChiTietMonHocDTO) {
        return new Promise<ChiTietMonHocDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/ChiTietMonHoc`,chiTietMonHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateChiTietMonHoc(id: number, chiTietMonHocDTO: ChiTietMonHocDTO) {
        return new Promise<ChiTietMonHocDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/ChiTietMonHoc/${id}`,chiTietMonHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteChiTietMonHoc(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/ChiTietMonHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getGiamSatMonHoc(hocVienId: number, dangKyHocId: number, monHocId: number) {
        return new Promise<ChiTietMonHocDTO[]>((resolve: any, reject: any) => {
            HTTP.get(`api/ChiTietMonHoc/hocvien/${hocVienId}/khoahoc/${dangKyHocId}/monHoc/${monHocId}`)
                .then((response) => {
                    resolve(response.data);
                }).catch((error) => {
                    reject(error);
                })
        });
    }
}
export default new ChiTietMonHocApi();
