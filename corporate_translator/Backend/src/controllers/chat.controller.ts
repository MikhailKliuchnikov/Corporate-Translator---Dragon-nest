import { Request, Response, NextFunction } from 'express';
import { createChatReply } from '../services/chat.service';

export async function sendChatMessage(
    { req, res, next } : { req: Request, res: Response, next: NextFunction })
    {
        const { messages } = req.body;
        try {
            if(!Array.isArray(messages)){
                res.status(400).json({ Error: 'Messages should be an array'});
            }
            const reply = await createChatReply(messages);
            return res.json({ reply: reply });
        } catch(error) {
            next(error);
        }
    }