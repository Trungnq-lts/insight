

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { GiamSatDiemDanhDTO } from '@/models/GiamSatDiemDanhDTO';
export interface GetGiamSatDiemDanhParams extends Pagination {
   keywords? : string
}

class GiamSatDiemDanhApi extends BaseApi {
    
    getGiamSatDiemDanh(getGiamSatDiemDanhParams: GetGiamSatDiemDanhParams) {
        return new Promise<PaginatedResponse<GiamSatDiemDanhDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/GiamSatDiemDanh`, { params: getGiamSatDiemDanhParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getGiamSatDiemDanhById(id: number) {
        return new Promise<GiamSatDiemDanhDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/GiamSatDiemDanh/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createGiamSatDiemDanh(giamSatDiemDanhDTO: GiamSatDiemDanhDTO) {
        return new Promise<GiamSatDiemDanhDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/GiamSatDiemDanh`,giamSatDiemDanhDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateGiamSatDiemDanh(id: number, giamSatDiemDanhDTO: GiamSatDiemDanhDTO) {
        return new Promise<GiamSatDiemDanhDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/GiamSatDiemDanh/${id}`,giamSatDiemDanhDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteGiamSatDiemDanh(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/GiamSatDiemDanh/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new GiamSatDiemDanhApi();
