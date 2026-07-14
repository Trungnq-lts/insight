

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { DapAnCauHoiDTO } from '@/models/TestOnline/DapAnCauHoiDTO';
export interface GetDapAnCauHoiParams extends Pagination {
   cauHoiId: number
}

class DapAnCauHoiApi extends BaseApi {
    
    getDapAnCauHoi(getDapAnCauHoiParams: GetDapAnCauHoiParams) {
        return new Promise<PaginatedResponse<DapAnCauHoiDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/DapAnCauHoi`, { params: getDapAnCauHoiParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getDapAnCauHoiById(id: number) {
        return new Promise<DapAnCauHoiDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/DapAnCauHoi/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createDapAnCauHoi(dapAnCauHoiDTO: DapAnCauHoiDTO) {
        return new Promise<DapAnCauHoiDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/DapAnCauHoi`,dapAnCauHoiDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateDapAnCauHoi(id: number, dapAnCauHoiDTO: DapAnCauHoiDTO) {
        return new Promise<DapAnCauHoiDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/DapAnCauHoi/${id}`,dapAnCauHoiDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteDapAnCauHoi(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/DapAnCauHoi/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new DapAnCauHoiApi();
