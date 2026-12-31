// The keyboard of the terminal page.
let keyDown = null;
let keyUp = null;

function addKeyListener(dotnetObj) {
    removeKeyListener();
    keyDown = e => dotnetObj.invokeMethodAsync('OnKeyDown', e.key);
    keyUp = e => dotnetObj.invokeMethodAsync('OnKeyUp', e.key);
    document.addEventListener("keydown", keyDown);
    document.addEventListener("keyup", keyUp);
}

// The browser only lets go of the very function it was given, so they are remembered above.
function removeKeyListener() {
    if (keyDown) document.removeEventListener("keydown", keyDown);
    if (keyUp) document.removeEventListener("keyup", keyUp);
    keyDown = keyUp = null;
}
