import OpenAi from "openai";
import fs from "fs";
import { env } from "../config/env";

const openAi = new OpenAi({
  apiKey: env.openAiApiKey,
});

export async function createTextResponse(params: {
  systemPrompt: string;
  userPrompt: string;
}){
    const response = openAi.responses.create({
        model: 'gpt-4.1-mini',
        input: [
            {
            role: 'system',
            content: params.systemPrompt,
            },
            {
                role: 'user',
                content: params.userPrompt,
            }
        ]
    });

    return (await response).output_text;
}


export async function createAudioTranscribe(filePath: string){
    const transcription = await openAi.audio.transcriptions.create({
        model: "gpt-4o-mini-transcribe'",
        file: fs.createReadStream(filePath)
    })

    return transcription.text;
}
