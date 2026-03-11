import { HubConnectionBuilder, HubConnection, LogLevel } from '@microsoft/signalr';

class SignalRClient {
    private connection: HubConnection;

    constructor() {
        this.connection = new HubConnectionBuilder()
            .withUrl("http://localhost:5073/chathub")
            .withAutomaticReconnect()
            .configureLogging(LogLevel.Information)
            .build();
    }

    public async startConnection() {
        if (this.connection.state === 'Disconnected') {
            try {
                await this.connection.start();
                console.log('SignalR Connected.');
            } catch (err) {
                console.error('Error while starting connection: ', err);
                // Retry connection roughly every 5 seconds if disconnected
                setTimeout(() => this.startConnection(), 5000);
            }
        }
    }

    public getConnection(): HubConnection {
        return this.connection;
    }
}

export const signalRClient = new SignalRClient();
