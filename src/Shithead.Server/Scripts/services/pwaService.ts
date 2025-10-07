interface BeforeInstallPromptEvent extends Event {
    prompt: () => Promise<void>;
    userChoice: Promise<{ outcome: 'accepted' | 'dismissed' }>;
}

export class PwaService {
    private static deferredPrompt: BeforeInstallPromptEvent | null = null;

    /**
     * Initialize
     */
    public static initialize(): void {
        PwaService.beforeInstallPrompt();
        PwaService.loadServiceWorker();
    }

    /**
     * Before install prompt
     * Listens for the `beforeinstallprompt` event and saves it.
     */
    public static beforeInstallPrompt() {
        window.addEventListener('beforeinstallprompt', (event: Event) => {
            event.preventDefault();
            PwaService.deferredPrompt = event as BeforeInstallPromptEvent;
        });
    }

    /**
     * Checks if the install prompt event is available.
     * @returns `true` if prompt is null, otherwise `false`.
     */
    public static isInstallPromptNull(): boolean {
        return PwaService.deferredPrompt === null;
    }

    /**
     * Prompts the user to install the PWA.
     */
    public static async promptPwaInstall(): Promise<void> {
        if (!PwaService.deferredPrompt) return;

        PwaService.deferredPrompt.prompt();
        const { outcome } = await PwaService.deferredPrompt.userChoice;

        if (outcome === 'accepted') {
            PwaService.deferredPrompt = null;
        }
    }

    /**
     * Loads service worker
     */
    public static loadServiceWorker() {
        if ('serviceWorker' in navigator) {
            window.addEventListener('load', () => {
                navigator.serviceWorker
                    .register('service-worker.js')
                    .then((registration: ServiceWorkerRegistration) => {
                        console.log('ServiceWorker registration successful with scope:', registration.scope);
                    })
                    .catch((error: Error) => {
                        console.error('ServiceWorker registration failed:', error);
                    });
            });
        } else {
            console.warn('Service Workers are not supported in this browser.');
        }
    } 
}

PwaService.initialize();

// Global pwa service
(window as any).pwaService = {
    isInstallPromptNull: () => PwaService.isInstallPromptNull(),
    promptPwaInstall: () => PwaService.promptPwaInstall(),
};