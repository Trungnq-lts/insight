

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { MucDoDTO } from '@/models/TestOnline/MucDoDTO';
export interface GetMucDoParams extends Pagination {
   keywords? : string
}

class MucDoApi extends BaseApi {
    
    getMucDo(getMucDoParams: GetMucDoParams) {
        return new Promise<PaginatedResponse<MucDoDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/MucDo`, { params: getMucDoParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getMucDoById(id: number) {
        return new Promise<MucDoDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/MucDo/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createMucDo(mucDoDTO: MucDoDTO) {
        return new Promise<MucDoDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/MucDo`,mucDoDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateMucDo(id: number, mucDoDTO: MucDoDTO) {
        return new Promise<MucDoDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/MucDo/${id}`,mucDoDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteMucDo(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/MucDo/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new MucDoApi();
