import React, { useState } from 'react';
import { Send, Smile, Paperclip, Mic } from 'lucide-react';

interface MessageInputProps {
    onSendMessage: (text: string) => void;
    isLoading: boolean;
    onTyping?: () => void;
}

const MessageInput: React.FC<MessageInputProps> = ({ onSendMessage, isLoading, onTyping }) => {
    const [text, setText] = useState('');

    const handleSend = (e?: React.FormEvent) => {
        e?.preventDefault();
        if (text.trim() && !isLoading) {
            onSendMessage(text.trim());
            setText('');
        }
    };

    const handleKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
        if (e.key === 'Enter') {
            handleSend();
        }
    };

    return (
        <div className="bg-[#f0f2f5] px-4 py-[10px] min-h-[62px] flex items-end justify-between z-20 border-t border-gray-200">
            <div className="flex items-center space-x-2 text-[#54656f] mr-2 mb-1">
                <button className="p-2 rounded-full hover:bg-gray-200 transition-colors">
                    <Smile size={24} />
                </button>
                <button className="p-2 rounded-full hover:bg-gray-200 transition-colors">
                    <Paperclip size={24} />
                </button>
            </div>

            <div className="flex-1 bg-white rounded-lg border border-transparent focus-within:border-green-100 flex items-center min-h-[42px] px-3 shadow-sm mr-2 mb-0.5">
                <input
                    type="text"
                    className="w-full bg-transparent border-none focus:outline-none focus:ring-0 text-[15px] text-[#111b21] py-2"
                    placeholder="Type a message"
                    value={text}
                    onChange={(e) => {
                        setText(e.target.value);
                        if (onTyping) onTyping();
                    }}
                    onKeyDown={handleKeyDown}
                    disabled={isLoading}
                />
            </div>

            <div className="flex items-center text-[#54656f] mb-1">
                {text.trim() ? (
                    <button
                        onClick={handleSend}
                        className="p-2 rounded-full hover:bg-gray-200 transition-colors text-[#54656f] disabled:opacity-50"
                        disabled={isLoading}
                    >
                        <Send size={24} className="ml-1" />
                    </button>
                ) : (
                    <button className="p-2 rounded-full hover:bg-gray-200 transition-colors">
                        <Mic size={24} />
                    </button>
                )}
            </div>
        </div>
    );
};

export default MessageInput;
