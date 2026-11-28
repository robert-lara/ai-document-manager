import { UploadPlacement } from './upload-placement.enum';

export interface UploadRequest {
  uploadId: number;
  file: File;
  folderId: string | null;
  placement: UploadPlacement;
}
