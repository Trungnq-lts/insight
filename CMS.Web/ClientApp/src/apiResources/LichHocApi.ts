

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { LichHocDTO } from '@/models/LichHocDTO';
export interface GetLichHocParams extends Pagination {
    keywords?: string
    hocVienId?: number
}

class LichHocApi extends BaseApi {
    
    getLichHoc(getLichHocParams: GetLichHocParams) {
        return new Promise<PaginatedResponse<LichHocDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/LichHoc`, { params: getLichHocParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getLichHocCaNhan(getLichHocParams: GetLichHocParams) {
        return new Promise<PaginatedResponse<LichHocDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/LichHoc/lichhoccanhan`, { params: getLichHocParams })
                .then((response) => {
                    resolve(response.data);
                }).catch((error) => {
                    reject(error);
                })
        });
    }
    getLichHocById(id: number) {
        return new Promise<LichHocDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/LichHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createLichHoc(lichHocDTO: LichHocDTO) {
        return new Promise<LichHocDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/LichHoc`,lichHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateLichHoc(id: number, lichHocDTO: LichHocDTO) {
        return new Promise<LichHocDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/LichHoc/${id}`,lichHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteLichHoc(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/LichHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new LichHocApi();
