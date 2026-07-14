import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { TepYeuCauDTO } from '@/models/TepYeuCauDTO';
export interface GetTepYeuCauParams extends Pagination {
   keywords? : string
}

class TepYeuCauApi extends BaseApi {
    
    getTepYeuCau(getTepYeuCauParams: GetTepYeuCauParams) {
        return new Promise<PaginatedResponse<TepYeuCauDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/TepYeuCau`, { params: getTepYeuCauParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getTepYeuCauById(id: number) {
        return new Promise<TepYeuCauDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/TepYeuCau/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createTepYeuCau(tepYeuCauDTO: TepYeuCauDTO) {
        return new Promise<TepYeuCauDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/TepYeuCau`,tepYeuCauDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateTepYeuCau(id: number, tepYeuCauDTO: TepYeuCauDTO) {
        return new Promise<TepYeuCauDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/TepYeuCau/${id}`,tepYeuCauDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteTepYeuCau(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/TepYeuCau/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new TepYeuCauApi();
