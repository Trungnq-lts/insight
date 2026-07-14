import { HTTP } from "@/HTTPServices";
import { BaseApi } from "@/apiResources/BaseApi";
import {
  PaginatedResponse,
  Pagination,
} from "@/apiResources/PaginatedResponse";
import { ChatBotDTO } from "@/models/ChatBotDTO";
export interface GetChatBotParams extends Pagination {
  keywords?: string;
}

class ChatBotApi extends BaseApi {
  getChatBot(getChatBotParams: GetChatBotParams) {
    return new Promise<PaginatedResponse<ChatBotDTO>>(
      (resolve: any, reject: any) => {
        HTTP.get(`api/ChatBot`, { params: getChatBotParams })
          .then((response) => {
            resolve(response.data);
          })
          .catch((error) => {
            reject(error);
          });
      }
    );
  }
  getChatBotById(id: number) {
    return new Promise<ChatBotDTO>((resolve: any, reject: any) => {
      HTTP.get(`api/ChatBot/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createChatBot(trungTamDTO: ChatBotDTO) {
    return new Promise<ChatBotDTO>((resolve: any, reject: any) => {
      HTTP.post(`api/ChatBot`, trungTamDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  updateChatBot(id: number, trungTamDTO: ChatBotDTO) {
    return new Promise<ChatBotDTO>((resolve: any, reject: any) => {
      HTTP.put(`api/ChatBot/${id}`, trungTamDTO)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  deleteChatBot(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.delete(`api/ChatBot/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  blockChatBot(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.get(`api/ChatBot/block/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  unBlockChatBot(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.get(`api/ChatBot/unblock/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  createChatBotForHocVien(id: number) {
    return new Promise<200>((resolve: any, reject: any) => {
      HTTP.get(`api/ChatBot/createchatbotforhocvien/${id}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  sendMessages(idHocVien: number, msg: string) {
    const encodedCauHoi = encodeURIComponent(msg);
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(
        `api/ChatBot/sendmessages?idHocVien=${idHocVien}&msg=${encodedCauHoi}`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  sendMessagesFix(idHocVien: number, data: any, type: string) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.post(`api/ChatBot/${type}?idHocVien=${idHocVien}`, data)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getMessages(idHocVien: number) {
    return new Promise<any>((resolve: any, reject: any) => {
      HTTP.get(`api/ChatBot/getmessages?idHocVien=${idHocVien}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  checkChatBot(idHocVien: number) {
    return new Promise<boolean>((resolve: any, reject: any) => {
      HTTP.get(`api/ChatBot/checkchatbot?idHocVien=${idHocVien}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  checkChatBotExist(idHocVien: number) {
    return new Promise<boolean>((resolve: any, reject: any) => {
      HTTP.get(`api/ChatBot/checkchatbotexist?idHocVien=${idHocVien}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  getThongTinBaiTap(baiTapId: number) {
    return new Promise<boolean>((resolve: any, reject: any) => {
      HTTP.get(`api/ChatBot/getthongtinbaitap?baiTapId=${baiTapId}`)
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  }
  feedBackMessage(
    idHocVien: number,
    cauHoi: string,
    cauTraLoi: string,
    diemDanhGia: number,
    moTa: string
  ) {
    return new Promise<any>((resolve: any, reject: any) => {
      const encodedCauHoi = encodeURIComponent(cauHoi);
      const encodedCauTraLoi = encodeURIComponent(cauTraLoi);
      const encodedMoTa = encodeURIComponent(moTa);
      HTTP.get(
        `api/ChatBot/feedbackmessages?idHocVien=${idHocVien}&cauHoi=${encodedCauHoi}&cauTraLoi=${encodedCauTraLoi}&diemDanhGia=${diemDanhGia}&moTa=${encodedMoTa}`
      )
        .then((response) => {
          resolve(response.data);
        })
        .catch((error) => {
          console.log(error);

          reject(error);
        });
    });
  }
}
export default new ChatBotApi();
