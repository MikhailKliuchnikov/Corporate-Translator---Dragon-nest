import { Router } from 'express';
import {
    transcribeVoice,
    translateVoice
} from '../controllers/voice.controller';
import { uploadAudio } from '../middleware/upload.middleware';

const router = Router();

router.post('/transcribe', uploadAudio.single("audio"), transcribeVoice );
router.post('/translate', uploadAudio.single("audio"), translateVoice);

export default router;