import React from 'react';
import type { Message } from '../types/Message';
import { Check, CheckCheck } from 'lucide-react';

interface MessageBubbleProps {
    message: Message;
    onDelete?: (messageId: string) => void;
}

const MessageBubble: React.FC<MessageBubbleProps> = ({ message, onDelete }) => {
    const dirStr = (message.direction as string)?.toLowerCase();
    const isOutgoing = dirStr === 'outgoing';
    const [showOptions, setShowOptions] = React.useState(false);

    const formatTime = (isoString: string) => {
        try {
            const dateStr = isoString.endsWith('Z') || isoString.includes('+') ? isoString : `${isoString}Z`;
            return new Date(dateStr).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
        } catch {
            return '';
        }
    };

    // Status icon rendering
    const renderStatus = () => {
        if (!isOutgoing) return null;

        // In a real app, status would come from message.status
        // For now, simulate based on existence
        const statusColor = message.id === 'temp' ? 'text-gray-400' : 'text-[#53bdeb]'; // Blue ticks for delivered/read

        if (message.id === 'temp') {
            return <Check size={15} strokeWidth={2.5} className="ml-1 text-gray-400" />;
        }

        return <CheckCheck size={15} strokeWidth={2.5} className={`ml-1 ${statusColor}`} />;
    };

    return (
        <div className={`flex w-full mb-[2px] ${isOutgoing ? 'justify-end' : 'justify-start'}`}>
            <div
                className={`relative max-w-[65%] px-2 pt-1.5 pb-2 rounded-lg shadow-[0_1px_0.5px_rgba(11,20,26,.13)] flex flex-col ${isOutgoing
                    ? 'bg-[#d9fdd3] rounded-tr-[0px]' // WhatsApp Outgoing Green
                    : 'bg-white rounded-tl-[0px]' // WhatsApp Incoming White
                    }`}
                onMouseEnter={() => setShowOptions(true)}
                onMouseLeave={() => setShowOptions(false)}
            >
                {/* Tail pseudo-elements could be added here using standard WA SVG tails if needed, but styling rounded corners mimics it well enough for now */}

                {message.isDeleted ? (
                    <p className="text-[14.2px] text-gray-500 italic leading-[19px] whitespace-pre-wrap break-words px-1">
                        🚫 This message was deleted
                        <span className="inline-block w-[60px] h-[1px]" />
                    </p>
                ) : (
                    <>
                        {message.mediaType === 'image' && message.mediaUrl && (
                            <img src={message.mediaUrl} alt="Image" className="max-w-full rounded-md mt-1 mb-1 object-cover max-h-[300px]" />
                        )}
                        {message.mediaType === 'video' && message.mediaUrl && (
                            <video src={message.mediaUrl} controls className="max-w-full rounded-md mt-1 mb-1 max-h-[300px]" />
                        )}
                        {message.mediaType === 'audio' && message.mediaUrl && (
                            <audio src={message.mediaUrl} controls className="mt-1 mb-1 w-[250px]" />
                        )}
                        {message.mediaType === 'document' && message.mediaUrl && (
                            <div className="flex items-center gap-2 p-2 bg-black/5 rounded-md mt-1 mb-1">
                                <span className="text-2xl">📄</span>
                                <a href={message.mediaUrl} target="_blank" rel="noopener noreferrer" className="text-blue-600 hover:underline text-sm truncate max-w-[200px]">
                                    {message.text || 'Download Document'}
                                </a>
                            </div>
                        )}

                        {(message.text && message.mediaType !== 'document') && (
                            <p className="text-[14.2px] text-[#111b21] leading-[19px] whitespace-pre-wrap break-words px-1 mt-1">
                                {message.text}
                                <span className="inline-block w-[60px] h-[1px]" />
                            </p>
                        )}
                    </>
                )}

                {showOptions && isOutgoing && !message.isDeleted && onDelete && message.id !== 'temp' && (
                    <button
                        onClick={() => onDelete(message.id)}
                        className="absolute top-1 right-2 text-gray-400 hover:text-red-500 p-1 bg-white/80 rounded-full"
                        title="Delete message"
                    >
                        🗑️
                    </button>
                )}

                <div className="absolute bottom-1 right-2 flex items-center justify-end h-[15px]">
                    <span className="text-[10.5px] text-[#667781] leading-[15px]">
                        {formatTime(message.timestamp)}
                    </span>
                    {renderStatus()}
                </div>
            </div>
        </div>
    );
};

export default MessageBubble;
