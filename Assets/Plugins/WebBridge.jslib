mergeInto(LibraryManager.library, {
    NeuralSnake_DispatchEvent: function (eventNamePtr, jsonPtr) {
        var eventName = UTF8ToString(eventNamePtr);
        var jsonString = UTF8ToString(jsonPtr);
        var detailData = {};
        
        try {
            detailData = JSON.parse(jsonString);
        } catch (e) {
            detailData = { raw: jsonString };
        }

        var event = new CustomEvent(eventName, { 
            detail: detailData 
        });
        window.dispatchEvent(event);
    }
});
