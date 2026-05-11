import { env } from "./env";
import type { CorsOptions } from 'cors'

export const corsOptions: CorsOptions = {
    origin: env.frontendUrl
}