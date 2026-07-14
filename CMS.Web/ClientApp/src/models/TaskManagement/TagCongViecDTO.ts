
import { TagDTO } from './TagDTO';

export interface TagCongViecDTO { 
  id: number;
  tagId?:number;
  congViecId?:number;
  tag:TagDTO;
}