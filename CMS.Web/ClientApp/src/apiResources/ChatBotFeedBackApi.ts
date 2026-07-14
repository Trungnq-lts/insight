

import { HTTP } from '@/HTTPServices';
import { BaseApi } from '@/apiResources/BaseApi';
import { PaginatedResponse, Pagination } from '@/apiResources/PaginatedResponse';
import { ChatBotFeedBackDTO } from '@/models/ChatBotFeedBackDTO';
export interface GetChatBotFeedBackParams extends Pagination {
   keywords? : string
}

class ChatBotFeedBackApi extends BaseApi {
    
    getChatBotFeedBack(getChatBotFeedBackParams: GetChatBotFeedBackParams) {
        return new Promise<PaginatedResponse<ChatBotFeedBackDTO>>((resolve: any, reject: any) => {
            HTTP.get(`api/ChatBotFeedBack`, { params: getChatBotFeedBackParams })
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    getChatBotFeedBackById(id: number) {
        return new Promise<ChatBotFeedBackDTO>((resolve: any, reject: any) => {
            HTTP.get(`api/ChatBotFeedBack/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    createChatBotFeedBack(trungTamDTO: ChatBotFeedBackDTO) {
        return new Promise<ChatBotFeedBackDTO>((resolve: any, reject: any) => {
            HTTP.post(`api/ChatBotFeedBack`,trungTamDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    updateChatBotFeedBack(id: number, trungTamDTO: ChatBotFeedBackDTO) {
        return new Promise<ChatBotFeedBackDTO>((resolve: any, reject: any) => {
            HTTP.put(`api/ChatBotFeedBack/${id}`,trungTamDTO)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
    deleteChatBotFeedBack(id: number) {
        return new Promise<200>((resolve: any, reject: any) => {
            HTTP.delete(`api/ChatBotFeedBack/${id}`)
            .then((response) => {
                resolve(response.data);
            }).catch((error) => {
                reject(error);
            })
        });
    }
}
export default new ChatBotFeedBackApi();
