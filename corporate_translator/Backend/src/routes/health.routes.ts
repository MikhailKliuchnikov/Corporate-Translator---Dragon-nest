import { Router } from 'express';
import { GetHealth } from '../controllers/health.controller';

const router = Router();

router.get('/', GetHealth);

export default router;