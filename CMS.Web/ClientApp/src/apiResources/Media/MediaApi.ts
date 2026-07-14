import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { MediaFolderDTO } from "@/models/Media/MediaFolderDTO";
export interface GetFoldersParams extends Pagination {
  keywords?: string;
}
export interface GetMyFoldersParams extends Pagination {
  keywords?: string;
  parentId?: number;
}
export interface GetMyFilesParams extends Pagination {
  keywords?: string;
  folderId?: number;
}

class MediaApi extends BaseApi {
  getFolders(getFoldersParams: GetFoldersParams) {
    return new Promise<PaginatedResponse<MediaFolderDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/Media`, { params: getFoldersParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getMyFolders(getMyFoldersParams: GetMyFoldersParams) {
    return new Promise<PaginatedResponse<MediaFolderDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/Media/myfolders`, { params: getMyFoldersParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getMyFiles(getMyFilesParams: GetMyFilesParams) {
    return new Promise<PaginatedResponse<MediaFolderDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/Media/myfiles`, { params: getMyFilesParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getMyFolderDetail(folderId: number) {
    return new Promise<MediaFolderDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/Media/myfolder/${folderId}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteMyFolder(folderId: number) {
    return new Promise<MediaFolderDTO>((resolve: any, reject: any) => {
      HTTP.delete(`api/Media/myfolder/${folderId}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteMyFile(fileId: number) {
    return new Promise<MediaFolderDTO>((resolve: any, reject: any) => {
      HTTP.delete(`api/Media/myfile/${fileId}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createMyFolder(folder: MediaFolderDTO) {
    return new Promise<MediaFolderDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/Media/myfolder`, folder)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  // tài liệu
  uploadFile(folderId: number, formData: FormData, onUploadProgress: any) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.post(`api/Media/myfolder/${folderId}/upload`, formData, {
        headers: { "Content-Type": "multipart/form-data" },
        onUploadProgress: onUploadProgress,
      })
        .then((response: any) => {
          resolve(response.data);
        })
        .catch((error: any) => {
          reject(error);
        });
    });
  }
  //Bài tập
  uploadFileBaiTap(
    chiTietTepLamId: number,
    isTransient: boolean,
    formData: FormData,
    onUploadProgress: any
  ) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.post(
        `api/Media/baitap/${chiTietTepLamId}/upload/${isTransient}`,
        formData,
        {
          headers: { "Content-Type": "multipart/form-data" },
          onUploadProgress: onUploadProgress,
        }
      )
        .then((response: any) => {
          resolve(response.data);
        })
        .catch((error: any) => {
          reject(error);
        });
    });
  }
}
export default new MediaApi();
