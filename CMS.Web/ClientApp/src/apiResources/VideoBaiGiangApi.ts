

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { VideoBaiGiangDTO } from '@/models/VideoBaiGiangDTO';
export interface GetVideoBaiGiangParams extends Pagination {
    keywords?: string,
    defaultHostId?: number
}

class VideoBaiGiangApi extends BaseApi {
    
    getVideoBaiGiang(getVideoBaiGiangParams: GetVideoBaiGiangParams) {
        return new Promise<PaginatedResponse<VideoBaiGiangDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/VideoBaiGiang`, { params: getVideoBaiGiangParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getVideoBaiGiangById(id: number) {
        return new Promise<VideoBaiGiangDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/VideoBaiGiang/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createVideoBaiGiang(videoBaiGiangDTO: VideoBaiGiangDTO) {
        return new Promise<VideoBaiGiangDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/VideoBaiGiang`,videoBaiGiangDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateVideoBaiGiang(id: number, videoBaiGiangDTO: VideoBaiGiangDTO) {
        return new Promise<VideoBaiGiangDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/VideoBaiGiang/${id}`,videoBaiGiangDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteVideoBaiGiang(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/VideoBaiGiang/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new VideoBaiGiangApi();
