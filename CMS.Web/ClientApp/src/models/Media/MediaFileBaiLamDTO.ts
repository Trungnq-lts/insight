import { ChiTietTepLamDTO } from "@/models/ChiTietTepLamDTO";
import { MediaFileDTO } from "./MediaFileDTO";

export interface MediaFileBaiLamDTO {
  id: number;
  mediaFileId: number;
  chiTietTepLamId: number;
  chiTietTepLam: ChiTietTepLamDTO;
  mediaFile: MediaFileDTO;
}
