// The Norsk Data software archive for the floppy page: the catalogue, the images, and the files on a diskette.
// The catalogue has 1100 diskettes with 8600 files, so it stays here; the page only asks for the rows it shows.

const REPOSITORY = "https://raw.githubusercontent.com/RetroCoreLabs/norskdata-software-archive/main/";
const NDFS_LIBRARY = "lib/ndfs/ndfs-browser-bundle.js";

let catalogue = null;      // promise of the records
let diskettes = new Map(); // drive number -> { bytes, fileSystem }

// The sizes the floppy card can read: 128-byte sectors, 512-byte sectors on one side, 1024-byte sectors on two.
function readable(size) {
    return size === 256256 || size <= 327680 || (size >= 1179648 && size <= 1310720);
}

function isTestDisk(record, files) {
    if (/^TPE-MON|^TEST-PROG|^ND-TEST/i.test(record.volumeName || "")) return true;
    return files.some(f => /:TEST$|^TPE-MON|^INSTRUCTION-/i.test(f.name));
}

async function fetchJson(path) {
    const answer = await fetch(REPOSITORY + path);
    if (!answer.ok) throw new Error("the archive answered " + answer.status);
    return answer.json();
}

async function load() {
    const [records, products] = await Promise.all([fetchJson("catalog/floppies.json"), fetchJson("catalog/products.json")]);
    const names = new Map(products.map(p => [p.Id, p.Name]));
    const rows = [];
    for (const r of records) {
        const image = r.storage && r.storage.git && r.storage.git.imagePath;
        if (r.filesystem !== "ndfs" || !image || !readable(r.imageSizeBytes)) continue;
        const files = (r.ndfs && r.ndfs.files) || [];
        const product = names.get(r.productId) || "";
        rows.push({
            id: r.id,
            md5: r.md5,
            image: image,
            name: r.volumeName || r.id,
            productId: r.productId || "",
            product: product,
            version: r.version || "",
            disk: r.diskNumber || 0,
            size: r.imageSizeBytes,
            starts: r.bootFormat === "bpun" || r.bootFormat === "binary",
            tests: isTestDisk(r, files),
            damaged: !!(r.condition && r.condition.status),
            files: files,
            text: [r.volumeName, r.productId, product, r.version, r.id].join(" ").toUpperCase(),
            fileText: files.map(f => f.name).join(" ").toUpperCase()
        });
    }
    return rows;
}

function rows() {
    if (!catalogue) {
        catalogue = load();
        catalogue.catch(() => { catalogue = null; }); // the next call tries again
    }
    return catalogue;
}

function toRow(r) {
    return {
        id: r.id, name: r.name, productId: r.productId, product: r.product, version: r.version, disk: r.disk,
        size: r.size, starts: r.starts, tests: r.tests, damaged: r.damaged, fileCount: r.files.length
    };
}

const order = {
    name: (a, b) => a.name.localeCompare(b.name),
    product: (a, b) => (a.product || "\uffff").localeCompare(b.product || "\uffff") || a.name.localeCompare(b.name),
    version: (a, b) => a.version.localeCompare(b.version) || a.name.localeCompare(b.name),
    files: (a, b) => a.files.length - b.files.length || a.name.localeCompare(b.name)
};

// kind: "all", "starts" or "tests". Every word of the text must be found, in the label or in a file name.
export async function search(text, kind, sortBy, descending, offset, limit) {
    const words = text.toUpperCase().split(/\s+/).filter(w => w.length > 0);
    const found = (await rows()).filter(r =>
        (kind !== "starts" || r.starts) && (kind !== "tests" || (r.tests && r.starts)) &&
        words.every(w => r.text.includes(w) || r.fileText.includes(w)));
    found.sort(order[sortBy] || order.name);
    if (descending) found.reverse();
    return { total: found.length, rows: found.slice(offset, offset + limit).map(toRow) };
}

// A diskette by its number in the archive or by the MD5 sum of its image.
export async function find(key) {
    const r = (await rows()).find(x => x.id === key || x.md5 === key);
    return r ? toRow(r) : null;
}

export async function files(id) {
    const r = (await rows()).find(x => x.id === id);
    return r ? r.files.map(f => ({ name: f.name, user: f.userName || "", bytes: f.bytes || 0 })) : [];
}

export async function image(id) {
    const r = (await rows()).find(x => x.id === id);
    if (!r) throw new Error("the diskette is not in the archive");
    const answer = await fetch(REPOSITORY + r.image.split("/").map(encodeURIComponent).join("/"));
    if (!answer.ok) throw new Error("the archive answered " + answer.status);
    if (!r.image.endsWith(".gz")) return new Uint8Array(await answer.arrayBuffer());
    const unpacked = answer.body.pipeThrough(new DecompressionStream("gzip"));
    return new Uint8Array(await new Response(unpacked).arrayBuffer());
}

let library = null;
function ndfs() {
    if (!library) {
        library = new Promise((done, failed) => {
            const script = document.createElement("script");
            script.src = NDFS_LIBRARY;
            script.onload = () => done(NdfsLib);
            script.onerror = () => { library = null; failed(new Error("the file system library did not load")); };
            document.head.appendChild(script);
        });
    }
    return library;
}

// The files on a diskette that is in a drive, or null when it has no Norsk Data file system.
export async function filesOnImage(drive, bytes) {
    const lib = await ndfs();
    diskettes.delete(drive);
    try {
        const fileSystem = new lib.NdfsFileSystem(new Uint8Array(bytes), true);
        const list = [];
        for (const entry of fileSystem.getObjectEntries()) {
            if (!entry || !entry.objectName) continue;
            const name = entry.objectName + ":" + (entry.type || "");
            list.push({ name: name, user: entry.userName || "", bytes: entry.bytesInFile || 0 });
        }
        list.sort((a, b) => a.name.localeCompare(b.name));
        diskettes.set(drive, fileSystem);
        return { volume: fileSystem.getDirectoryName() || "", files: list };
    } catch (e) {
        console.info("no Norsk Data file system on this diskette: " + e.message);
        return null;
    }
}

export function readFile(drive, user, name) {
    const fileSystem = diskettes.get(drive);
    if (!fileSystem) throw new Error("the drive is empty");
    return new Uint8Array(fileSystem.readFile(user + "/" + name));
}

export function download(name, bytes) {
    const link = document.createElement("a");
    link.href = URL.createObjectURL(new Blob([bytes], { type: "application/octet-stream" }));
    link.download = name;
    link.click();
    setTimeout(() => URL.revokeObjectURL(link.href), 1000);
}

// The keyboard of a console screen. Only the keys the machine gets are taken from the browser: Tab, F5 and the like
// work as usual, Ctrl+C copies when text is marked, and pasted text is typed.
const consoleKeys = { Enter: '\r', Escape: '\u001b', Backspace: '\u007f', Delete: '\u007f' };

export function attachConsole(screen, console) {
    const type = text => console.invokeMethodAsync('TypeText', text);
    screen.addEventListener('scroll', () => {
        screen.scrolledBack = screen.scrollHeight - screen.scrollTop - screen.clientHeight > 30;
    });
    new ResizeObserver(() => followText(screen)).observe(screen);
    screen.addEventListener('keydown', e => {
        let text = consoleKeys[e.key];
        if (e.key.length === 1 && !e.metaKey) {
            const control = e.ctrlKey && !e.altKey; // Ctrl+Alt is AltGr, which makes characters such as @ and $
            if (!control) text = e.altKey && !e.ctrlKey ? undefined : e.key;
            else if (e.key === 'v' || (e.key === 'c' && String(getSelection()))) return;
            else if (/^[a-z]$/i.test(e.key) && !e.shiftKey) text = String.fromCharCode(e.key.charCodeAt(0) & 31);
        }
        if (text === undefined) return;
        e.preventDefault();
        type(text);
    });
    screen.addEventListener('paste', e => {
        e.preventDefault();
        type(e.clipboardData.getData('text').replace(/\r?\n/g, '\r'));
    });
}

// New text and a new window size keep the last line in view, unless the reader has scrolled back.
export function followText(screen) {
    if (screen && !screen.scrolledBack) screen.scrollTop = screen.scrollHeight;
}
