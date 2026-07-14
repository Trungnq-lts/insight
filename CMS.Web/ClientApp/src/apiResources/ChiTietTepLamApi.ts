

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { ChiTietTepLamDTO } from '@/models/ChiTietTepLamDTO';
export interface GetChiTietTepLamParams extends Pagination {
   keywords? : string
}

class ChiTietTepLamApi extends BaseApi {
    
    getChiTietTepLam(getChiTietTepLamParams: GetChiTietTepLamParams) {
        return new Promise<PaginatedResponse<ChiTietTepLamDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/ChiTietTepLam`, { params: getChiTietTepLamParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getChiTietTepLamById(id: number) {
        return new Promise<ChiTietTepLamDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/ChiTietTepLam/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createChiTietTepLam(chiTietTepLamDTO: ChiTietTepLamDTO) {
        return new Promise<ChiTietTepLamDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/ChiTietTepLam`,chiTietTepLamDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateChiTietTepLam(id: number, chiTietTepLamDTO: ChiTietTepLamDTO) {
        return new Promise<ChiTietTepLamDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/ChiTietTepLam/${id}`,chiTietTepLamDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteChiTietTepLam(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/ChiTietTepLam/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new ChiTietTepLamApi();
