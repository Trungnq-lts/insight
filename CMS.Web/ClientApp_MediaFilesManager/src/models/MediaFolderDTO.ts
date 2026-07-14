

import { MediaFileDTO } from '@/models/MediaFileDTO'; 

export interface MediaFolderDTO { 
    id: number;
    parentId: number;
    parent: MediaFolderDTO;
    name: string;
    slug: string;
    canDetectTracks: boolean;
    children: MediaFolderDTO[];
    metadata: string;
    filesCount: number;
    isPublic: boolean;
    isProtected: boolean;
    isPrivate: boolean;
    files: MediaFileDTO[];
}