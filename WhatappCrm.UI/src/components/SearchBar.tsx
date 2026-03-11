import React from 'react';
import { Search } from 'lucide-react';

interface SearchBarProps {
    searchQuery: string;
    setSearchQuery: (query: string) => void;
}

const SearchBar: React.FC<SearchBarProps> = ({ searchQuery, setSearchQuery }) => {
    return (
        <div className="bg-white p-2 border-b">
            <div className="bg-gray-100 flex items-center rounded-lg px-3 py-1.5 focus-within:bg-white focus-within:ring-1 focus-within:ring-green-500 transition-shadow">
                <Search size={18} className="text-gray-500 mr-2" />
                <input
                    type="text"
                    placeholder="Search or start new chat"
                    className="bg-transparent w-full focus:outline-none text-sm text-gray-700"
                    value={searchQuery}
                    onChange={(e) => setSearchQuery(e.target.value)}
                />
            </div>
        </div>
    );
};

export default SearchBar;
