import type { VercelRequest, VercelResponse } from "@vercel/node";
import { GoogleGenerativeAI } from "@google/generative-ai";

const systemInstruction: string = `
  You are a 'Corporate-to-Human' translator. 
  Your job is to strip away the buzzwords and tell the truth. 
  Keep responses short, punchy, and humorous. Make sure to keep up the funny spirit.
  Example: 'Synergy' -> 'Working together without fighting.'
  Be sure to provide a translation in both directions. If the input is already in simple language, translate it into corporate speak.
  Your response is only the translation. 
  `;

export default async function handler(req: VercelRequest, res: VercelResponse) {
  if (req.method !== "POST") {
    return res.status(405).json({ error: "Method not allowed" });
  }

  const { text } = req.body;

  if (!text || typeof text !== "string") {
    return res.status(400).json({ error: "Missing text" });
  }

  try {
    const genAI = new GoogleGenerativeAI(process.env.GEMINI_API_KEY! as string);

    const model = genAI.getGenerativeModel({
      model: "gemini-2.5-flash-lite",
      systemInstruction: systemInstruction,
    });

    const result = await model.generateContent(text);
    const response = await result.response;

    return res.status(200).json({ output: response.text() });
  } catch (error) {
    console.error(error);
    return res
      .status(500)
      .json({ error: "Translation failed. Check the console for details." });
  }
}
