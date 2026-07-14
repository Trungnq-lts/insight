

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { MucThongTinDTO } from '@/models/MucThongTinDTO';
export interface GetMucThongTinParams extends Pagination {
   keywords? : string
}

class MucThongTinApi extends BaseApi {
    
    getMucThongTin(getMucThongTinParams: GetMucThongTinParams) {
        return new Promise<PaginatedResponse<MucThongTinDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/MucThongTin`, { params: getMucThongTinParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getMucThongTinById(id: number) {
        return new Promise<MucThongTinDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/MucThongTin/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createMucThongTin(mucThongTinDTO: MucThongTinDTO) {
        return new Promise<MucThongTinDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/MucThongTin`,mucThongTinDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateMucThongTin(id: number, mucThongTinDTO: MucThongTinDTO) {
        return new Promise<MucThongTinDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/MucThongTin/${id}`,mucThongTinDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteMucThongTin(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/MucThongTin/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new MucThongTinApi();
