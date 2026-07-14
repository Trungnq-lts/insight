

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { GoiKhoaHocDTO } from '@/models/GoiKhoaHocDTO';
export interface GetGoiKhoaHocParams extends Pagination {
   khoaHocId : number
}

class GoiKhoaHocApi extends BaseApi {
    
    getGoiKhoaHoc(getGoiKhoaHocParams: GetGoiKhoaHocParams) {
        return new Promise<PaginatedResponse<GoiKhoaHocDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/GoiKhoaHoc`, { params: getGoiKhoaHocParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getGoiKhoaHocById(id: number) {
        return new Promise<GoiKhoaHocDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/GoiKhoaHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createGoiKhoaHoc(goiKhoaHocDTO: GoiKhoaHocDTO) {
        return new Promise<GoiKhoaHocDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/GoiKhoaHoc`,goiKhoaHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateGoiKhoaHoc(id: number, goiKhoaHocDTO: GoiKhoaHocDTO) {
        return new Promise<GoiKhoaHocDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/GoiKhoaHoc/${id}`,goiKhoaHocDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteGoiKhoaHoc(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/GoiKhoaHoc/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new GoiKhoaHocApi();
