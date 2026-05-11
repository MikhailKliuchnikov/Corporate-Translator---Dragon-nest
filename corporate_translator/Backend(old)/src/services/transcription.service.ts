import { createAudioTranscribe } from "./openai.service";

export async function transcribeAudioFile(filePath: string){
    return createAudioTranscribe(filePath);
}