import { Request, Response, NextFunction } from "express";
import { transcribeAudioFile } from "../services/transcription.service";
import { translateCorporateText } from "../services/translation.service";
import { deleteFileIfExists } from "../utils/fileCleanup";

export async function transcribeVoice({
  req,
  res,
  next,
}: {
  req: Request;
  res: Response;
  next: NextFunction;
}) {
  try {
    if (!req.file) {
      return res.status(400).json({ Error: "No audio file found." });
    }

    const transcription = transcribeAudioFile(req.file.path);
    await deleteFileIfExists(req.file.path);

    return res.json({
      transcript: transcription,
    });
  } catch (error) {
    if (req.file) {
      deleteFileIfExists(req.file.path);
    }
    next(error);
  }
}


export async function translateVoice({
    req, res, next
} : { req: Request, res: Response, next: NextFunction})
{
    try{
        const { target_language = "", declared_language = "", declared_tone = "" } = req.body;
        if(!req.file){
            return res.status(400).json({ Error: "File is missing. "});
        }
        const transcript = await transcribeAudioFile(req.file.path);
        const translatedText = await translateCorporateText({
            text_input: transcript,
            declared_language,
            target_language,
            declared_tone
        });
        await deleteFileIfExists(req.file.path);
        return res.json({
            transcript,
            translatedText
        })

    } catch(error){
        if(req.file){
            deleteFileIfExists(req.file.path);
        }
        next(error);
    }
}