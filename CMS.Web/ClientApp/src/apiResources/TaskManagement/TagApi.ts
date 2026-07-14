import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { TagDTO } from '@/models/TaskManagement/TagDTO';
export interface GetTagParams extends Pagination {
   keywords? : string
}

class TagApi extends BaseApi {
    
    getTag(getTagParams: GetTagParams) {
        return new Promise<PaginatedResponse<TagDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/Tag`, { params: getTagParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    
    createTag(tagDTO: TagDTO) {
        return new Promise<TagDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/Tag`,tagDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteTag(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/tag/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getTagByTenTag(tenTag: string) {
        return new Promise<TagDTO>((resolve: any, reject: any) => {
          HTTP.get(`api/tag/${tenTag}`)
            .then((response) => {
              resolve(response.data);
            })
            .catch((error) => {
              reject(error);
            });
        });
      }
}
export default new TagApi();