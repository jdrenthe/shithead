export class ClipboardService {
    /**
     * Copies text to clipboard.
     * @param text The text to copy.
     */
    public static copyToClipboard(text: string): void {
        navigator.clipboard.writeText(text).catch(err => console.error('Clipboard copy failed:', err));
    }
}

// Global clipboard service
(window as any).clipboardService = {
    copyToClipboard: (text: string) => ClipboardService.copyToClipboard(text),
};