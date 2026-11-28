import { UploadState } from './upload-state.enum';

export interface UploadItem {
  id: number;
  fileName: string;
  state: UploadState;
  message: string;
}
