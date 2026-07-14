import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { TagCongViecDTO } from '@/models/TaskManagement/TagCongViecDTO';
export interface GetTagCongViecParams extends Pagination {
   congViecId?:number;
   tagId?:number;
}

class TagCongViecApi extends BaseApi {
    
    getTagCongViec(getTagCongViecParams: GetTagCongViecParams) {
        return new Promise<PaginatedResponse<TagCongViecDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/TagCongViec`, { params: getTagCongViecParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    
    createTagCongViec(tagCongViecDTO: TagCongViecDTO) {
        return new Promise<TagCongViecDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/TagCongViec`,tagCongViecDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteTagCongViec(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/tagCongViec/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new TagCongViecApi();