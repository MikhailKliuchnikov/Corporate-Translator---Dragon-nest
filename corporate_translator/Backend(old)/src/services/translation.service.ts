import { createTextResponse } from './openai.service';
import { corporateTranslatorPrompt } from "../utils/prompts";
import type { TranslationRequest, TranslationResponse } from '../types/translation.types'

export async function translateCorporateText(request: TranslationRequest){
    const { text_input, target_language, declared_tone } = request;

    const userPrompt = `
    Target language: ${target_language},
    Declared tone: ${declared_tone},
    User text: ${text_input}
    `

    return createTextResponse({
        systemPrompt: corporateTranslatorPrompt,
        userPrompt,
    });
}

