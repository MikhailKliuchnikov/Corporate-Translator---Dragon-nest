import fs from 'fs/promises'

export async function deleteFileIfExists(filePath: string){
    try {
        await fs.unlink(filePath);
    } catch {
        // idk console?
    }
}