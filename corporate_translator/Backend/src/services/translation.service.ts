import { createTextResponse } from './openai.service';
import { corporateTranslatorPrompt } from "../utils/prompts";
import type { TranslationRequest, TranslationResponse } from '../types/translation.types'

export async function translateCorporateText(request: TranslationRequest){
    const { inputText, targetLanguage, tone } = request;

    const userPrompt = `
    Target language: ${targetLanguage},
    Declared tone: ${tone},
    User text: ${inputText}
    `

    return createTextResponse({
        systemPrompt: corporateTranslatorPrompt,
        userPrompt,
    });
}

