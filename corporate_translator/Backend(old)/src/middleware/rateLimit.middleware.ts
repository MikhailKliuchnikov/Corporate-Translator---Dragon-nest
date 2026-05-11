import { rateLimit } from 'express-rate-limit';

export const apiRateLimiter = rateLimit({
    windowMs: 60 * 1000,
    limit: 30,
    standardHeaders: true,
    legacyHeaders: false
});