export class ScrollService {
    /**
     * Smoothly scrolls to an element by its ID.
     * @param elementId The ID of the element to scroll to.
     */
    public static scrollToElement(elementId: string): void {
        const element = document.querySelector(`#${elementId}`);
        if (element) {
            window.scrollTo({
                top: element.getBoundingClientRect().top + window.scrollY - 120,
                behavior: 'smooth',
            });
        }
    }

    /**
    * Handles the scroll event
    */
    public static scroll(): void {
        window.addEventListener('scroll', () => {
            const nav = document.querySelector('nav');
            if (!nav) return;

            if (window.scrollY > 0) {
                nav.classList.add('scrolled');
            } else {
                nav.classList.remove('scrolled');
            }
        });
    }
}

// Global scroll service
(window as any).scrollService = {   
    scrollToElement: (elementId: string) => ScrollService.scrollToElement(elementId),
    scroll: () => ScrollService.scroll()
};