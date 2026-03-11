export interface Message {
    id: string;
    conversationId: string;
    senderId: string;
    text: string;
    direction: 'Incoming' | 'Outgoing';
    type: string;
    timestamp: string;
    status?: string; // e.g., 'Sent', 'Delivered', 'Read'
    mediaUrl?: string;
    mediaType?: string;
    mediaMimeType?: string;
    isDeleted?: boolean;
    deletedAt?: string;
}
