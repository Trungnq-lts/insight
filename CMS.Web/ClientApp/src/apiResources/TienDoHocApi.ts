

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { TienDoHocDTO } from '@/models/TienDoHocDTO';
export interface GetTienDoHocParams extends Pagination {
   keywords? : string
}

class TienDoHocApi extends BaseApi {
    
    getTienDoHoc(getTienDoHocParams: GetTienDoHocParams) {
        return new Promise<PaginatedResponse<TienDoHocDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/TienDoHoc`, { params: getTienDoHocParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getTienDoHocById(id: number) {
        return new Promise<TienDoHocDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/TienDoHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createTienDoHoc(tienDoHocDTO: TienDoHocDTO) {
        return new Promise<TienDoHocDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/TienDoHoc`,tienDoHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateTienDoHoc(id: number, tienDoHocDTO: TienDoHocDTO) {
        return new Promise<TienDoHocDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/TienDoHoc/${id}`,tienDoHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteTienDoHoc(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/TienDoHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new TienDoHocApi();
