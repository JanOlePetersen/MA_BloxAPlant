mergeInto(LibraryManager.library, {
    SaveFile: function(filenamePtr, dataPtr) {
        // Convert the pointer to string using UTF8ToString
        var filename = UTF8ToString(filenamePtr);
        var data = UTF8ToString(dataPtr);
        
        var blob = new Blob([data], { type: 'text/csv' });
        var a = document.createElement('a');
        a.href = URL.createObjectURL(blob);
        a.download = filename;
        a.click();
        URL.revokeObjectURL(a.href);
    }
});