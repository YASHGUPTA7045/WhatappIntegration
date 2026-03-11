import axios from 'axios';

const apiClient = axios.create({
    baseURL: 'http://localhost:5073/api', // Connection to the .NET Backend
    headers: {
        'Content-Type': 'application/json',
    },
});

export default apiClient;
