import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { DanhGiaLamBaiTapDTO } from "@/models/DanhGiaLamBaiTapDTO";
export interface GetDanhGiaLamBaiTapParams extends Pagination {
  keywords?: string;
}
class DanhGiaLamBaiTapApi extends BaseApi {
  getDanhGiaLamBaiTap(getDanhGiaLamBaiTapParams: GetDanhGiaLamBaiTapParams) {
    return new Promise<PaginatedResponse<DanhGiaLamBaiTapDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/DanhGiaLamBaiTap`, { params: getDanhGiaLamBaiTapParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getDanhGiaLamBaiTapById(id: number) {
    return new Promise<DanhGiaLamBaiTapDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/DanhGiaLamBaiTap/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createDanhGiaLamBaiTap(trangThaiDTO: DanhGiaLamBaiTapDTO) {
    return new Promise<DanhGiaLamBaiTapDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/DanhGiaLamBaiTap`, trangThaiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateDanhGiaLamBaiTap(id: number, trangThaiDTO: DanhGiaLamBaiTapDTO) {
    return new Promise<DanhGiaLamBaiTapDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/DanhGiaLamBaiTap/${id}`, trangThaiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteDanhGiaLamBaiTap(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/DanhGiaLamBaiTap/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }

  tongHopDanhGiaLamBaiTap(hocVienId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(
        `api/DanhGiaLamBaiTap/tonghopdanhgialambaitap?hocVienId=${hocVienId}`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }

  tongHopDanhGiaLamBaiTapKhoaHoc(hocVienId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(
        `api/DanhGiaLamBaiTap/tonghopdanhgialambaitapkhoahoc?hocVienId=${hocVienId}`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }

  tongHopDanhGiaLamBaiTapMonHoc(hocVienId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(
        `api/DanhGiaLamBaiTap/tonghopdanhgialambaitapmonhoc?hocVienId=${hocVienId}`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }

  tongHopDanhGiaLamBaiTapMonth(hocVienId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(
        `api/DanhGiaLamBaiTap/tonghopdanhgialambaitapmonth?hocVienId=${hocVienId}`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }

  tongHopDanhGiaLamBaiTapWeek(hocVienId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(
        `api/DanhGiaLamBaiTap/tonghopdanhgialambaitapweek?hocVienId=${hocVienId}`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }

  danhGiaAllLamBaiTap() {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(
        `api/DanhGiaLamBaiTap/danhgiaalllambaitap`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }

  danhGiaLamBaiTapForHocVien(hocVienId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(
        `api/DanhGiaLamBaiTap/danhgialambaitapforhocvien?hocVienId=${hocVienId}`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new DanhGiaLamBaiTapApi();
