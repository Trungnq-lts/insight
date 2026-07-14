

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { LinhVucThiDTO } from '@/models/TestOnline/LinhVucThiDTO';
export interface GetLinhVucThiParams extends Pagination {
   keywords? : string
}

class LinhVucThiApi extends BaseApi {
    
    getLinhVucThi(getLinhVucThiParams: GetLinhVucThiParams) {
        return new Promise<PaginatedResponse<LinhVucThiDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/LinhVucThi`, { params: getLinhVucThiParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getLinhVucThiById(id: number) {
        return new Promise<LinhVucThiDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/LinhVucThi/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createLinhVucThi(linhVucThiDTO: LinhVucThiDTO) {
        return new Promise<LinhVucThiDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/LinhVucThi`,linhVucThiDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateLinhVucThi(id: number, linhVucThiDTO: LinhVucThiDTO) {
        return new Promise<LinhVucThiDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/LinhVucThi/${id}`,linhVucThiDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteLinhVucThi(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/LinhVucThi/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new LinhVucThiApi();
