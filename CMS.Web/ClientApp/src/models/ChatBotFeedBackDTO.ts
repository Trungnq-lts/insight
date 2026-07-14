import { ChatBotDTO } from "@/models/ChatBotDTO";

export interface ChatBotFeedBackDTO {
  id: number;
  chatBotId: number;
  ngayDanhGia: Date;
  diemDanhGia: number;
  cauHoi: string;
  cauTraLoi: string;
  moTa: string;
  chatBot: ChatBotDTO;
}
