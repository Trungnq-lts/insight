

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { TrungTamDTO } from '@/models/TrungTamDTO';
export interface GetTrungTamParams extends Pagination {
   keywords? : string
}

class TrungTamApi extends BaseApi {
    
    getTrungTam(getTrungTamParams: GetTrungTamParams) {
        return new Promise<PaginatedResponse<TrungTamDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/TrungTam`, { params: getTrungTamParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getTrungTamById(id: number) {
        return new Promise<TrungTamDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/TrungTam/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createTrungTam(trungTamDTO: TrungTamDTO) {
        return new Promise<TrungTamDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/TrungTam`,trungTamDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateTrungTam(id: number, trungTamDTO: TrungTamDTO) {
        return new Promise<TrungTamDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/TrungTam/${id}`,trungTamDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteTrungTam(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/TrungTam/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new TrungTamApi();
