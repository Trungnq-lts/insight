import {QuyenDTO} from './QuyenDTO'
export interface QuyenDuAnDTO{
  id: number,
  duAnId?:number,
  quyenId?:number,
  quyen: QuyenDTO,
}