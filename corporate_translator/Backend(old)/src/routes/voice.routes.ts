import { Router } from 'express';
import {
    transcribeVoice,
    translateVoice
} from '../controllers/voice.controller';
import { UploadAudio } from '../middleware/upload.middleware';

const router = Router();

router.post('/transcribe', UploadAudio.single("audio"), transcribeVoice );
router.post('/translate', UploadAudio.single("audio"), translateVoice);

export default router;