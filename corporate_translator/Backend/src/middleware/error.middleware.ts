import { Request, Response, NextFunction } from 'express';

export function errorMiddleware(
    error: unknown,
    req: Request,
    res: Response,
    next: NextFunction
){
    console.log(error);
    res.status(500).json({ Error: 'Something went wrong. Hi from error middleware!' });
}