

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { CamXucBinhLuanMXHDTO } from '@/models/CamXucBinhLuanMXHDTO';
export interface GetCamXucBinhLuanMXHParams extends Pagination {
   keywords? : string
}

class CamXucBinhLuanMXHApi extends BaseApi {
    
    getCamXucBinhLuanMXH(getCamXucBinhLuanMXHParams: GetCamXucBinhLuanMXHParams) {
        return new Promise<PaginatedResponse<CamXucBinhLuanMXHDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/CamXucBinhLuanMXH`, { params: getCamXucBinhLuanMXHParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getCamXucBinhLuanMXHById(id: number) {
        return new Promise<CamXucBinhLuanMXHDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/CamXucBinhLuanMXH/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createCamXucBinhLuanMXH(camXucBinhLuanMXHDTO: CamXucBinhLuanMXHDTO) {
        return new Promise<CamXucBinhLuanMXHDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/CamXucBinhLuanMXH`,camXucBinhLuanMXHDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateCamXucBinhLuanMXH(id: number, camXucBinhLuanMXHDTO: CamXucBinhLuanMXHDTO) {
        return new Promise<CamXucBinhLuanMXHDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/CamXucBinhLuanMXH/${id}`,camXucBinhLuanMXHDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteCamXucBinhLuanMXH(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/CamXucBinhLuanMXH/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new CamXucBinhLuanMXHApi();
