import React from 'react';
import type { Contact } from '../types/Contact';
import { MoreVertical, MessageSquare } from 'lucide-react';
import SearchBar from './SearchBar';

interface ContactsListProps {
    contacts: Contact[];
    onSelectContact: (contact: Contact) => void;
    activeContactId?: string;
}

const ContactsList: React.FC<ContactsListProps> = ({ contacts, onSelectContact, activeContactId }) => {
    const [searchQuery, setSearchQuery] = React.useState('');

    const filteredContacts = contacts.filter((c) =>
        c.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
        c.phoneNumber.includes(searchQuery)
    );

    const formatTime = (dateString?: string) => {
        if (!dateString) return '';
        const dateStr = dateString.endsWith('Z') || dateString.includes('+') ? dateString : `${dateString}Z`;
        return new Date(dateStr).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
    };

    return (
        <div className="w-[380px] min-w-[320px] bg-white border-r border-gray-200 h-full flex flex-col z-10">
            {/* Header */}
            <div className="bg-[#f0f2f5] px-4 py-2.5 h-[59px] flex items-center justify-between flex-shrink-0">
                <div className="w-10 h-10 rounded-full bg-gray-300 overflow-hidden flex-shrink-0">
                    <img src="https://ui-avatars.com/api/?name=Agent&background=random" alt="User Avatar" className="w-full h-full object-cover" />
                </div>
                <div className="flex items-center space-x-4 text-[#54656f]">
                    <button className="p-2 rounded-full active:bg-gray-200 transition-colors"><MessageSquare size={20} /></button>
                    <button className="p-2 rounded-full active:bg-gray-200 transition-colors"><MoreVertical size={20} /></button>
                </div>
            </div>

            {/* Search */}
            <SearchBar searchQuery={searchQuery} setSearchQuery={setSearchQuery} />

            {/* Contact List */}
            <div className="overflow-y-auto flex-1 bg-white">
                {filteredContacts.map((contact) => (
                    <div
                        key={contact.id}
                        onClick={() => onSelectContact(contact)}
                        className={`flex items-center cursor-pointer hover:bg-[#f5f6f6] transition-colors ${activeContactId === contact.id ? 'bg-[#f0f2f5]' : ''
                            }`}
                    >
                        <div className="px-3 pl-4 py-3 flex-shrink-0">
                            <div className="w-12 h-12 rounded-full bg-slate-300 text-white flex items-center justify-center font-semibold text-lg overflow-hidden">
                                <img src={`https://ui-avatars.com/api/?name=${encodeURIComponent(contact.name)}&background=random`} alt="Avatar" className="w-full h-full object-cover" />
                            </div>
                        </div>
                        <div className="flex-1 min-w-0 pr-4 py-3 border-b border-[#f2f2f2] h-full flex flex-col justify-center">
                            <div className="flex justify-between items-baseline mb-0.5">
                                <h3 className="text-[17px] font-normal text-[#111b21] truncate">{contact.name}</h3>
                                {contact.lastActivityAt && (
                                    <span className={`text-xs ml-2 flex-shrink-0 ${contact.unreadCount ? 'text-[#25D366] font-medium' : 'text-[#667781]'}`}>
                                        {formatTime(contact.lastActivityAt)}
                                    </span>
                                )}
                            </div>
                            <div className="flex justify-between items-center">
                                <p className="text-[14px] text-[#667781] truncate mr-2 leading-5">
                                    {contact.lastMessage || contact.phoneNumber}
                                </p>
                                {contact.unreadCount && contact.unreadCount > 0 ? (
                                    <div className="bg-[#25D366] text-white text-[12px] font-medium px-1.5 min-w-[20px] h-[20px] rounded-full flex items-center justify-center flex-shrink-0">
                                        {contact.unreadCount}
                                    </div>
                                ) : null}
                            </div>
                        </div>
                    </div>
                ))}
                {filteredContacts.length === 0 && (
                    <div className="p-8 text-center text-[#667781] text-sm mt-10">
                        No chats or contacts found.
                    </div>
                )}
            </div>
        </div>
    );
};

export default ContactsList;
