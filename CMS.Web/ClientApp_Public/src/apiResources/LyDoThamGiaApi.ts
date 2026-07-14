

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { LyDoThamGiaDTO } from '@/models/LyDoThamGiaDTO';
export interface GetLyDoParams extends Pagination {
   keywords? : string
}

class LyDoThamGiaApi extends BaseApi {
    
    getLyDo(getLyDoParams: GetLyDoParams) {
        return new Promise<PaginatedResponse<LyDoThamGiaDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/lydothamgia`, { params: getLyDoParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new LyDoThamGiaApi();
