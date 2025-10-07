// JQuery is declared globally
declare let $: any;

export class DragDropService {
    // .Net Object reference holder
    private static objectReference: any = null;

    // Card is not dropped
    private static cardIsNotDropped: boolean;

    /**
     * Initialize draggable
     */
    public static initializeDraggable(): void {
        $('.draggable').draggable({
            start: function (event: JQuery.TriggeredEvent, ui: JQueryUI.DraggableEventUIParams) {
                if (!$(this).hasClass('draggable')) {
                    event.preventDefault();
                    return;
                }

                $(this).css('z-index', 10);
                DragDropService.cardIsNotDropped = true;
            },
            stop: function () {
                // Resets position and z index
                $('.selected').css('z-index', 2);
                $(this).css({ left: '', top: '' });
            }
        });
    }

    /**
     * Initialize droppable elements using jQuery UI
     */
    public static initializeDroppable(): void {
        $('.droppable').droppable({
            drop: function (event: JQuery.TriggeredEvent, ui: JQueryUI.DroppableEventUIParam) {
                if (DragDropService.cardIsNotDropped) {
                    const dragId = ui.draggable.attr('id');
                    const dropId = $(this).attr('id');

                    DragDropService.objectReference.invokeMethodAsync('CardDropped', dragId, dropId);
                }

                DragDropService.cardIsNotDropped = false;
            }
        });
    }

    /**
     * Initialize draggable elements constrained to the x-axis
     */
    public static initializeDraggableX(): void {
        $('.draggable').draggable({ axis: 'x' });
    }

    /**
    * Sets the object reference
    * @param objR The object reference to store
    */
    public static SetObjectReference(objR: any) {
        DragDropService.objectReference = objR;
    }
}

// Global drag drop service
(window as any).dragDropService = {
    initializeDraggable: () => DragDropService.initializeDraggable(),
    initializeDroppable: () => DragDropService.initializeDroppable(),
    initializeDraggableX: () => DragDropService.initializeDraggableX(),
    setObjectReference: (objR: any) => DragDropService.SetObjectReference(objR)
};