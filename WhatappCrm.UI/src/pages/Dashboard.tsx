import React, { useState } from 'react';
import ContactsList from '../components/ContactsList';
import ConversationView from '../components/ConversationView';
import { messagingService } from '../services/messagingService';
import type { Contact } from '../types/Contact';
import { useSignalRMessages } from '../hooks/useSignalRMessages';

const Dashboard: React.FC = () => {
    const [activeContact, setActiveContact] = useState<Contact | null>(null);
    const [isSending, setIsSending] = useState(false);

    const { messages, contacts, loadMessages, addOptimisticMessage, isTyping, userStatus, notifyTyping } = useSignalRMessages(activeContact);

    const handleSelectContact = (contact: Contact) => {
        setActiveContact(contact);
        loadMessages(contact.phoneNumber);
    };

    const handleSendMessage = async (text: string) => {
        if (!activeContact) return;
        setIsSending(true);

        try {
            addOptimisticMessage(text);
            await messagingService.sendMessage("", activeContact.phoneNumber, text);
            await loadMessages(activeContact.phoneNumber);
        } catch (error) {
            console.error('Failed to send message:', error);
            alert('Failed to send message. Please check the backend console.');
        } finally {
            setIsSending(false);
        }
    };

    return (
        <div className="bg-[#e1e1de] w-full h-screen relative overflow-hidden flex justify-center items-center">
            {/* Background Green Bar for exact WA Web styling */}
            <div className="absolute top-0 left-0 w-full h-[127px] bg-[#00a884] z-0"></div>

            {/* Main Container */}
            <div className="w-full h-full sm:w-[95%] sm:h-[95%] sm:max-w-[1600px] bg-white rounded-none sm:rounded shadow-lg z-10 flex overflow-hidden">

                {/* Left Pane (Contacts) */}
                <ContactsList
                    contacts={contacts}
                    onSelectContact={handleSelectContact}
                    activeContactId={activeContact?.id}
                />

                {/* Right Pane (Chat / Empty State) */}
                {activeContact ? (
                    <ConversationView
                        contact={activeContact}
                        messages={messages}
                        onSendMessage={handleSendMessage}
                        isSending={isSending}
                        isTyping={isTyping}
                        userStatus={userStatus}
                        onTyping={notifyTyping}
                    />
                ) : (
                    <div className="flex-1 flex flex-col items-center justify-center bg-[#f0f2f5] min-w-[400px] border-b-[6px] border-[#25D366]">
                        <div className="text-center max-w-[450px]">
                            <img
                                src="https://whatsapp.com/favicon.ico"
                                alt="WhatsApp Web"
                                className="w-24 h-24 mx-auto mb-8 opacity-60 grayscale"
                            />
                            <h1 className="text-3xl font-light text-[#41525d] mb-4">WhatsApp Web CRM</h1>
                            <p className="text-[#667781] text-sm leading-6 mb-8">
                                Send and receive messages without keeping your phone online.<br />
                                Use WhatsApp on up to 4 linked devices and 1 phone at the same time.
                            </p>
                            <div className="flex justify-center flex-col items-center text-[#8696a0] text-[13px] bg-white px-4 py-2 rounded-full shadow-sm max-w-max mx-auto">
                                <p className="flex items-center"><span className="text-sm mr-2 mb-0.5">🔒</span> End-to-end encrypted</p>
                            </div>
                        </div>
                    </div>
                )}
            </div>
        </div>
    );
};

export default Dashboard;
