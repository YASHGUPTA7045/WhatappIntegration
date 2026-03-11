import { useState, useEffect } from 'react';
import type { Message } from '../types/Message';
import type { Contact } from '../types/Contact';
import { messagingService } from '../services/messagingService';
import { signalRClient } from '../services/signalrClient';

export const useSignalRMessages = (activeContact: Contact | null) => {
    const [messages, setMessages] = useState<Message[]>([]);
    const [contacts, setContacts] = useState<Contact[]>([]);
    const [isTyping, setIsTyping] = useState(false);
    const [userStatus, setUserStatus] = useState<string>('');

    // 1. Initial Load of Contacts and connect SignalR
    useEffect(() => {
        const loadInitialData = async () => {
            try {
                const data = await messagingService.getContacts();
                setContacts(data);
            } catch (error) {
                console.error('Failed to load contacts:', error);
            }
        };

        loadInitialData();
        signalRClient.startConnection();
    }, []);

    // 2. Handle swapping active contact
    useEffect(() => {
        const loadMessages = async (phoneNumber: string) => {
            try {
                const data = await messagingService.getMessagesByPhone(phoneNumber);
                data.sort((a, b) => new Date(a.timestamp).getTime() - new Date(b.timestamp).getTime());
                setMessages(data);
            } catch (error) {
                console.error('Failed to load messages:', error);
            }
        };

        const connection = signalRClient.getConnection();
        let typingTimeout: number;

        const handleTyping = (phoneNumber: string) => {
            if (activeContact && phoneNumber === activeContact.phoneNumber) {
                setIsTyping(true);
                clearTimeout(typingTimeout);
                typingTimeout = window.setTimeout(() => setIsTyping(false), 2500);
            }
        };

        const handleUserStatus = (phoneNumber: string, status: string) => {
            if (activeContact && phoneNumber === activeContact.phoneNumber) {
                setUserStatus(status);
            }
        };

        if (activeContact) {
            // If it's a completely new, unsaved chat, do not attempt to fetch history or mark read
            if (!activeContact.id.startsWith('temp-')) {
                // 2a. Mark as Read, Load full history from DB, then refresh Contacts list Sidebar
                messagingService.markAsRead(activeContact.phoneNumber).then(() => {
                    messagingService.getContacts().then(setContacts).catch(console.error);
                }).catch(console.error);

                loadMessages(activeContact.phoneNumber);
            } else {
                setMessages([]); // Brand new chat, ensure messages view is blank
            }

            // 2b. Optionally join backend groups if connected 
            if (connection.state === 'Connected') {
                connection.invoke('JoinConversation', activeContact.phoneNumber).catch(console.error);
                connection.invoke('UserOnline', activeContact.phoneNumber).catch(console.error);
            } else {
                connection.onreconnected(() => {
                    connection.invoke('JoinConversation', activeContact.phoneNumber).catch(console.error);
                    connection.invoke('UserOnline', activeContact.phoneNumber).catch(console.error);
                });
            }

            connection.on('TypingIndicator', handleTyping);
            connection.on('UserStatus', handleUserStatus);

            // Cleanup when switching away
            return () => {
                clearTimeout(typingTimeout);
                connection.off('TypingIndicator', handleTyping);
                connection.off('UserStatus', handleUserStatus);
                if (connection.state === 'Connected') {
                    connection.invoke('LeaveConversation', activeContact.phoneNumber).catch(console.error);
                }
            };
        } else {
            setMessages([]);
            setIsTyping(false);
            setUserStatus('');
        }
    }, [activeContact]);

    // 3. Listen to incoming generic 'ReceiveMessage' webhook events
    useEffect(() => {
        const connection = signalRClient.getConnection();

        const handleReceiveMessage = (msg: Message & { phoneNumber: string }) => {
            // A. If the message belongs to the current chat tab, append it in real-time
            setMessages(prev => {
                if (activeContact && msg.phoneNumber === activeContact.phoneNumber) {
                    const updated = [...prev, msg];
                    // Ensure sorted
                    return updated.sort((a, b) => new Date(a.timestamp).getTime() - new Date(b.timestamp).getTime());
                }
                return prev;
            });

            // B. Update the Contact List badges (refresh from API to stay totally in sync)
            messagingService.getContacts().then(updatedContacts => {
                setContacts(updatedContacts);
            }).catch(console.error);
        };

        connection.on('ReceiveMessage', handleReceiveMessage);

        return () => {
            connection.off('ReceiveMessage', handleReceiveMessage);
        };
    }, [activeContact]);

    const addOptimisticMessage = (text: string) => {
        const tempMessage: Message = {
            id: Date.now().toString(),
            conversationId: 'temp',
            senderId: 'CRM',
            text: text,
            direction: 'Outgoing',
            type: 'text',
            timestamp: new Date().toISOString(),
            status: 'Sent'
        };
        setMessages((prev) => [...prev, tempMessage]);
    };

    const notifyTyping = () => {
        if (activeContact) {
            const connection = signalRClient.getConnection();
            if (connection.state === 'Connected') {
                connection.invoke('UserTyping', activeContact.phoneNumber).catch(console.error);
            }
        }
    };

    return {
        messages,
        contacts,
        loadMessages: async (phoneNumber: string) => {
            // Exposed so Dashboard can force fetch if needed
            const data = await messagingService.getMessagesByPhone(phoneNumber);
            data.sort((a, b) => new Date(a.timestamp).getTime() - new Date(b.timestamp).getTime());
            setMessages(data);
        },
        addOptimisticMessage,
        isTyping,
        userStatus,
        notifyTyping
    };
};
