import dotenv from 'dotenv';

dotenv.config();

export const env = {
    port: process.env.PORT,
    openAiApiKey: process.env.OPENAI_API_KEY,
    frontendUrl: process.env.FRONTEND_URL
}

if(!env.openAiApiKey) {
    throw new Error("Open AI API key is missing.");
}