# WhatsApp Business CRM

This system is a fully functional WhatsApp-style CRM dashboard built with .NET 8, React, SQL Server, and SignalR. The application integrates with the Meta WhatsApp Business Cloud API to track sent, delivered, read, and received messages in real time.

## Architecture Stack

### Backend
* **.NET 8 Web API**: Core backend framework handling API requests and webhooks.
* **Entity Framework Core**: ORM for database interactions.
* **SQL Server**: Relational database storing contacts and messages.
* **SignalR**: Provides real-time event broadcasting to connected frontend clients.

### Frontend
* **React**: UI library for building the dashboard.
* **TypeScript**: Type-safe JavaScript for reliable frontend code.
* **Vite**: Fast build tool and development server.
* **Tailwind CSS**: Utility-first CSS framework for styling the UI.

## Integration & Implementation

### 1. Database Schema
The database uses two primary entities to represent the CRM data:
- **Contact Table**: Stores contacts with E.164 formatted phone numbers (`PhoneNumber`), display `Name`, `UnreadCount`, and `LastActivityAt`.
- **Message Table**: Stores individual messages with `Id`, `Wamid` (WhatsApp message id), associated `PhoneNumber`, `Direction` (Incoming/Outgoing), `Status` (Sent, Delivered, Read, Received), `Timestamp`, and the actual `MessageText`.

*Note: All phone numbers are strictly normalized to E.164 format (e.g., +917045878412) before storage.*

### 2. Webhook Processing (`WhatsAppWebhookController`)
The backend listens for real-time webhooks from Meta:
- **Incoming Messages (`messages[]`)**: Stored as new messages (`Direction = Incoming`). Increments the `UnreadCount` for the contact and broadcasts a SignalR event to the UI.
- **Message Status Updates (`statuses[]`)**: Extracts the `wamid` to track message delivery state (Sent → Delivered → Read) and pushes the real-time status update to React via SignalR.

### 3. Message Sending
The application exposes an endpoint `POST /api/messages/send` triggered by the React UI.
- Workflow: React UI → .NET API → WhatsApp Cloud API → Message stored locally (`Direction = Outgoing`, `Status = Sent`).
- Subsequent webhook events from Meta update the local message status to Delivered or Read.

### 4. React CRM UI Behavior
The `WhatsAppClone` UI mimics the official WhatsApp Web interface:
- **Conversations**: Incoming messages are left-aligned; outgoing messages are right-aligned.
- **Delivery Indicators**: Sent (✓), Delivered (✓✓ grey), Read (✓✓ blue).
- **Sidebar**: Displays unread message badges, sorts chats by `LastActivityAt` in descending order, and updates dynamically.

### 5. Read Receipts
When a conversation is opened in the UI, a request is made to `POST /api/messages/mark-read/{contactId}`.
- The backend resets the `UnreadCount` to zero and broadcasts this state change via SignalR to all connected UI clients.

### 6. Real-Time Updates (SignalR)
The SignalR Hub pushes multiple events: `NewMessageReceived`, `MessageStatusUpdated`, and `ContactUnreadUpdated`. The React frontend subscribes to these events using a custom `useSignalRMessages` hook to ensure the UI is always in sync with the backend.

### Summary
The system seamlessly operates as a lightweight WhatsApp Business CRM, keeping conversations, read receipts, and delivery statuses perfectly synchronized across multiple sessions in real time without polling.
