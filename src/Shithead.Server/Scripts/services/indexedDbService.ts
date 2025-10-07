export class IndexedDbService {
    private static readonly DB_NAME = "KeyValueStore";
    private static readonly STORE_NAME = "store";
    private static readonly DB_VERSION = 1;

    /**
     * Opens the IndexedDB database and creates an object store if needed.
     */
    private static openDatabase(): Promise<IDBDatabase> {
        return new Promise((resolve, reject) => {
            const request = indexedDB.open(IndexedDbService.DB_NAME, IndexedDbService.DB_VERSION);

            request.onupgradeneeded = (event: IDBVersionChangeEvent) => {
                const db = (event.target as IDBOpenDBRequest).result;

                if (!db.objectStoreNames.contains(IndexedDbService.STORE_NAME)) {
                    db.createObjectStore(IndexedDbService.STORE_NAME, { keyPath: 'key' });
                }
            };

            request.onsuccess = (event: Event) => {
                resolve((event.target as IDBOpenDBRequest).result);
            };

            request.onerror = (event: Event) => {
                console.error('Database error:', (event.target as IDBOpenDBRequest).error);
                reject((event.target as IDBOpenDBRequest).error);
            };
        });
    }

    /**
     * Stores a key-value pair in IndexedDB.
     * @param key The key to store.
     * @param value The value to associate with the key.
     */
    public static async storeKeyValue(key: string, value: string): Promise<void> {
        const db = await IndexedDbService.openDatabase();

        return new Promise((resolve, reject) => {
            const transaction = db.transaction(IndexedDbService.STORE_NAME, 'readwrite');
            const store = transaction.objectStore(IndexedDbService.STORE_NAME);
            const request = store.put({ key, value });

            transaction.oncomplete = () => {
                resolve();
            };

            request.onerror = (event: Event) => {
                console.error(`Failed to store ${key}:`, (event.target as IDBRequest).error);
                reject((event.target as IDBRequest).error);
            };
        });
    }

    /**
     * Retrieves a value by key from IndexedDB.
     * @param key The key to look up.
     * @returns The value associated with the key, or null if not found.
     */
    public static async getKeyValue(key: string): Promise<string | null> {
        const db = await IndexedDbService.openDatabase();

        return new Promise((resolve, reject) => {
            const transaction = db.transaction(IndexedDbService.STORE_NAME, 'readonly');
            const store = transaction.objectStore(IndexedDbService.STORE_NAME);
            const request = store.get(key);

            request.onsuccess = () => resolve(request.result?.value || null);
            request.onerror = (event: Event) => reject((event.target as IDBRequest).error);
        });
    }
}

// Global indexed database Service
(window as any).indexedDbService = {
    storeKeyValue: (key: string, value: string) => IndexedDbService.storeKeyValue(key, value),
    getKeyValue: (key: string) => IndexedDbService.getKeyValue(key)
};