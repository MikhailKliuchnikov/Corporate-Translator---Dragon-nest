export type TranslationTone = 
|'legal' 
|'plain' 
|'professional' 
|'sarcastic' 
|'simple' 
|'friendly' ;

export type Language = 
|'corporate'
|'english' 
|'swedish' ;

export type TranslationRequest= {
    text_input: string;
    declared_tone: TranslationTone,
    declared_language: Language,
    target_language: Language,
}
export type TranslationResponse = {
    given_input: string;
    output: string;
    declared_tone: TranslationTone,
    declared_language: Language,
    confirmed_tone: TranslationTone,
    confirmed_language: Language,
    error: string | null,
}
