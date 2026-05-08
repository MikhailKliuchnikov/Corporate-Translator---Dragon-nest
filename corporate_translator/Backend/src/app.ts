import express  from "express";
import cors from 'cors';
import { router } from './routes/index';
import { corsOptions } from './config/cors';
import { errorMiddleware } from './middleware/errorMiddleware';
import { apiRateLimiter } from './middleware/rateLimit';

export const app = express();

app.use(cors(corsOptions));
app.use(express.json({ limit: '1mb' }));

app.use('/api', apiRateLimiter);
app.use('/api', router);

app.use(errorMiddleware);