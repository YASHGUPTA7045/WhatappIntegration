export interface Contact {
  id: string; // Keeping as string since backend uses Guid
  name: string;
  phoneNumber: string;
  lastMessage?: string;
  lastActivityAt?: string;
  unreadCount?: number;
}
