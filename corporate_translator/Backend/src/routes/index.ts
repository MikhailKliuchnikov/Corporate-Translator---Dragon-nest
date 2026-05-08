import { Router } from 'express';
import chatRoutes from './chat.routes';
import translateRoutes from './translate.routes';
import voiceRoutes from './voice.routes';
import healthRoutes from './health.routes';

export const router = Router()

router.use('/translate', translateRoutes);
router.use('/voice', voiceRoutes);
router.use('/chat', chatRoutes);
router.use('/health', healthRoutes);