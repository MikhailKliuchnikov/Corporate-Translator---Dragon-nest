import { Request, Response, NextFunction } from 'express';
import { translateCorporateText } from '../services/translation.service';
import { TranslationRequest } from '../types/translation.types';

export async function translateText(
    req: Request,
    res: Response,
    next: NextFunction
)
{
    try {
        const { inputText, targetLanguage, tone, declaredLanguage} = req.body;
        if(!inputText || !targetLanguage || !tone){
            return res.status(400).json({
                error: 'Input text, language or tone missing. Check your inputs.'
            })
        }
        const customRequest: TranslationRequest = { 
            text_input: inputText,
            target_language: targetLanguage,
            declared_tone: tone,
            declared_language: declaredLanguage

        }
        const translatedResult = await translateCorporateText(customRequest);
        return res.json({
            result: translatedResult
        });
    } catch(error){
        console.log("Error while dealing with translate controller.")
        next(error);
    }
}