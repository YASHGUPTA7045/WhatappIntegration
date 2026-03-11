import apiClient from './apiClient';

import type { Contact } from '../types/Contact';
import type { Conversation } from '../types/Conversation';
import type { Message } from '../types/Message';
import { normalizePhone } from '../utils/phoneUtils';

export const messagingService = {
    getContacts: async (): Promise<Contact[]> => {
        const response = await apiClient.get<Contact[]>('/contacts');
        return response.data;
    },

    getConversations: async (): Promise<Conversation[]> => {
        const response = await apiClient.get<Conversation[]>('/conversations');
        return response.data;
    },

    getMessagesByPhone: async (phoneNumber: string): Promise<Message[]> => {
        const normalized = normalizePhone(phoneNumber);
        const response = await apiClient.get<Message[]>(`/messages/${normalized}`);
        return response.data;
    },

    getTemplates: async (organizationId: string): Promise<any> => {
        const response = await apiClient.get(`/messages/templates?organizationId=${organizationId}`);
        return response.data;
    },

    sendMessage: async (organizationId: string, phoneNumber: string, message: string): Promise<any> => {
        const normalized = normalizePhone(phoneNumber);
        const response = await apiClient.post('/messages/send', {
            organizationId,
            phoneNumber: normalized,
            message,
        });
        return response.data;
    },

    sendTemplate: async (organizationId: string, phoneNumber: string, templateName: string): Promise<any> => {
        const normalized = normalizePhone(phoneNumber);
        const response = await apiClient.post('/messages/send-template', {
            organizationId,
            phoneNumber: normalized,
            templateName,
        });
        return response.data;
    },

    markAsRead: async (phoneNumber: string): Promise<void> => {
        const normalized = normalizePhone(phoneNumber);
        await apiClient.post(`/messages/mark-read/${normalized}`);
    },

    sendMedia: async (organizationId: string, phoneNumber: string, file: File): Promise<any> => {
        const normalized = normalizePhone(phoneNumber);
        const formData = new FormData();
        formData.append('organizationId', organizationId);
        formData.append('phoneNumber', normalized);
        formData.append('media', file);

        const response = await apiClient.post('/messages/send-media', formData, {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        });
        return response.data;
    },

    deleteMessage: async (messageId: string): Promise<void> => {
        await apiClient.delete(`/messages/${messageId}`);
    },
};