import { createTextResponse } from './openai.service'
import { chatPrompt } from '../utils/prompts'
import { ChatMessage } from '../types/chat.types'

export async function createChatReply(messages: ChatMessage[]){
    const conversationText = messages
    .map((m) => `Role: ${m.role}, message: ${m.content}`)
    .join("\n");
    
    return createTextResponse({
        systemPrompt: chatPrompt,
        userPrompt: conversationText,
    });
}