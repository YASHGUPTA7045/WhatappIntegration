import { useState, useRef, useEffect } from "react";
import { useSignalRMessages } from "../hooks/useSignalRMessages";
import { messagingService } from "../services/messagingService";
import type { Contact } from "../types/Contact";
import MessageBubble from "./MessageBubble";

const avatarColors = ["#d4edda", "#dde5f7", "#fce4d4", "#fdf3d4", "#e8d4fd"];

const styles: Record<string, React.CSSProperties> = {
    app: {
        display: "flex",
        height: "100vh",
        width: "100%",
        fontFamily: "'Segoe UI', sans-serif",
        background: "#f0f2f5",
        overflow: "hidden",
    },
    sidebar: {
        width: 360,
        minWidth: 280,
        flexShrink: 0,
        display: "flex",
        flexDirection: "column",
        background: "white",
        borderRight: "1px solid #e9edef",
        height: "100%",
    },
    sidebarHeader: {
        display: "flex",
        alignItems: "center",
        justifyContent: "space-between",
        padding: "10px 16px",
        background: "#f0f2f5",
    },
    avatar: {
        width: 42,
        height: 42,
        borderRadius: "50%",
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
        fontWeight: 700,
        fontSize: 16,
        color: "#4a5568",
        flexShrink: 0,
        textTransform: "uppercase",
    },
    sidebarIcons: { display: "flex", gap: 4 },
    iconBtn: {
        background: "none",
        border: "none",
        cursor: "pointer",
        fontSize: 18,
        padding: "6px 8px",
        borderRadius: 8,
        color: "#54656f",
        transition: "background 0.15s",
    },
    searchBar: {
        display: "flex",
        alignItems: "center",
        margin: "8px 10px",
        background: "#f0f2f5",
        borderRadius: 8,
        padding: "6px 12px",
        gap: 8,
    },
    searchIcon: { fontSize: 14, color: "#aaa" },
    searchInput: {
        border: "none",
        background: "none",
        outline: "none",
        fontSize: 14,
        flex: 1,
        color: "#333",
    },
    contactList: { flex: 1, overflowY: "auto" },
    contactItem: {
        display: "flex",
        alignItems: "center",
        padding: "10px 16px",
        cursor: "pointer",
        gap: 12,
        borderBottom: "1px solid #f5f6f6",
        transition: "background 0.15s",
    },
    contactInfo: { flex: 1, minWidth: 0 },
    contactTop: { display: "flex", justifyContent: "space-between", alignItems: "center" },
    contactName: { fontWeight: 600, fontSize: 15, color: "#111b21" },
    contactTime: { fontSize: 11, color: "#8696a0" },
    contactBottom: { display: "flex", justifyContent: "space-between", alignItems: "center", marginTop: 2 },
    contactLastMsg: { fontSize: 13, color: "#8696a0", overflow: "hidden", textOverflow: "ellipsis", whiteSpace: "nowrap", maxWidth: 180 },
    unreadBadge: {
        background: "#25d366",
        color: "white",
        borderRadius: "50%",
        minWidth: 18,
        height: 18,
        fontSize: 11,
        fontWeight: 700,
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
        padding: "0 4px",
    },
    chatPanel: {
        flex: 1,
        display: "flex",
        flexDirection: "column",
        height: "100%",
        minWidth: 0,
    },
    chatHeader: {
        display: "flex",
        alignItems: "center",
        padding: "8px 16px",
        background: "#f0f2f5",
        borderBottom: "1px solid #e9edef",
        gap: 12,
        minHeight: 60,
    },
    backBtn: {
        background: "none",
        border: "none",
        cursor: "pointer",
        fontSize: 20,
        color: "#54656f",
        display: "none",
        padding: "4px 8px",
    },
    chatHeaderInfo: { flex: 1 },
    chatHeaderName: { fontWeight: 700, fontSize: 15, color: "#111b21" },
    chatHeaderStatus: { fontSize: 12, color: "#999", transition: "color 0.3s ease" },
    chatHeaderIcons: { display: "flex", gap: 4 },
    messages: {
        flex: 1,
        overflowY: "auto",
        padding: "12px 8%",
        background: "#efeae2",
        backgroundImage: `url("data:image/svg+xml,%3Csvg width='60' height='60' viewBox='0 0 60 60' xmlns='http://www.w3.org/2000/svg'%3E%3Cg fill='none' fill-rule='evenodd'%3E%3Cg fill='%23c8bfb0' fill-opacity='0.2'%3E%3Cpath d='M36 34v-4h-2v4h-4v2h4v4h2v-4h4v-2h-4zm0-30V0h-2v4h-4v2h4v4h2V6h4V4h-4zM6 34v-4H4v4H0v2h4v4h2v-4h4v-2H6zM6 4V0H4v4H0v2h4v4h2V6h4V4H6z'/%3E%3C/g%3E%3C/g%3E%3C/svg%3E")`,
        display: "flex",
        flexDirection: "column",
        gap: 2,
    },
    encryptionNotice: {
        background: "#fdf8e1",
        border: "1px solid #e6d78a",
        borderRadius: 8,
        padding: "8px 14px",
        fontSize: 12,
        color: "#6e5a10",
        textAlign: "center",
        margin: "4px auto 12px",
        maxWidth: 400,
        lineHeight: 1.5,
    },
    msgWrapper: {
        display: "flex",
        marginBottom: 4,
    },
    msgSent: {
        background: "#d9fdd3",
        borderRadius: "8px 0 8px 8px",
        padding: "6px 10px 4px",
        maxWidth: "60%",
        boxShadow: "0 1px 2px rgba(0,0,0,0.1)",
    },
    msgReceived: {
        background: "white",
        borderRadius: "0 8px 8px 8px",
        padding: "6px 10px 4px",
        maxWidth: "60%",
        boxShadow: "0 1px 2px rgba(0,0,0,0.1)",
    },
    msgText: { fontSize: 14.5, color: "#111b21", display: "block", lineHeight: 1.4 },
    msgTime: { fontSize: 10, color: "#8696a0", float: "right", marginTop: 2, marginLeft: 8 },
    inputBar: {
        display: "flex",
        alignItems: "center",
        padding: "8px 12px",
        background: "#f0f2f5",
        gap: 6,
        borderTop: "1px solid #e9edef",
    },
    messageInput: {
        flex: 1,
        background: "white",
        border: "none",
        borderRadius: 24,
        padding: "10px 16px",
        fontSize: 15,
        outline: "none",
        color: "#111b21",
    },
    sendBtn: {
        background: "#25d366",
        border: "none",
        borderRadius: "50%",
        width: 42,
        height: 42,
        cursor: "pointer",
        fontSize: 16,
        color: "white",
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
    },
    sendBtnDisabled: {
        background: "#ccc",
        cursor: "not-allowed",
    },
    emptyStateContent: {
        flex: 1,
        display: "flex",
        flexDirection: "column",
        alignItems: "center",
        justifyContent: "center",
        background: "#f0f2f5",
        borderBottom: "6px solid #25D366"
    },
    infoPanel: {
        width: 300,
        background: "white",
        borderLeft: "1px solid #e9edef",
        display: "flex",
        flexDirection: "column",
    },
    infoPanelHeader: {
        display: "flex",
        justifyContent: "space-between",
        alignItems: "center",
        padding: "16px",
        background: "#f0f2f5",
        borderBottom: "1px solid #e9edef",
    },
    infoRow: {
        display: "flex",
        alignItems: "center",
        gap: 16,
        padding: "14px 24px",
        cursor: "pointer",
        fontSize: 14,
        color: "#111b21",
        borderBottom: "1px solid #f5f6f6",
    },
};

export default function WhatsAppClone() {
    const [activeContact, setActiveContact] = useState<Contact | null>(null);
    const [message, setMessage] = useState("");
    const [search, setSearch] = useState("");
    const [showInfo, setShowInfo] = useState(false);
    const [sidebarOpen, setSidebarOpen] = useState(true);
    const [isSending, setIsSending] = useState(false);
    const [selectedTemplate, setSelectedTemplate] = useState("");
    const [organizationId] = useState<string>(import.meta.env.VITE_ORGANIZATION_ID || "9C0D6666-8ABA-4161-B12B-B4A9E1F62012");
    const [templatesAvailable, setTemplatesAvailable] = useState<string[]>([]);
    const [timeRemainingText, setTimeRemainingText] = useState<string>("");

    // New Chat State
    const [showNewChatModal, setShowNewChatModal] = useState(false);
    const [newChatPhone, setNewChatPhone] = useState("");

    const messagesEndRef = useRef<HTMLDivElement>(null);
    const fileInputRef = useRef<HTMLInputElement>(null);

    // Use the pre-existing SignalR custom hook to wire everything to the API securely!
    const { messages, contacts, loadMessages, addOptimisticMessage, isTyping, userStatus, notifyTyping } = useSignalRMessages(activeContact);

    // Fetch templates on load
    useEffect(() => {
        const fetchTemplates = async () => {
            try {
                const response = await messagingService.getTemplates(organizationId);
                if (response && response.data) {
                    // Meta API returns templates in `.data` array
                    const tNames = response.data.map((t: any) => t.name);
                    setTemplatesAvailable(tNames);
                }
            } catch (err) {
                console.error("Failed to fetch templates:", err);
            }
        };
        fetchTemplates();
    }, [organizationId]);

    useEffect(() => {
        messagesEndRef.current?.scrollIntoView({ behavior: "smooth" });
    }, [messages, activeContact, isTyping]);

    const handleSendMessage = async () => {
        if (!message.trim() || !activeContact || isSending) return;

        setIsSending(true);
        const textToSend = message;
        setMessage(""); // clear input optimistically

        try {
            addOptimisticMessage(textToSend);
            await messagingService.sendMessage(organizationId, activeContact.phoneNumber, textToSend);
            await loadMessages(activeContact.phoneNumber);

            // If it was a new temporary chat, wait for signalR to populate the real contact list,
            // the activeContact reference will inherently reconnect when new items flow in if matched by phone.
        } catch (error) {
            console.error('Failed to send message:', error);
            alert('Failed to send message.');
        } finally {
            setIsSending(false);
        }
    };

    const handleSendMedia = async (e: React.ChangeEvent<HTMLInputElement>) => {
        const file = e.target.files?.[0];
        if (!file || !activeContact || isSending) return;

        setIsSending(true);
        try {
            // Optimistic loading message could be added here
            await messagingService.sendMedia(organizationId, activeContact.phoneNumber, file);
            await loadMessages(activeContact.phoneNumber);
        } catch (error) {
            console.error('Failed to send media:', error);
            alert('Failed to send media.');
        } finally {
            setIsSending(false);
            if (fileInputRef.current) fileInputRef.current.value = '';
        }
    };

    const handleSendTemplate = async () => {
        if (!selectedTemplate || !activeContact || isSending) return;

        setIsSending(true);
        const templateToSend = selectedTemplate;
        setSelectedTemplate("");

        try {
            addOptimisticMessage(`[Template Message: ${templateToSend}]`);
            await messagingService.sendTemplate(organizationId, activeContact.phoneNumber, templateToSend);
            await loadMessages(activeContact.phoneNumber);
        } catch (error) {
            console.error('Failed to send template:', error);
            alert('Failed to send template.');
        } finally {
            setIsSending(false);
        }
    };

    const handleDeleteMessage = async (messageId: string) => {
        try {
            await messagingService.deleteMessage(messageId);
            if (activeContact) {
                await loadMessages(activeContact.phoneNumber);
            }
        } catch (error) {
            console.error('Failed to delete message:', error);
            alert('Failed to delete message.');
        }
    };

    const getInitials = (name: string) => {
        return name.split(" ").map((n) => n[0]).join("").substring(0, 2) || "?";
    };

    // Format .NET UTC string to locale time
    const formatTime = (isoString?: string) => {
        if (!isoString) return "";
        const dateStr = isoString.endsWith('Z') || isoString.includes('+') ? isoString : `${isoString}Z`;
        const date = new Date(dateStr);
        return date.toLocaleTimeString("en-US", { hour: "2-digit", minute: "2-digit" });
    };

    const filteredContacts = contacts.filter((c) =>
        c.name.toLowerCase().includes(search.toLowerCase()) || c.phoneNumber.includes(search)
    );

    const handleStartNewChat = () => {
        if (!newChatPhone.trim()) return;

        // Check if contact already exists
        const existing = contacts.find(c => c.phoneNumber.includes(newChatPhone.trim()));
        if (existing) {
            setActiveContact(existing);
        } else {
            // Create temporary contact
            setActiveContact({
                id: 'temp-' + Date.now().toString(),
                phoneNumber: newChatPhone.trim(),
                name: newChatPhone.trim(),
                unreadCount: 0,
            });
        }

        setShowNewChatModal(false);
        setNewChatPhone("");
        setSidebarOpen(false);
    };

    // 24-Hour limit check
    const is24HourWindowExpired = () => {
        if (!activeContact) return true;
        if (activeContact.id.startsWith('temp-')) return true; // new chat -> expired window

        const incomingMsgs = messages.filter(m => m.direction === 'Incoming' || (m.direction as string)?.toLowerCase() === 'incoming');
        if (incomingMsgs.length === 0) return true; // never replied -> expired window

        const lastIncoming = incomingMsgs.reduce((latest, current) => {
            return new Date(current.timestamp).getTime() > new Date(latest.timestamp).getTime() ? current : latest;
        });

        const timeDiffHours = (Date.now() - new Date(lastIncoming.timestamp).getTime()) / (1000 * 60 * 60);
        return timeDiffHours > 24;
    };

    // 24 Hour Countdown Effect
    useEffect(() => {
        const calculateTimeRemaining = () => {
            if (!activeContact || is24HourWindowExpired()) {
                setTimeRemainingText("");
                return;
            }

            const incomingMsgs = messages.filter(m => m.direction === 'Incoming' || (m.direction as string)?.toLowerCase() === 'incoming');
            if (incomingMsgs.length === 0) return;

            const lastIncoming = incomingMsgs.reduce((latest, current) => {
                return new Date(current.timestamp).getTime() > new Date(latest.timestamp).getTime() ? current : latest;
            });

            const deadline = new Date(lastIncoming.timestamp).getTime() + (24 * 60 * 60 * 1000);
            const diff = deadline - Date.now();

            if (diff <= 0) {
                setTimeRemainingText("");
            } else {
                const hours = Math.floor(diff / (1000 * 60 * 60));
                const mins = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60));
                setTimeRemainingText(`${hours}h ${mins}m remaining`);
            }
        };

        calculateTimeRemaining();
        const interval = setInterval(calculateTimeRemaining, 60000); // Update every minute
        return () => clearInterval(interval);
    }, [messages, activeContact]);

    return (
        <div style={styles.app}>
            {/* SIDEBAR */}
            <div style={{ ...styles.sidebar, display: sidebarOpen && window.innerWidth <= 768 ? "flex" : (window.innerWidth > 768 ? "flex" : "none") }}>
                {/* Sidebar Header */}
                <div style={styles.sidebarHeader}>
                    <div style={{ ...styles.avatar, background: "#d4edda", fontSize: 14 }}>Me</div>
                    <div style={styles.sidebarIcons}>
                        <button style={styles.iconBtn}>⬚</button>
                        <button style={styles.iconBtn} onClick={() => setShowNewChatModal(true)} title="New Chat">💬</button>
                        <button style={styles.iconBtn}>⋮</button>
                    </div>
                </div>

                {/* Search */}
                <div style={styles.searchBar}>
                    <span style={styles.searchIcon}>🔍</span>
                    <input
                        style={styles.searchInput}
                        placeholder="Search or start new chat"
                        value={search}
                        onChange={(e) => setSearch(e.target.value)}
                    />
                </div>

                {/* Contact List */}
                <div style={styles.contactList}>
                    {filteredContacts.map((contact, i) => (
                        <div
                            key={contact.id}
                            style={{
                                ...styles.contactItem,
                                background: activeContact?.id === contact.id ? "#f0f2f5" : "white",
                            }}
                            onClick={() => {
                                setActiveContact(contact);
                                setSidebarOpen(false); // On mobile, close sidebar when viewing chat
                            }}
                        >
                            <div style={{ ...styles.avatar, background: avatarColors[i % avatarColors.length] }}>
                                {getInitials(contact.name)}
                            </div>
                            <div style={styles.contactInfo}>
                                <div style={styles.contactTop}>
                                    <span style={styles.contactName}>{contact.name}</span>
                                    {contact.lastActivityAt && (
                                        <span style={styles.contactTime}>{formatTime(contact.lastActivityAt)}</span>
                                    )}
                                </div>
                                <div style={styles.contactBottom}>
                                    <span style={styles.contactLastMsg}>{contact.phoneNumber}</span>
                                    {!!contact.unreadCount && contact.unreadCount > 0 && (
                                        <div style={styles.unreadBadge}>{contact.unreadCount}</div>
                                    )}
                                </div>
                            </div>
                        </div>
                    ))}
                </div>

                {/* New Chat Modal / Drawer overlaying sidebar */}
                {showNewChatModal && (
                    <div style={{
                        position: 'absolute', top: 0, left: 0, width: 360, height: '100%',
                        background: 'white', zIndex: 10, display: 'flex', flexDirection: 'column',
                        borderRight: "1px solid #e9edef",
                    }}>
                        <div style={{ background: '#008069', height: 108, color: 'white', display: 'flex', alignItems: 'flex-end', padding: '16px 20px', gap: 24 }}>
                            <button onClick={() => setShowNewChatModal(false)} style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer', fontSize: 20 }}>←</button>
                            <span style={{ fontSize: 19, fontWeight: 600, paddingBottom: 2 }}>New chat</span>
                        </div>
                        <div style={{ padding: 24, display: 'flex', flexDirection: 'column', gap: 16 }}>
                            <label style={{ fontSize: 14, color: '#008069', fontWeight: 600 }}>Phone number</label>
                            <input
                                style={{
                                    border: 'none', borderBottom: '2px solid #008069', outline: 'none',
                                    padding: '8px 0', fontSize: 16, background: 'transparent'
                                }}
                                placeholder="e.g. +917045878412"
                                value={newChatPhone}
                                onChange={(e) => setNewChatPhone(e.target.value)}
                                autoFocus
                                onKeyDown={(e) => e.key === "Enter" && handleStartNewChat()}
                            />
                            <button
                                onClick={handleStartNewChat}
                                disabled={!newChatPhone.trim()}
                                style={{
                                    background: newChatPhone.trim() ? '#008069' : '#e9edef',
                                    color: newChatPhone.trim() ? 'white' : '#8696a0',
                                    border: 'none', padding: '10px 24px', borderRadius: 24,
                                    cursor: newChatPhone.trim() ? 'pointer' : 'not-allowed',
                                    fontWeight: 600, marginTop: 8, alignSelf: 'center'
                                }}
                            >
                                Start Chat
                            </button>
                        </div>
                    </div>
                )}
            </div>

            {/* CHAT PANEL */}
            {activeContact ? (
                <div style={{ ...styles.chatPanel, display: !sidebarOpen || window.innerWidth > 768 ? "flex" : "none" }}>
                    {/* Chat Header */}
                    <div style={styles.chatHeader}>
                        <button style={{ ...styles.backBtn, display: window.innerWidth <= 768 ? "block" : "none" }} onClick={() => setSidebarOpen(true)}>←</button>
                        <div style={{ ...styles.avatar, background: avatarColors[contacts.findIndex(c => c.id === activeContact.id) % avatarColors.length], width: 40, height: 40, fontSize: 14 }}>
                            {getInitials(activeContact.name)}
                        </div>
                        <div style={styles.chatHeaderInfo}>
                            <div style={{ display: "flex", alignItems: "center", gap: 8 }}>
                                <div style={styles.chatHeaderName}>{activeContact.name}</div>
                                {!is24HourWindowExpired() ? (
                                    <span style={{ fontSize: 11, background: "#d9fdd3", color: "#005c4b", padding: "2px 6px", borderRadius: 12, fontWeight: 600 }}>
                                        🟢 Open ({timeRemainingText})
                                    </span>
                                ) : (
                                    <span style={{ fontSize: 11, background: "#ffebee", color: "#c62828", padding: "2px 6px", borderRadius: 12, fontWeight: 600 }}>
                                        🔴 Closed (Templates Only)
                                    </span>
                                )}
                            </div>
                            <div style={{ ...styles.chatHeaderStatus, color: isTyping ? "#25d366" : (userStatus === "Online" ? "#25d366" : "#999") }}>
                                {isTyping ? "typing..." : (userStatus || 'offline')}
                            </div>
                        </div>
                        <div style={styles.chatHeaderIcons}>
                            <button style={styles.iconBtn}>🔍</button>
                            <button style={styles.iconBtn} onClick={() => setShowInfo(!showInfo)}>⋮</button>
                        </div>
                    </div>

                    {/* Messages */}
                    <div style={styles.messages}>
                        {/* Encryption notice */}
                        <div style={styles.encryptionNotice}>
                            <span>🔒</span>
                            <span> Messages and calls are end-to-end encrypted. No one outside of this chat, not even WhatsApp, can read or listen to them.</span>
                        </div>

                        {messages.map((msg) => (
                            <MessageBubble
                                key={msg.id}
                                message={msg}
                                onDelete={handleDeleteMessage}
                            />
                        ))}
                        <div ref={messagesEndRef} />
                    </div>

                    {/* Input Bar */}
                    <div style={styles.inputBar}>
                        <button style={styles.iconBtn}>😊</button>
                        <button
                            style={styles.iconBtn}
                            onClick={() => fileInputRef.current?.click()}
                            disabled={isSending || is24HourWindowExpired()}
                            title="Attach File"
                        >
                            📎
                        </button>
                        <input
                            type="file"
                            ref={fileInputRef}
                            style={{ display: 'none' }}
                            onChange={handleSendMedia}
                            accept="image/*,video/*,audio/*,.pdf,.doc,.docx"
                        />
                        <div style={{ flex: 1, display: 'flex', gap: '8px', alignItems: 'center' }}>
                            <select
                                style={{
                                    ...styles.messageInput,
                                    cursor: 'pointer',
                                    flex: is24HourWindowExpired() ? 1 : 'unset',
                                    maxWidth: is24HourWindowExpired() ? 'none' : '150px',
                                    padding: '8px 12px'
                                }}
                                value={selectedTemplate}
                                onChange={(e) => setSelectedTemplate(e.target.value)}
                                disabled={isSending}
                            >
                                <option value="">{is24HourWindowExpired() ? 'Select a template...' : 'Templates...'}</option>
                                {templatesAvailable.map(t => (
                                    <option key={t} value={t}>{t}</option>
                                ))}
                            </select>

                            {selectedTemplate && (
                                <button
                                    style={{ ...styles.sendBtn, ...(isSending ? styles.sendBtnDisabled : {}) }}
                                    onClick={handleSendTemplate}
                                    disabled={isSending}
                                    title="Send Template"
                                >
                                    ➤
                                </button>
                            )}

                            {!is24HourWindowExpired() && (
                                <>
                                    <input
                                        style={styles.messageInput}
                                        placeholder={selectedTemplate ? "Clear template to type normal message..." : "Type a message"}
                                        value={message}
                                        onChange={(e) => {
                                            setMessage(e.target.value);
                                            notifyTyping();
                                        }}
                                        onKeyDown={(e) => e.key === "Enter" && handleSendMessage()}
                                        disabled={isSending || !!selectedTemplate}
                                    />
                                    <button
                                        style={{ ...styles.sendBtn, ...(isSending || !message.trim() || !!selectedTemplate ? styles.sendBtnDisabled : {}) }}
                                        onClick={handleSendMessage}
                                        disabled={isSending || !message.trim() || !!selectedTemplate}
                                        title="Send Text Message"
                                    >
                                        ➤
                                    </button>
                                </>
                            )}
                        </div>
                    </div>
                </div>
            ) : (
                <div style={{ ...styles.emptyStateContent, display: !sidebarOpen || window.innerWidth > 768 ? "flex" : "none" }}>
                    <div style={{ textAlign: "center", maxWidth: "450px" }}>
                        <img
                            src="https://whatsapp.com/favicon.ico"
                            alt="WhatsApp Web"
                            style={{ width: "96px", height: "96px", margin: "0 auto 32px", opacity: 0.6, filter: "grayscale(100%)" }}
                        />
                        <h1 style={{ fontSize: "30px", fontWeight: 300, color: "#41525d", marginBottom: "16px" }}>WhatsApp Web CRM</h1>
                        <p style={{ color: "#667781", fontSize: "14px", lineHeight: "1.6", marginBottom: "32px" }}>
                            Send and receive messages without keeping your phone online.<br />
                            Built dynamically with React & ASP.NET SignalR.
                        </p>
                        <div style={{ display: "flex", justifyContent: "center", alignItems: "center", color: "#8696a0", fontSize: "13px", background: "white", padding: "8px 16px", borderRadius: "20px", boxShadow: "0 1px 2px rgba(0,0,0,0.05)", margin: "0 auto", width: "max-content" }}>
                            <span style={{ marginRight: "8px", fontSize: "14px" }}>🔒</span> End-to-end encrypted
                        </div>
                    </div>
                </div>
            )}

            {/* Info Panel (optional) */}
            {showInfo && activeContact && (
                <div style={styles.infoPanel}>
                    <div style={styles.infoPanelHeader}>
                        <span style={{ fontWeight: 600, fontSize: 16 }}>Contact Info</span>
                        <button style={styles.iconBtn} onClick={() => setShowInfo(false)}>✕</button>
                    </div>
                    <div style={{ display: "flex", flexDirection: "column", alignItems: "center", padding: 24 }}>
                        <div style={{ ...styles.avatar, width: 80, height: 80, fontSize: 28, background: "#d4edda", marginBottom: 12 }}>
                            {getInitials(activeContact.name)}
                        </div>
                        <div style={{ fontWeight: 700, fontSize: 20 }}>{activeContact.name}</div>
                        <div style={{ color: "#999", fontSize: 13, marginTop: 4 }}>{activeContact.phoneNumber}</div>
                    </div>
                    <div style={styles.infoRow}><span>🔔</span><span>Mute notifications</span></div>
                    <div style={styles.infoRow}><span>🚫</span><span>Block {activeContact.name}</span></div>
                    <div style={{ ...styles.infoRow, color: "#f15c6d" }}><span>🗑</span><span>Delete chat</span></div>
                </div>
            )}
        </div>
    );
}
