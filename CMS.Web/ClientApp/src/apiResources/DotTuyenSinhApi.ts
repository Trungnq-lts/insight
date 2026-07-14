

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { DotTuyenSinhDTO } from '@/models/DotTuyenSinhDTO';
export interface GetDotTuyenSinhParams extends Pagination {
   keywords? : string
}

class DotTuyenSinhApi extends BaseApi {
    
    getDotTuyenSinh(getDotTuyenSinhParams: GetDotTuyenSinhParams) {
        return new Promise<PaginatedResponse<DotTuyenSinhDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/DotTuyenSinh`, { params: getDotTuyenSinhParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getDotTuyenSinhById(id: number) {
        return new Promise<DotTuyenSinhDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/DotTuyenSinh/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createDotTuyenSinh(dotTuyenSinhDTO: DotTuyenSinhDTO) {
        return new Promise<DotTuyenSinhDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/DotTuyenSinh`,dotTuyenSinhDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateDotTuyenSinh(id: number, dotTuyenSinhDTO: DotTuyenSinhDTO) {
        return new Promise<DotTuyenSinhDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/DotTuyenSinh/${id}`,dotTuyenSinhDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteDotTuyenSinh(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/DotTuyenSinh/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new DotTuyenSinhApi();
