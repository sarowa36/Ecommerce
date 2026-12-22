class FileUploadValue {
    file: File | null = null;
    link: string = "";
    isUploaded: boolean = false;
    constructor(p?: Partial<FileUploadValue>) {
        if (p)
            Object.assign(this, p);
    }
}
export {FileUploadValue};