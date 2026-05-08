import { useState } from 'react';
import type {
    TranslationRequest,
    TranslationResponse,
} from '../types/translationTypes';
import { TranslateText } from '../features/translator/services/translationApi';

// Custom hook to manage traslation 
export default function useTranslation() {
    const [ isLoading, setIsLoading ] = useState(false);
    const [ result, setResult ] = useState<TranslationResponse | null>(null);
    const [ error, setError ] = useState<string | null>(null);

    async function fetchTranslation(request: TranslationRequest){
        setIsLoading(true);
        setError(null);
        try {
            const response = await TranslateText(request);
            setResult(response);
        } catch (error) {
        setError(error instanceof Error ? error.message : 'Unknown error');
        } finally {
            setIsLoading(false);
        }
    }
    return { isLoading, result, error, fetchTranslation };
}