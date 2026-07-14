import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { DeThiDTO } from "@/models/TestOnline/DeThiDTO";
import { ChiTietBaiThiDTO } from "../models/TestOnline/ChiTietBaiThiDTO";
import { BaiThiDTO } from "../models/TestOnline/BaiThiDTO";
export interface GetDeThiParams extends Pagination {
  keywords?: string;
  linhVucThiId?: number;
  tuNgayTao?: Date;
  denNgayTao?: Date;
  daXuatBan?: any;
  tuSoBaiNop?: number;
  denSoBaiNop?: number;
}
export interface GetDSDeThiHocVienParams extends Pagination {
  keywords?: string;
  linhVucThiId?: any;
}
class DeThiApi extends BaseApi {
  getDeThi(getDeThiParams: GetDeThiParams) {
    return new Promise<PaginatedResponse<DeThiDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/DeThi`, { params: getDeThiParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getDSDeThiHocVien(getDSDeThiHocVienParams: GetDSDeThiHocVienParams) {
    return new Promise<PaginatedResponse<DeThiDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/DeThi/danhsachdethi`, { params: getDSDeThiHocVienParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getDeThiById(id: number) {
    return new Promise<DeThiDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/DeThi/${id}/details`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getGioiThieuDeThi(id: number) {
    return new Promise<DeThiDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/DeThi/${id}/intro`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getThongTinCaiDatDeThi(id: number) {
    return new Promise<DeThiDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/DeThi/${id}/thongtincaidat`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  xuatBanDeThi(deThiDTO: DeThiDTO) {
    return new Promise<DeThiDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/DeThi`, deThiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  luuNhapDeThi(deThiDTO: DeThiDTO) {
    return new Promise<DeThiDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/DeThi/luunhap`, deThiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateDeThi(id: number, deThiDTO: DeThiDTO) {
    return new Promise<DeThiDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/DeThi/${id}`, deThiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteDeThi(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/DeThi/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  // submitDeThi(deThiId: number, cauTraLoiDTO: ChiTietBaiThiDTO[]) {
  //   return new Promise<DeThiDTO>((resolve: any, reject: any) => {
  //     HTTP.post(`api/DeThi/${deThiId}`, cauTraLoiDTO)
  //       .then((response) => {
  //         resolve(response.data);
  //       })
  //       .catch((error) => {
  //         reject(error);
  //       });
  //   });
  // }
  submitCauTraLoi(deThiId: number, cauTraLoiDTO: ChiTietBaiThiDTO) {
    return new Promise<DeThiDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/DeThi/${deThiId}/submit`, cauTraLoiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  nopBaiThi(deThiId: number, cauTraLoiDTO: ChiTietBaiThiDTO) {
    return new Promise<DeThiDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/DeThi/${deThiId}/complete`, cauTraLoiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getKetQuaDeThi(deThiId: number) {
    return new Promise<BaiThiDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/DeThi/${deThiId}/ketqua`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getKetQuaDeThiHocVien(deThiId: number, account: string) {
    return new Promise<BaiThiDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/DeThi/${deThiId}/ketqua/${account}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  checkKetQua(deThiId: number) {
    return new Promise<BaiThiDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/DeThi/${deThiId}/checkketqua`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getThoiGianConLai(deThiId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(`api/DeThi/${deThiId}/thoigian`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateDiemCham(chiTietBaiThiId: number, chiTietBaiThiDTO: ChiTietBaiThiDTO) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.put(`api/DeThi/chamdiem/${chiTietBaiThiId}`, chiTietBaiThiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  baoDiemManual(baiThiDTO: BaiThiDTO) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.put(`api/DeThi/baodiem`, baiThiDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  demSoBaiNop(deThiId: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(`api/DeThi/${deThiId}/sobainop`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
}
export default new DeThiApi();
