import type { Request, Response } from 'express';

export function getHealth(req: Request, res: Response)
{
    res.json({
        status:'ok',
        message: 'Corporate Translator backend is alive'
    });
}