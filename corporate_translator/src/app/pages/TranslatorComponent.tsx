import useTranslation from "../../features/translator/hooks/useTranslation";
import type { Language, TranslationRequest, TranslationTone } from "../../types/translationTypes";
import { useState } from "react";
import { TranslationResultCard } from "../../components/TranslationResultCard";

export default function TranslatorComponent() {
    const { isLoading, result, error, fetchTranslation } = useTranslation();
    const [ textInput, setTextInput ] = useState("");
    const [ declaredTone, setDeclaredTone ] = useState<TranslationTone>('plain');
    const [ declaredLanguage, setDeclaredLanguage ] = useState<Language>('english');
    const [ targetLanguage, setTargetLanguage ] = useState<Language>('corporate');

    function handleTranslate(){
        const request: TranslationRequest = {
            text_input: textInput,
            declared_tone: declaredTone,
            declared_language: declaredLanguage,
            target_language: targetLanguage,
        }
        fetchTranslation(request);
        if(result) {
             console.log("Translation result: ", result);
             {/* Fill in the output component preview/details */}
            if(error) {
                console.log("Error while fetching the hook result: ", error);
            }
        }
    }

    return (
        <div className="translation-page">
            <h1>Text translation:</h1>
            <h2>Translate corporate into English/Swedish and vice-versa.</h2>
            <p><strong>Instructions:</strong> Enter the text you want to translate, select the desired tone and language. Click "Translate" afterwards.</p>
            <div className="translation-inputs">
                <label htmlFor="text_input">Text Input:</label>
                <textarea name="text_input" id="text_input" value={textInput} onChange={(e) => setTextInput(e.target.value)}></textarea>
                <label htmlFor="declared_tone">Declare the tone of your message:</label>
                <select name="declared_tone" id="declared_tone" value={declaredTone} onChange={(e) => setDeclaredTone(e.target.value as TranslationTone)}>
                   <option value="legal">Stricktly legal tone</option>
                   <option value="plain">Plain tone</option>
                   <option value="professional">Professional tone</option>
                   <option value="sarcastic">Sarcastic tone</option>
                   <option value="simple">Extremely simple tone</option>
                   <option value="friendly">Friendly tone</option>
                </select>

                <label htmlFor="declared_language">Which language is your text in?</label>
                <select name="declared_language" id="declared_language" value={declaredLanguage} onChange={(e) => setDeclaredLanguage(e.target.value as Language)}>
                   <option value="english">English</option>
                   <option value="swedish">Swedish</option>
                   <option value="corporate">Corporate</option>
                </select>
                <label htmlFor="target_language">Which language do you want to translate to?</label>
                <select name="target_language" id="target_language" value={targetLanguage} onChange={(e) => setTargetLanguage(e.target.value as Language)}>
                   <option value="english">English</option>
                   <option value="swedish">Swedish</option>
                   <option value="corporate">Corporate</option>
                </select>
                <button onClick={handleTranslate} disabled={isLoading}>Translate</button>
            </div>
            <div className="translation-output">
                <h2>Translation results:</h2>
                {isLoading && <p>Loading...</p>}
                {error && <p style={{color: 'red'}}>Error: {error}</p>}
                {result && <TranslationResultCard {...result} />}
            </div>
        </div>
    );
}