import React, { useEffect, useRef } from 'react';
import type { Message } from '../types/Message';
import type { Contact } from '../types/Contact';
import MessageBubble from './MessageBubble';
import MessageInput from './MessageInput';
import ChatHeader from './ChatHeader';

interface ConversationViewProps {
    contact: Contact;
    messages: Message[];
    onSendMessage: (text: string) => void;
    isSending: boolean;
    isTyping?: boolean;
    userStatus?: string;
    onTyping?: () => void;
}

const ConversationView: React.FC<ConversationViewProps> = ({
    contact,
    messages,
    onSendMessage,
    isSending,
    isTyping,
    userStatus,
    onTyping
}) => {
    const scrollRef = useRef<HTMLDivElement>(null);

    useEffect(() => {
        if (scrollRef.current) {
            scrollRef.current.scrollTop = scrollRef.current.scrollHeight;
        }
    }, [messages]);

    return (
        <div className="flex-1 flex flex-col h-full bg-[#efeae2] relative min-w-[400px]">
            {/* Top Header */}
            <ChatHeader contact={contact} isTyping={isTyping} userStatus={userStatus} />

            {/* Messages Scroll Area */}
            <div
                className="flex-1 overflow-y-auto w-full px-[5%] py-4 pb-8 z-10 custom-scrollbar"
                ref={scrollRef}
                style={{
                    backgroundImage: "url('https://user-images.githubusercontent.com/15075759/28719144-86dc0f70-73b1-11e7-911d-60d70fcded21.png')",
                    backgroundSize: '400px',
                    backgroundRepeat: 'repeat',
                    opacity: 0.8,
                    backgroundColor: '#efeae2',
                    backgroundBlendMode: 'multiply'
                }}
            >
                {/* Encryption Warning Bubble */}
                <div className="flex justify-center mb-6 mt-2">
                    <div className="bg-[#ffeecd] text-[#54656f] text-[12.5px] px-3 py-1.5 rounded-lg shadow-sm text-center max-w-[90%]">
                        <span className="inline-block mr-1">🔒</span>
                        Messages and calls are end-to-end encrypted. No one outside of this chat, not even WhatsApp, can read or listen to them.
                    </div>
                </div>

                {messages.length === 0 ? (
                    <div className="flex justify-center mt-6">
                        <span className="bg-[#ccdaeb] text-[#334c67] text-[12.5px] px-3 py-1.5 rounded-lg shadow-sm">
                            Send a message to start the conversation with {contact.name}.
                        </span>
                    </div>
                ) : (
                    messages.map((msg, idx) => {
                        // Add slight margin bottom to last message
                        const isLast = idx === messages.length - 1;
                        return (
                            <div key={msg.id} className={isLast ? 'mb-2' : ''}>
                                <MessageBubble message={msg} />
                            </div>
                        );
                    })
                )}
            </div>

            {/* Input Area */}
            <MessageInput onSendMessage={onSendMessage} isLoading={isSending} onTyping={onTyping} />
        </div>
    );
};

export default ConversationView;
