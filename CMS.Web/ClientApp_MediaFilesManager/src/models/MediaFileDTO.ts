

import { MediaFolderDTO } from '@/models/MediaFolderDTO';
import { MediaStorageDTO } from '@/models/MediaStorageDTO'; 

export interface MediaFileDTO { 
    id: number;
    fileKey: string;
    folderId: number;
    folder: MediaFolderDTO;
    name: string;
    alt: string;
    title: string;
    extension: string;
    mimeType: string;
    mediaType: string;
    size: number;
    pixelSize: number;
    metadata: string;
    width: number;
    height: number;
    createdOn: Date;
    updatedOn: Date;
    isTransient: boolean;
    deleted: boolean;
    hidden: boolean;
    version: number;
    mediaStorageId: number;
    mediaStorage: MediaStorageDTO;
}