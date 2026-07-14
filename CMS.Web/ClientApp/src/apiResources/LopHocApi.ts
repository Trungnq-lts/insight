

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { LopHocDTO } from '@/models/LopHocDTO';
export interface GetLopHocParams extends Pagination {
   keywords? : string
}

class LopHocApi extends BaseApi {
    
    getLopHoc(getLopHocParams: GetLopHocParams) {
        return new Promise<PaginatedResponse<LopHocDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/LopHoc`, { params: getLopHocParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getLopHocById(id: number) {
        return new Promise<LopHocDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/LopHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createLopHoc(lopHocDTO: LopHocDTO) {
        return new Promise<LopHocDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/LopHoc`,lopHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateLopHoc(id: number, lopHocDTO: LopHocDTO) {
        return new Promise<LopHocDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/LopHoc/${id}`,lopHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteLopHoc(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/LopHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new LopHocApi();
