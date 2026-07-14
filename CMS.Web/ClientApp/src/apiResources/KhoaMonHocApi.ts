

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { KhoaMonHocDTO } from '@/models/KhoaMonHocDTO';
export interface GetKhoaMonHocParams extends Pagination {
    keywords?: string,
    khoaHocId?:number
}

class KhoaMonHocApi extends BaseApi {
    
    getKhoaMonHoc(getKhoaMonHocParams: GetKhoaMonHocParams) {
        return new Promise<PaginatedResponse<KhoaMonHocDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/KhoaMonHoc`, { params: getKhoaMonHocParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getKhoaMonHocById(id: number) {
        return new Promise<KhoaMonHocDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/KhoaMonHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createKhoaMonHoc(khoaMonHocDTO: KhoaMonHocDTO) {
        return new Promise<KhoaMonHocDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/KhoaMonHoc`,khoaMonHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateKhoaMonHoc(id: number, khoaMonHocDTO: KhoaMonHocDTO) {
        return new Promise<KhoaMonHocDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/KhoaMonHoc/${id}`,khoaMonHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteKhoaMonHoc(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/KhoaMonHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new KhoaMonHocApi();
