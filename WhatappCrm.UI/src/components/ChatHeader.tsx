import React from 'react';
import type { Contact } from '../types/Contact';
import { Search, MoreVertical } from 'lucide-react';

interface ChatHeaderProps {
    contact: Contact;
    isTyping?: boolean;
    userStatus?: string;
}

const ChatHeader: React.FC<ChatHeaderProps> = ({ contact, isTyping, userStatus }) => {
    return (
        <div className="h-[59px] bg-[#f0f2f5] flex items-center justify-between px-4 py-2.5 z-20 border-b border-gray-200 shadow-sm flex-shrink-0">
            <div className="flex items-center cursor-pointer">
                <div className="w-10 h-10 rounded-full bg-slate-300 text-white flex items-center justify-center font-bold text-md overflow-hidden flex-shrink-0">
                    <img src={`https://ui-avatars.com/api/?name=${encodeURIComponent(contact.name)}&background=random`} alt="Avatar" className="w-full h-full object-cover" />
                </div>
                <div className="ml-4 flex flex-col justify-center">
                    <h2 className="text-[16px] font-medium text-[#111b21] leading-5">{contact.name}</h2>
                    {isTyping ? (
                        <p className="text-[13px] text-[#25D366] font-medium leading-5 mt-0.5">typing...</p>
                    ) : userStatus === 'online' ? (
                        <p className="text-[13px] text-[#667781] leading-5 mt-0.5">online</p>
                    ) : (
                        <p className="text-[13px] text-[#667781] leading-5 mt-0.5">{userStatus || contact.phoneNumber}</p>
                    )}
                </div>
            </div>

            <div className="flex items-center space-x-4 text-[#54656f]">
                <button className="p-2 rounded-full active:bg-gray-200 transition-colors">
                    <Search size={20} />
                </button>
                <button className="p-2 rounded-full active:bg-gray-200 transition-colors">
                    <MoreVertical size={20} />
                </button>
            </div>
        </div>
    );
};

export default ChatHeader;
