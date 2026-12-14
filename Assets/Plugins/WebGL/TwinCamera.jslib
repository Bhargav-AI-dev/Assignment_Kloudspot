mergeInto(LibraryManager.library, {
    SendTwinCamera: function(id) {
        window.dispatchEvent(new CustomEvent("ON_CameraFeed_CLICK", {
            detail: {cameraId: UTF8ToString(id)}
        }));
    }
});
