

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { GoiChuongTrinhDTO } from '@/models/GoiChuongTrinhDTO';
export interface GetGoiChuongTrinhParams extends Pagination {
   keywords? : string
}

class GoiChuongTrinhApi extends BaseApi {
    
    getGoiChuongTrinh(getGoiChuongTrinhParams: GetGoiChuongTrinhParams) {
        return new Promise<PaginatedResponse<GoiChuongTrinhDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/GoiChuongTrinh`, { params: getGoiChuongTrinhParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getGoiChuongTrinhById(id: number) {
        return new Promise<GoiChuongTrinhDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/GoiChuongTrinh/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createGoiChuongTrinh(goiChuongTrinhDTO: GoiChuongTrinhDTO) {
        return new Promise<GoiChuongTrinhDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/GoiChuongTrinh`,goiChuongTrinhDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateGoiChuongTrinh(id: number, goiChuongTrinhDTO: GoiChuongTrinhDTO) {
        return new Promise<GoiChuongTrinhDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/GoiChuongTrinh/${id}`,goiChuongTrinhDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteGoiChuongTrinh(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/GoiChuongTrinh/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new GoiChuongTrinhApi();
