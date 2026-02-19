import UserBar from './UserBar';

export function Header() {
    return (
        <header className="bg-gray-800 text-white p-4 flex items-center justify-between">
            <h1 className="text-xl font-bold">Hevy Goals</h1>
            <UserBar />
        </header>
    );
}