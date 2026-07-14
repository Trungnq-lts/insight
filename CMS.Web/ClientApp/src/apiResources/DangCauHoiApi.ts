

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { DangCauHoiDTO } from '@/models/TestOnline/DangCauHoiDTO';
export interface GetDangCauHoiParams extends Pagination {
   keywords? : string
}

class DangCauHoiApi extends BaseApi {
    
    getDangCauHoi(getDangCauHoiParams: GetDangCauHoiParams) {
        return new Promise<PaginatedResponse<DangCauHoiDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/DangCauHoi`, { params: getDangCauHoiParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getDangCauHoiById(id: number) {
        return new Promise<DangCauHoiDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/DangCauHoi/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createDangCauHoi(dangCauHoiDTO: DangCauHoiDTO) {
        return new Promise<DangCauHoiDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/DangCauHoi`,dangCauHoiDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateDangCauHoi(id: number, dangCauHoiDTO: DangCauHoiDTO) {
        return new Promise<DangCauHoiDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/DangCauHoi/${id}`,dangCauHoiDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteDangCauHoi(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/DangCauHoi/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new DangCauHoiApi();
