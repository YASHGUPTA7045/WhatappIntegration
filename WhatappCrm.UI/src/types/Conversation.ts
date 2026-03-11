import type { Contact } from './Contact';

export interface Conversation {
    id: string;
    contactId: string;
    contact: Contact;
    lastMessageAt: string;
    createdAt: string;
}
