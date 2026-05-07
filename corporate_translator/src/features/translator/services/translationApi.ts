import type {
    TranslationRequest,
    TranslationResponse,
} from '../../../types/translationTypes';

const API_URL = 'link';

// Function sends a TranslationRequest to backend and recieves a TranslationResponse typed file.
export async function TranslateText(
    request: TranslationRequest
): Promise<TranslationResponse> {
    const response = await fetch(API_URL, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(request),
    });
    // Check if error is != null - give an error response
    if(!response.ok){
         return {
            given_input: request.text_input,
            output: "",
            declared_tone: request.declared_tone,
            declared_language: request.declared_language,
            confirmed_tone: request.declared_tone,
            confirmed_language: request.declared_language,
            error: `API Error: ${response.statusText}`,
        };
    }
    const data = await response.json();
    return {
        given_input: request.text_input,
        output: data.translated_output,
        declared_tone: request.declared_tone,
        declared_language: request.declared_language,
        confirmed_tone: data.confirmed_tone,
        confirmed_language: data.confirmed_language,
        error: null,
    }
}

