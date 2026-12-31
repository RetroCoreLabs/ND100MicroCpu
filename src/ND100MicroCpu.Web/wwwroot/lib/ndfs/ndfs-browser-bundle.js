"use strict";
var NdfsLib = (() => {
  var __defProp = Object.defineProperty;
  var __getOwnPropDesc = Object.getOwnPropertyDescriptor;
  var __getOwnPropNames = Object.getOwnPropertyNames;
  var __hasOwnProp = Object.prototype.hasOwnProperty;
  var __export = (target, all) => {
    for (var name in all)
      __defProp(target, name, { get: all[name], enumerable: true });
  };
  var __copyProps = (to, from, except, desc) => {
    if (from && typeof from === "object" || typeof from === "function") {
      for (let key of __getOwnPropNames(from))
        if (!__hasOwnProp.call(to, key) && key !== except)
          __defProp(to, key, { get: () => from[key], enumerable: !(desc = __getOwnPropDesc(from, key)) || desc.enumerable });
    }
    return to;
  };
  var __toCommonJS = (mod) => __copyProps(__defProp({}, "__esModule", { value: true }), mod);

  // src/index.ts
  var index_exports = {};
  __export(index_exports, {
    ACCESS_DEFAULT: () => ACCESS_DEFAULT,
    ACCESS_PUBLIC_READ: () => ACCESS_PUBLIC_READ,
    AccessPermissions: () => AccessPermissions,
    BitFile: () => BitFile,
    BlockPointer: () => BlockPointer,
    BootChoice: () => BootChoice,
    BootControllerType: () => BootControllerType,
    BootFormat: () => BootFormat,
    ChecksumValidation: () => ChecksumValidation,
    CpuIdentityError: () => CpuIdentityError,
    DISK_TYPES: () => DISK_TYPES,
    DiskFamily: () => DiskFamily,
    ENTRIES_PER_PAGE: () => ENTRIES_PER_PAGE,
    ENTRY_SIZE: () => ENTRY_SIZE,
    EXTENDED_INFO_OFFSET: () => EXTENDED_INFO_OFFSET,
    EXTENDED_INFO_SIZE: () => EXTENDED_INFO_SIZE,
    FILES_PER_OBJECT_BLOCK: () => FILES_PER_OBJECT_BLOCK,
    FIRST_ALLOCATABLE_BLOCK: () => FIRST_ALLOCATABLE_BLOCK,
    FT_ALLOCATED: () => FT_ALLOCATED,
    FT_CONTIGUOUS: () => FT_CONTIGUOUS,
    FT_INDEXED: () => FT_INDEXED,
    FT_LIBRARY: () => FT_LIBRARY,
    FT_MAGTAPE: () => FT_MAGTAPE,
    FT_PERIPHERAL: () => FT_PERIPHERAL,
    FT_SPOOLING: () => FT_SPOOLING,
    FT_TERMINAL: () => FT_TERMINAL,
    FileAccessType: () => FileAccessType,
    FileOperationType: () => FileOperationType,
    FileTypeFlags: () => FileTypeFlags,
    ImageTemplate: () => ImageTemplate,
    MASTER_BLOCK_OFFSET: () => MASTER_BLOCK_OFFSET,
    MASTER_BLOCK_SIZE: () => MASTER_BLOCK_SIZE,
    MAX_FRIENDS: () => MAX_FRIENDS,
    MAX_OBJECT_BLOCKS: () => MAX_OBJECT_BLOCKS,
    MAX_OBJECT_FILE_POINTERS: () => MAX_OBJECT_FILE_POINTERS,
    MAX_USERS: () => MAX_USERS,
    MAX_USER_FILE_POINTERS: () => MAX_USER_FILE_POINTERS,
    MasterBlock: () => MasterBlock,
    NDFS_NAME_MAX: () => NDFS_NAME_MAX,
    NDFS_NAME_TERMINATOR: () => NDFS_NAME_TERMINATOR,
    NDFS_PAGE_SIZE: () => NDFS_PAGE_SIZE,
    NDFS_TYPE_MAX: () => NDFS_TYPE_MAX,
    NdfsError: () => NdfsError,
    NdfsFileSystem: () => NdfsFileSystem,
    OBJECT_ENTRY_IN_USE: () => OBJECT_ENTRY_IN_USE,
    ObjectBlockCollisionError: () => ObjectBlockCollisionError,
    ObjectBlockLimitError: () => ObjectBlockLimitError,
    ObjectEntry: () => ObjectEntry,
    ObjectFile: () => ObjectFile,
    PAGES_PER_INDEX_BLOCK: () => PAGES_PER_INDEX_BLOCK,
    PAGES_PER_OBJECT_BLOCK: () => PAGES_PER_OBJECT_BLOCK,
    PERM_APPEND: () => PERM_APPEND,
    PERM_DELETE: () => PERM_DELETE,
    PERM_EXECUTE: () => PERM_EXECUTE,
    PERM_READ: () => PERM_READ,
    PERM_WRITE: () => PERM_WRITE,
    PointerType: () => PointerType,
    RTFIL_TYPE_SEGMENT_NAME: () => RTFIL_TYPE_SEGMENT_NAME,
    SEGFILE_COUNT: () => SEGFILE_COUNT,
    SEGNAME_IMAGE_DPIT: () => SEGNAME_IMAGE_DPIT,
    SEGNAME_MAX: () => SEGNAME_MAX,
    SEGNAME_SAVE_DPIT: () => SEGNAME_SAVE_DPIT,
    USERS_PER_INDEX_BLOCK: () => USERS_PER_INDEX_BLOCK,
    USER_ENTRY_FLAG: () => USER_ENTRY_FLAG,
    UserEntry: () => UserEntry,
    UserFile: () => UserFile,
    UserFriend: () => UserFriend,
    XAT_EXTENSION: () => XAT_EXTENSION,
    XAT_KEYS: () => XAT_KEYS,
    XAT_KEY_HOLES: () => XAT_KEY_HOLES,
    bootBlob: () => bootBlob,
    checkAccess: () => checkAccess,
    collectSegmentNames: () => collectSegmentNames,
    computeFileNumber: () => computeFileNumber,
    createNdfsImage: () => createNdfsImage,
    dateToNdTime: () => dateToNdTime,
    decodePackedName: () => decodePackedName,
    deserializeXat: () => deserializeXat,
    detectBootFormat: () => detectBootFormat,
    detectControllerType: () => detectControllerType,
    diskTypeCount: () => diskTypeCount,
    exportSegment: () => exportSegment,
    findDiskType: () => findDiskType,
    findSegment: () => findSegment,
    findSegmentByName: () => findSegmentByName,
    findSymbol: () => findSymbol,
    findSystemFile: () => findSystemFile,
    getAccessLevel: () => getAccessLevel,
    getDiskType: () => getDiskType,
    getFriendPermissions: () => getFriendPermissions,
    getXatFileName: () => getXatFileName,
    importSegment: () => importSegment,
    isTextType: () => isTextType,
    isXatFile: () => isXatFile,
    listSegments: () => listSegments,
    loadBootCode: () => loadBootCode,
    nameRecords: () => nameRecords,
    ndTimeToDate: () => ndTimeToDate,
    objectEntryToXat: () => objectEntryToXat,
    optionsForDiskType: () => optionsForDiskType,
    readCpuIdentity: () => readCpuIdentity,
    readNdfsName: () => readNdfsName,
    readUint16BE: () => readUint16BE,
    readUint32BE: () => readUint32BE,
    scsiLastPage: () => scsiLastPage,
    segmentWordOffset: () => segmentWordOffset,
    serializeXat: () => serializeXat,
    setParity: () => setParity,
    sintran: () => sintran_exports,
    stripParity: () => stripParity,
    wildmatch: () => wildmatch,
    writeCpuIdentity: () => writeCpuIdentity,
    writeNdfsName: () => writeNdfsName,
    writeUint16BE: () => writeUint16BE,
    writeUint32BE: () => writeUint32BE,
    xatToObjectEntry: () => xatToObjectEntry
  });

  // src/constants.ts
  var NDFS_PAGE_SIZE = 2048;
  var NDFS_NAME_TERMINATOR = 39;
  var NDFS_NAME_MAX = 16;
  var NDFS_TYPE_MAX = 4;
  var ENTRIES_PER_PAGE = 32;
  var ENTRY_SIZE = 64;
  var MAX_USER_FILE_POINTERS = 8;
  var MAX_OBJECT_FILE_POINTERS = 512;
  var PAGES_PER_OBJECT_BLOCK = 8;
  var FILES_PER_OBJECT_BLOCK = PAGES_PER_OBJECT_BLOCK * ENTRIES_PER_PAGE;
  var PAGES_PER_INDEX_BLOCK = 512;
  var USERS_PER_INDEX_BLOCK = PAGES_PER_INDEX_BLOCK / PAGES_PER_OBJECT_BLOCK;
  var MAX_OBJECT_BLOCKS = 16;
  var MAX_USERS = 256;
  var MAX_FRIENDS = 8;
  var MASTER_BLOCK_OFFSET = 2016;
  var EXTENDED_INFO_OFFSET = 2e3;
  var MASTER_BLOCK_SIZE = 32;
  var EXTENDED_INFO_SIZE = 16;
  var FIRST_ALLOCATABLE_BLOCK = 7;
  var USER_ENTRY_FLAG = 129;
  var OBJECT_ENTRY_IN_USE = 128;

  // src/types.ts
  var PointerType = /* @__PURE__ */ ((PointerType2) => {
    PointerType2[PointerType2["Contiguous"] = 0] = "Contiguous";
    PointerType2[PointerType2["Indexed"] = 1] = "Indexed";
    PointerType2[PointerType2["SubIndexed"] = 2] = "SubIndexed";
    PointerType2[PointerType2["Reserved"] = 3] = "Reserved";
    return PointerType2;
  })(PointerType || {});
  var BootFormat = /* @__PURE__ */ ((BootFormat2) => {
    BootFormat2["None"] = "none";
    BootFormat2["Binary"] = "binary";
    BootFormat2["BPUN"] = "bpun";
    BootFormat2["FloMon"] = "flomon";
    return BootFormat2;
  })(BootFormat || {});
  var BootControllerType = /* @__PURE__ */ ((BootControllerType3) => {
    BootControllerType3["Unknown"] = "unknown";
    BootControllerType3["SmdEcc"] = "smd_ecc";
    BootControllerType3["Winchester"] = "winchester";
    BootControllerType3["Scsi"] = "scsi";
    BootControllerType3["Floppy"] = "floppy";
    return BootControllerType3;
  })(BootControllerType || {});
  var FileAccessType = /* @__PURE__ */ ((FileAccessType2) => {
    FileAccessType2[FileAccessType2["Own"] = 0] = "Own";
    FileAccessType2[FileAccessType2["Friend"] = 1] = "Friend";
    FileAccessType2[FileAccessType2["Public"] = 2] = "Public";
    return FileAccessType2;
  })(FileAccessType || {});
  var FileOperationType = /* @__PURE__ */ ((FileOperationType2) => {
    FileOperationType2[FileOperationType2["Read"] = 0] = "Read";
    FileOperationType2[FileOperationType2["Write"] = 1] = "Write";
    FileOperationType2[FileOperationType2["Append"] = 2] = "Append";
    FileOperationType2[FileOperationType2["Execute"] = 3] = "Execute";
    FileOperationType2[FileOperationType2["Delete"] = 4] = "Delete";
    FileOperationType2[FileOperationType2["List"] = 5] = "List";
    return FileOperationType2;
  })(FileOperationType || {});
  var ChecksumValidation = /* @__PURE__ */ ((ChecksumValidation2) => {
    ChecksumValidation2["Valid"] = "valid";
    ChecksumValidation2["Invalid"] = "invalid";
    return ChecksumValidation2;
  })(ChecksumValidation || {});
  var ImageTemplate = /* @__PURE__ */ ((ImageTemplate3) => {
    ImageTemplate3["Floppy360KB"] = "floppy_360kb";
    ImageTemplate3["Floppy12MB"] = "floppy_12mb";
    ImageTemplate3["Smd75MB"] = "smd_75mb";
    ImageTemplate3["Winchester74MB"] = "winchester_74mb";
    ImageTemplate3["Custom"] = "custom";
    ImageTemplate3["Scsi126MB"] = "scsi_126mb";
    return ImageTemplate3;
  })(ImageTemplate || {});
  var BootChoice = /* @__PURE__ */ ((BootChoice2) => {
    BootChoice2["Auto"] = "auto";
    BootChoice2["None"] = "none";
    BootChoice2["Smd"] = "smd";
    BootChoice2["Winchester"] = "winchester";
    BootChoice2["Scsi"] = "scsi";
    BootChoice2["Floppy360"] = "floppy360";
    BootChoice2["Floppy616"] = "floppy616";
    return BootChoice2;
  })(BootChoice || {});
  var FileTypeFlags = /* @__PURE__ */ ((FileTypeFlags2) => {
    FileTypeFlags2[FileTypeFlags2["None"] = 0] = "None";
    FileTypeFlags2[FileTypeFlags2["TerminalFile"] = 1] = "TerminalFile";
    FileTypeFlags2[FileTypeFlags2["PeripheralFile"] = 2] = "PeripheralFile";
    FileTypeFlags2[FileTypeFlags2["SpoolingFile"] = 4] = "SpoolingFile";
    FileTypeFlags2[FileTypeFlags2["IndexedFile"] = 8] = "IndexedFile";
    FileTypeFlags2[FileTypeFlags2["ContiguousFile"] = 16] = "ContiguousFile";
    FileTypeFlags2[FileTypeFlags2["AllocatedFile"] = 32] = "AllocatedFile";
    FileTypeFlags2[FileTypeFlags2["MagneticTapeFile"] = 64] = "MagneticTapeFile";
    FileTypeFlags2[FileTypeFlags2["LibraryFile"] = 128] = "LibraryFile";
    return FileTypeFlags2;
  })(FileTypeFlags || {});

  // src/endian.ts
  function readUint16BE(data, offset) {
    return data[offset] << 8 | data[offset + 1];
  }
  function readUint32BE(data, offset) {
    return (data[offset] << 24 | data[offset + 1] << 16 | data[offset + 2] << 8 | data[offset + 3]) >>> 0;
  }
  function writeUint16BE(data, offset, value) {
    data[offset] = value >>> 8 & 255;
    data[offset + 1] = value & 255;
  }
  function writeUint32BE(data, offset, value) {
    data[offset] = value >>> 24 & 255;
    data[offset + 1] = value >>> 16 & 255;
    data[offset + 2] = value >>> 8 & 255;
    data[offset + 3] = value & 255;
  }

  // src/ndfs-name.ts
  function readNdfsName(data, offset, maxLen) {
    let end = 0;
    for (let i = 0; i < maxLen; i++) {
      const b = data[offset + i];
      if (b === NDFS_NAME_TERMINATOR || b === 0) break;
      end++;
    }
    let result = "";
    for (let i = 0; i < end; i++) {
      result += String.fromCharCode(data[offset + i]);
    }
    return result;
  }
  function writeNdfsName(data, offset, name, maxLen) {
    const upper = name.toUpperCase();
    const len = Math.min(upper.length, maxLen);
    for (let i = 0; i < len; i++) {
      data[offset + i] = upper.charCodeAt(i) & 127;
    }
    if (len < maxLen) {
      data[offset + len] = NDFS_NAME_TERMINATOR;
      for (let i = len + 1; i < maxLen; i++) {
        data[offset + i] = 0;
      }
    }
  }

  // src/nd-time.ts
  var ND_EPOCH = 1950;
  function ndTimeToDate(value) {
    if (value === 0) return null;
    const year = (value >>> 26 & 63) + ND_EPOCH;
    const month = value >>> 22 & 15;
    const day = value >>> 17 & 31;
    const hour = value >>> 12 & 31;
    const minute = value >>> 6 & 63;
    const second = value & 63;
    return new Date(year, month - 1, day, hour, minute, second);
  }
  function dateToNdTime(date) {
    if (date === null) return 0;
    const year = date.getFullYear() - ND_EPOCH;
    if (year < 0 || year > 63) return 0;
    return ((year & 63) << 26 | (date.getMonth() + 1 & 15) << 22 | (date.getDate() & 31) << 17 | (date.getHours() & 31) << 12 | (date.getMinutes() & 63) << 6 | date.getSeconds() & 63) >>> 0;
  }

  // src/block-pointer.ts
  var BlockPointer = class _BlockPointer {
    constructor(blockId = 0, type = 0 /* Contiguous */) {
      this.blockId = blockId & 1073741823;
      this.type = type;
    }
    /** Create from a 32-bit native value. */
    static fromNative(value) {
      const type = value >>> 30;
      const blockId = value & 1073741823;
      return new _BlockPointer(blockId, type);
    }
    /** Create from big-endian bytes at offset. */
    static fromBytes(data, offset) {
      return _BlockPointer.fromNative(readUint32BE(data, offset));
    }
    /** Get the 32-bit native representation. */
    get native() {
      return ((this.type & 3) << 30 | this.blockId & 1073741823) >>> 0;
    }
    /** Check if this pointer is valid (non-zero blockId, non-reserved type). */
    isValid() {
      return this.blockId > 0 && this.type !== 3 /* Reserved */;
    }
    /** Serialize to big-endian bytes at offset. */
    toBytes(data, offset) {
      writeUint32BE(data, offset, this.native);
    }
    /** Serialize to a new 4-byte array. */
    toBytesArray() {
      const buf = new Uint8Array(4);
      this.toBytes(buf, 0);
      return buf;
    }
    toString() {
      return `${this.blockId} (${PointerType[this.type]})`;
    }
  };

  // src/master-block.ts
  var MasterBlock = class _MasterBlock {
    constructor() {
      this.directoryName = "";
      this.objectFilePointer = null;
      this.userFilePointer = null;
      this.bitFilePointer = null;
      this.unreservedPages = 0;
      this.imageSize = 0;
      // Extended info fields
      this.extChecksum = 0;
      this.extReserved1 = 0;
      this.extReserved2 = 0;
      this.extReserved3 = 0;
      this.extFlagWord = 0;
      this.extLastSystemNumber = 0;
      this.extPagesAvailable = 0;
      this.extCalculatedChecksum = 0;
      this.extValid = false;
      this.checksumState = "invalid" /* Invalid */;
      this.hasFlomon = false;
    }
    static {
      /**
       * Extended-info flag word (1754B) bit 15: "directory entered / in use".
       *
       * The kernel sets it on enter (CHDSI 37763B, `BSET ONE 170`) and clears it on release
       * (REENB 40162B, `BSET ZRO 170`). A stored 0x8000 means the volume was left entered by
       * the system in `extLastSystemNumber`. Bits 0-14 have no known meaning — preserve them.
       *
       * NOTE: system number 0 means NO OWNER recorded — never report "entered by system 0".
       */
      this.EXT_FLAG_ENTERED = 32768;
    }
    /** True when the volume was left "entered" (flag bit 15 set) and not cleanly released. */
    get isDirectoryEntered() {
      return (this.extFlagWord & _MasterBlock.EXT_FLAG_ENTERED) !== 0;
    }
    /**
     * Compute the extended-info checksum exactly as the kernel does: a plain 16-bit
     * ADDITIVE SUM of the seven words FOLLOWING the checksum slot (words 1751B-1757B).
     *
     * Kernel-proven from both sides of the carved 006-S3FS segment — the writer WXDIR
     * (37702B) and the enter-directory validator CHDSI (37763B) run the identical
     * `ADD ,X 0` accumulation loop. There is no XOR, and the system number is simply one of
     * the seven summed words, not a separate addend.
     */
    static computeExtChecksum(reserved1, reserved2, reserved3, flagWord, systemNumber, pagesHi, pagesLo) {
      const sum = reserved1 + reserved2 + reserved3 + flagWord + systemNumber + pagesHi + pagesLo;
      return sum & 65535;
    }
    /**
     * Parse a master block (and extended info) from a full page 0 buffer.
     * The buffer must be at least NDFS_PAGE_SIZE bytes.
     */
    static fromBytes(pageData) {
      if (pageData.length < NDFS_PAGE_SIZE) {
        throw new Error("Page data too small for master block");
      }
      const mb = new _MasterBlock();
      const off = MASTER_BLOCK_OFFSET;
      mb.directoryName = readNdfsName(pageData, off, NDFS_NAME_MAX);
      mb.objectFilePointer = BlockPointer.fromBytes(pageData, off + 16);
      mb.userFilePointer = BlockPointer.fromBytes(pageData, off + 20);
      mb.bitFilePointer = BlockPointer.fromBytes(pageData, off + 24);
      mb.unreservedPages = readUint32BE(pageData, off + 28);
      const ext = EXTENDED_INFO_OFFSET;
      mb.extChecksum = readUint16BE(pageData, ext);
      mb.extReserved1 = readUint16BE(pageData, ext + 2);
      mb.extReserved2 = readUint16BE(pageData, ext + 4);
      mb.extReserved3 = readUint16BE(pageData, ext + 6);
      mb.extFlagWord = readUint16BE(pageData, ext + 8);
      mb.extLastSystemNumber = readUint16BE(pageData, ext + 10);
      mb.extPagesAvailable = readUint32BE(pageData, ext + 12);
      const pagesLo = mb.extPagesAvailable & 65535;
      const pagesHi = mb.extPagesAvailable >>> 16 & 65535;
      const calculated = _MasterBlock.computeExtChecksum(
        mb.extReserved1,
        mb.extReserved2,
        mb.extReserved3,
        mb.extFlagWord,
        mb.extLastSystemNumber,
        pagesHi,
        pagesLo
      );
      mb.extCalculatedChecksum = calculated;
      mb.checksumState = mb.extChecksum === calculated ? "valid" /* Valid */ : "invalid" /* Invalid */;
      mb.hasFlomon = _MasterBlock.detectFlomon(pageData);
      if (mb.hasFlomon) {
        mb.extValid = false;
      } else {
        const checksumNonZero = mb.extChecksum !== 0;
        const checksumOk = mb.checksumState === "valid" /* Valid */;
        mb.extValid = checksumNonZero && checksumOk;
      }
      return mb;
    }
    /**
     * Detect FLOMON boot format by checking for the zero-address/count/checksum pattern.
     * FLOMON disks have a simplified boot loader where the BPUN binary section
     * has address=0, count=0, and checksum=0.
     */
    static detectFlomon(pageData) {
      let exclamationPos = -1;
      for (let i = 0; i < Math.min(pageData.length, 256); i++) {
        if (pageData[i] === 33) {
          exclamationPos = i;
          break;
        }
      }
      if (exclamationPos < 0) return false;
      const afterExcl = exclamationPos + 1;
      if (afterExcl + 4 > pageData.length) return false;
      const addr = readUint16BE(pageData, afterExcl);
      const count = readUint16BE(pageData, afterExcl + 2);
      return addr === 0 && count === 0;
    }
    /** Check if the master block is valid. */
    isValid() {
      if (this.directoryName.length > 0) {
        for (let i = 0; i < this.directoryName.length; i++) {
          const c = this.directoryName.charCodeAt(i);
          if (c < 32 || c > 126) return false;
        }
      }
      let hasValidPointer = false;
      if (this.objectFilePointer !== null && this.objectFilePointer.isValid()) hasValidPointer = true;
      if (this.userFilePointer !== null && this.userFilePointer.isValid()) hasValidPointer = true;
      if (this.bitFilePointer !== null && this.bitFilePointer.isValid()) hasValidPointer = true;
      return hasValidPointer || this.directoryName.length > 0;
    }
    /** Write the master block to page data at the standard offset. */
    writeToBytes(pageData) {
      if (pageData.length < NDFS_PAGE_SIZE) {
        throw new Error("Page buffer too small for master block");
      }
      const off = MASTER_BLOCK_OFFSET;
      pageData.fill(0, off, off + 32);
      writeNdfsName(pageData, off, this.directoryName, NDFS_NAME_MAX);
      if (this.objectFilePointer) this.objectFilePointer.toBytes(pageData, off + 16);
      if (this.userFilePointer) this.userFilePointer.toBytes(pageData, off + 20);
      if (this.bitFilePointer) this.bitFilePointer.toBytes(pageData, off + 24);
      writeUint32BE(pageData, off + 28, this.unreservedPages);
    }
    /** Write extended info to page data. */
    writeExtendedInfo(pageData) {
      if (pageData.length < NDFS_PAGE_SIZE) {
        throw new Error("Page buffer too small for extended info");
      }
      const ext = EXTENDED_INFO_OFFSET;
      const pagesLo = this.extPagesAvailable & 65535;
      const pagesHi = this.extPagesAvailable >>> 16 & 65535;
      const checksum = _MasterBlock.computeExtChecksum(
        this.extReserved1,
        this.extReserved2,
        this.extReserved3,
        this.extFlagWord,
        this.extLastSystemNumber,
        pagesHi,
        pagesLo
      );
      writeUint16BE(pageData, ext, checksum);
      writeUint16BE(pageData, ext + 2, this.extReserved1);
      writeUint16BE(pageData, ext + 4, this.extReserved2);
      writeUint16BE(pageData, ext + 6, this.extReserved3);
      writeUint16BE(pageData, ext + 8, this.extFlagWord);
      writeUint16BE(pageData, ext + 10, this.extLastSystemNumber);
      writeUint32BE(pageData, ext + 12, this.extPagesAvailable);
    }
  };

  // src/bit-file.ts
  var BitFile = class _BitFile {
    constructor() {
      this.indexPointer = null;
      /**
       * Pages the bitmap covers. SINTRAN sizes the bitmap to the PHYSICAL DEVICE (e.g. 38400
       * on a 75MB SMD pack), not to the declared capacity.
       */
      this.totalPages = 0;
      /**
       * Highest allocatable page + 1 — the descending allocator's ceiling.
       *
       * SINTRAN bounds the allocatable window by the directory's DECLARED CAPACITY
       * (extPagesAvailable, words 1756B-1757B), not by the device size. On PACK-ONE the
       * capacity is 36945, so the highest allocatable page is 36944; pages 36945..38399 are a
       * deliberate free-but-unreachable gap (the drive's bad-sector spare region) — they stay
       * 0 in the bitmap yet are never handed out.
       *
       * Defaults to totalPages when the capacity is unknown (FLOMON floppies carry no valid
       * extended-info block). Always clamped to totalPages: the real Winchester WD0.img
       * declares a capacity 36 pages LARGER than the file, and allocating there would run off
       * the end.
       */
      this.allocCeiling = 0;
      /**
       * Page where the bit file itself starts (BA). 0 = not known; the SINTRAN placement rules that
       * start from BA then fall back to the top-down search.
       */
      this.bitAddress = 0;
      /**
       * The 256 page block of the last page given by {@link findFreeDataBlock}, or null for a fresh
       * bit file (SINTRAN's "cold start").
       */
      this.cursorBlock = null;
      this.bitmap = null;
    }
    /** Initialize a new empty bitmap for the given total page count. */
    initialize(totalPages) {
      this.totalPages = totalPages;
      this.cursorBlock = null;
      this.allocCeiling = totalPages;
      const bitmapBytes = Math.ceil(totalPages / 8) + 1 & ~1;
      this.bitmap = new Uint8Array(bitmapBytes);
    }
    /** Load bitmap data from raw bytes, padded to a whole number of 16-bit words. */
    loadBitmap(data) {
      this.cursorBlock = null;
      this.bitmap = new Uint8Array(data.length + 1 & ~1);
      this.bitmap.set(data);
    }
    /**
     * Byte index and bit index of `blockId` in the on-disk bitmap.
     *
     * Page N lives in 16-bit WORD N/16, at bit N%16 counting from the LSB.
     *
     * AUTHORITY: SINTRAN III System Supervisor, ND-30.003.007 EN, appendix F.2
     * "Bit-File":
     *
     * ```
     * PAGE = BLOCK*400B + WORD*20B + BIT
     * ```
     *
     * 20B is 16 decimal, so ONE 16-BIT WORD MAPS 16 PAGES - not one byte mapping 8. And
     * because the formula ADDS the bit number, page x sits at bit 0, the least
     * significant bit. The Norwegian edition (ND-30.003.7 NO) carries the identical
     * formula, and SINTRAN's own allocator agrees: TPAGF at 51043B forms the word index
     * with `SHA ZIN SHR 4`, i.e. page/16.
     *
     * The image is big-endian, so the word at index w occupies bytes w*2 (high) and
     * w*2+1 (low). Page N therefore lands in the OTHER byte of the pair from where a
     * naive "byte N/8, bit N%8" scheme would put it, which reduces to flipping the low
     * bit of the byte index.
     *
     * WHY THIS MATTERS: this library previously used the naive byte scheme. Being wrong
     * in both reader and writer, it was self-consistent and every round-trip test
     * passed - but on a pack written by real SINTRAN it reads the allocation map with
     * every byte pair swapped. Measured on three genuine ND media, the naive scheme
     * reports 32, 4 and 3 pages that demonstrably hold file data as FREE; this scheme
     * reports none. Handing those pages out would have overwritten live files.
     */
    static bitPosition(blockId) {
      return [blockId >>> 3 ^ 1, blockId & 7];
    }
    /** Check if a block is marked as used. */
    isBlockUsed(blockId) {
      if (this.bitmap === null || blockId >= this.totalPages) return false;
      const [byteIndex, bitIndex] = _BitFile.bitPosition(blockId);
      return (this.bitmap[byteIndex] & 1 << bitIndex) !== 0;
    }
    /** Mark a block as used. */
    markBlockUsed(blockId) {
      if (this.bitmap === null || blockId >= this.totalPages) {
        throw new RangeError(`Block ID ${blockId} out of range`);
      }
      const [byteIndex, bitIndex] = _BitFile.bitPosition(blockId);
      this.bitmap[byteIndex] |= 1 << bitIndex;
    }
    /** Mark a block as free. */
    markBlockFree(blockId) {
      if (this.bitmap === null || blockId >= this.totalPages) {
        throw new RangeError(`Block ID ${blockId} out of range`);
      }
      const [byteIndex, bitIndex] = _BitFile.bitPosition(blockId);
      this.bitmap[byteIndex] &= ~(1 << bitIndex);
    }
    /** Count total used pages. */
    calcUsedPages() {
      if (this.bitmap === null) return 0;
      let count = 0;
      for (let i = 0; i < this.totalPages; i++) {
        if (this.isBlockUsed(i)) count++;
      }
      return count;
    }
    /** Get number of free pages. */
    getFreePages() {
      return this.totalPages - this.calcUsedPages();
    }
    /**
     * Highest page the allocator may consider (inclusive), or -1 if there is no usable
     * window. Bounded by {@link allocCeiling} — the DECLARED CAPACITY, not the device size —
     * and clamped to the bitmap so a stale ceiling can never index past it.
     */
    topScanIndex() {
      let ceiling = this.allocCeiling;
      if (ceiling <= 0 || ceiling > this.totalPages) ceiling = this.totalPages;
      if (ceiling <= FIRST_ALLOCATABLE_BLOCK) return -1;
      return ceiling - 1;
    }
    /**
     * Find a single free block, scanning HIGH -> LOW.
     *
     * KERNEL-CORRECTED: SINTRAN allocates from the TOP of the volume downward. The scanner
     * TESTP (51355B) only ever DECREMENTS its bitmap word index (`AAX -1` at 51372B and
     * 51401B) — it never increments — bounded below by the block-7 floor. This matches the
     * @CREATE-FILE rule "contiguous files are positioned in the highest page addresses".
     * The old upward scan produced the opposite layout to genuine SINTRAN.
     *
     * Blocks 0-6 are system-reserved and are never handed out.
     * Returns the block ID, or -1 if no free block exists.
     */
    findFirstFreeBlock() {
      for (let i = this.topScanIndex(); i >= FIRST_ALLOCATABLE_BLOCK; i--) {
        if (!this.isBlockUsed(i)) return i;
      }
      return -1;
    }
    // ---- SINTRAN placement rules (RSBPG and RSPAG) -------------------------------------------
    // See docs/NDFS-ALLOCATION-RULES.md and docs/CREATE-DIRECTORY-PLACEMENT.md.
    ceiling() {
      let c = this.allocCeiling;
      if (c <= 0 || c > this.totalPages) c = this.totalPages;
      return c;
    }
    pageOk(page, ceiling) {
      return page >= FIRST_ALLOCATABLE_BLOCK && page < ceiling && !this.isBlockUsed(page);
    }
    /**
     * SINTRAN's RSBPG rule: index blocks, user and object pages.
     *
     * Start at page `hint OR 15` (the top bit of the bitmap word that holds the hint) and take the
     * first free page going down. If the word is full: word+1 (lowest bit first), word-1 (highest
     * bit first), word+2, word-2 and so on. Pages below the first allocatable block and at or above
     * the ceiling are never given. The page is NOT marked used. Returns -1 when there is none.
     */
    findFreeNear(hint) {
      const ceiling = this.ceiling();
      if (ceiling <= FIRST_ALLOCATABLE_BLOCK) return -1;
      const nwords = ceiling + 15 >>> 4;
      let word = hint >>> 4;
      if (word >= nwords) word = nwords - 1;
      for (let bit = 15; bit >= 0; bit--) {
        const p = word * 16 + bit;
        if (this.pageOk(p, ceiling)) return p;
      }
      for (let step = 1; step <= nwords; step++) {
        let w = word + step;
        if (w < nwords) {
          for (let bit = 0; bit < 16; bit++) {
            const p = w * 16 + bit;
            if (this.pageOk(p, ceiling)) return p;
          }
        }
        if (word >= step) {
          w = word - step;
          for (let bit = 15; bit >= 0; bit--) {
            const p = w * 16 + bit;
            if (this.pageOk(p, ceiling)) return p;
          }
        }
      }
      return -1;
    }
    /**
     * RSBPG rule with the hint taken from the bit file: `bitAddress - 1`. Falls back to
     * {@link findFirstFreeBlock} when `bitAddress` is 0.
     */
    findFreeHint() {
      if (this.bitAddress === 0) return this.findFirstFreeBlock();
      return this.findFreeNear(this.bitAddress - 1);
    }
    /**
     * First 256 page block RSPAG looks in when nothing was allocated yet: lastPage =
     * (ceiling-1) div 16384, BP = (bitAddress+1) div 16384; lastPage > BP: block 0 of lastPage;
     * lastPage = BP: the block of bitAddress+1; lastPage < BP: block 63 of lastPage. Returns page div 256.
     */
    coldStartBlock() {
      const ceiling = this.ceiling();
      const lastPage = (ceiling > 0 ? ceiling - 1 : 0) >>> 14;
      const baPage = this.bitAddress + 1 >>> 14;
      if (lastPage > baPage) return lastPage * 64;
      if (lastPage === baPage) return this.bitAddress + 1 >>> 8;
      return lastPage * 64 + 63;
    }
    /**
     * SINTRAN's RSPAG rule: data pages of indexed files and files of one page.
     *
     * Search 256 page blocks: the cursor block (or the cold start block), then +1, -1, +2, -2 ...;
     * in a block the LOWEST free page wins. On success the cursor moves to the block of the page
     * found. The page is NOT marked used. Falls back to {@link findFirstFreeBlock} when `bitAddress`
     * is 0. Returns -1 when the disk is full.
     */
    findFreeDataBlock() {
      if (this.bitAddress === 0) return this.findFirstFreeBlock();
      const ceiling = this.ceiling();
      if (ceiling <= FIRST_ALLOCATABLE_BLOCK) return -1;
      const nblocks = ceiling + 255 >>> 8;
      let b0 = this.cursorBlock !== null ? this.cursorBlock : this.coldStartBlock();
      if (b0 >= nblocks) b0 = nblocks - 1;
      for (let step = 0; step <= nblocks; step++) {
        const cands = [];
        if (step === 0) {
          cands.push(b0);
        } else {
          if (b0 + step < nblocks) cands.push(b0 + step);
          if (b0 >= step) cands.push(b0 - step);
        }
        for (const b of cands) {
          for (let k = 0; k < 256; k++) {
            const p = b * 256 + k;
            if (this.pageOk(p, ceiling)) {
              this.cursorBlock = b;
              return p;
            }
          }
        }
      }
      return -1;
    }
    /**
     * Find a contiguous run of free blocks, scanning HIGH -> LOW so the run lands in the
     * highest available addresses (SINTRAN's downward range reserve, RSPAG 51120B -> TESTP).
     * Returns the LOWEST block of the run (its start), or -1.
     */
    findFreeBlockRange(blocksNeeded) {
      if (blocksNeeded === 0 || blocksNeeded > this.totalPages) return -1;
      const top = this.topScanIndex();
      if (top < FIRST_ALLOCATABLE_BLOCK) return -1;
      let consecutiveFree = 0;
      for (let i = top; i >= FIRST_ALLOCATABLE_BLOCK; i--) {
        if (!this.isBlockUsed(i)) {
          consecutiveFree++;
          if (consecutiveFree >= blocksNeeded) return i;
        } else {
          consecutiveFree = 0;
        }
      }
      return -1;
    }
    /**
     * Allocate a range of blocks (mark as used).
     * Blocks 0-6 cannot be allocated. Returns false if any block is already used.
     */
    allocateBlocks(startBlock, count) {
      if (startBlock < FIRST_ALLOCATABLE_BLOCK) return false;
      if (startBlock + count > this.totalPages) return false;
      for (let i = startBlock; i < startBlock + count; i++) {
        if (this.isBlockUsed(i)) return false;
      }
      for (let i = startBlock; i < startBlock + count; i++) {
        this.markBlockUsed(i);
      }
      return true;
    }
    /** Free a range of blocks. */
    freeBlocks(startBlock, count) {
      for (let i = startBlock; i < startBlock + count && i < this.totalPages; i++) {
        this.markBlockFree(i);
      }
    }
    /** Get a copy of the raw bitmap data. */
    getBitmapData() {
      if (this.bitmap === null) return new Uint8Array(0);
      const copy = new Uint8Array(this.bitmap.length);
      copy.set(this.bitmap);
      return copy;
    }
    /**
     * Write bitmap data into page-aligned buffers for disk writing.
     * Returns an array of page buffers to write starting at the pointer's block ID.
     */
    toPageBuffers(maxPages) {
      if (this.bitmap === null) return [];
      let pagesNeeded = Math.ceil(this.bitmap.length / NDFS_PAGE_SIZE);
      if (maxPages !== void 0 && maxPages < pagesNeeded) pagesNeeded = maxPages;
      const pages = [];
      for (let i = 0; i < pagesNeeded; i++) {
        const page = new Uint8Array(NDFS_PAGE_SIZE);
        const srcOffset = i * NDFS_PAGE_SIZE;
        const bytesToCopy = Math.min(NDFS_PAGE_SIZE, this.bitmap.length - srcOffset);
        if (bytesToCopy > 0) {
          page.set(this.bitmap.subarray(srcOffset, srcOffset + bytesToCopy));
        }
        pages.push(page);
      }
      return pages;
    }
  };

  // src/user-friend.ts
  var UserFriend = class _UserFriend {
    constructor(bits = 0) {
      this.bits = bits & 65535;
    }
    /** Create with explicit permissions. */
    static create(friendUserId, read = false, write = false, append = false, common = false, directory = false) {
      let bits = friendUserId & 255 | 1 << 15;
      if (read) bits |= 1 << 8;
      if (write) bits |= 1 << 9;
      if (append) bits |= 1 << 10;
      if (common) bits |= 1 << 11;
      if (directory) bits |= 1 << 12;
      return new _UserFriend(bits);
    }
    /** Parse from big-endian bytes. */
    static fromBytes(data, offset) {
      return new _UserFriend(readUint16BE(data, offset));
    }
    get entryUsed() {
      return (this.bits & 1 << 15) !== 0;
    }
    get directoryAccess() {
      return (this.bits & 1 << 12) !== 0;
    }
    get commonAccess() {
      return (this.bits & 1 << 11) !== 0;
    }
    get appendAccess() {
      return (this.bits & 1 << 10) !== 0;
    }
    get writeAccess() {
      return (this.bits & 1 << 9) !== 0;
    }
    get readAccess() {
      return (this.bits & 1 << 8) !== 0;
    }
    get friendUserIndex() {
      return this.bits & 255;
    }
    /** Set friend with permission bits. */
    setFriend(friendUserId, permissions) {
      this.bits = friendUserId & 255 | 1 << 15 | (permissions & 31) << 8;
    }
    /**
     * Parse a permission letters string into the 5-bit value used by setFriend:
     * R=read, W=write, A=append, C=common, D=directory. '-' and spaces are
     * ignored; null/empty yields 0. Throws on an unrecognised letter.
     */
    static parsePermissions(s) {
      if (!s) return 0;
      let bits = 0;
      const table = { R: 1, W: 2, A: 4, C: 8, D: 16 };
      for (const ch of s) {
        if (ch === "-" || ch === " ") continue;
        const up = ch.toUpperCase();
        if (!(up in table)) throw new Error(`Invalid permission letter: '${ch}'`);
        bits |= table[up];
      }
      return bits;
    }
    /** Clear this friend slot. */
    clear() {
      this.bits = 0;
    }
    /** Write to big-endian bytes. */
    toBytes(data, offset) {
      writeUint16BE(data, offset, this.bits);
    }
    getPermissionString() {
      if (!this.entryUsed) return "-----";
      return (this.readAccess ? "R" : "-") + (this.writeAccess ? "W" : "-") + (this.appendAccess ? "A" : "-") + (this.commonAccess ? "C" : "-") + (this.directoryAccess ? "D" : "-");
    }
    toString() {
      if (!this.entryUsed) return "[Empty]";
      return `Friend[${this.friendUserIndex}] ${this.getPermissionString()}`;
    }
  };

  // src/user-entry.ts
  var UserEntry = class _UserEntry {
    constructor() {
      /** Byte 0, the flags byte, kept whole. fromBytes only requires the
       * USER_ENTRY_FLAG bits (bit 7 "entry used" + bit 0 "user entry"), so a real
       * pack may carry other bits here that we do not model; toBytes writes this
       * back verbatim rather than re-hardcoding 0x81, which would destroy them on
       * every read/modify/write. A fresh entry must keep it set, or the next
       * fromBytes reads the slot as free. */
      this.uf = USER_ENTRY_FLAG;
      this.userIndex = 0;
      this.userName = "";
      this.password = 0;
      this.enterCount = 0;
      this.dateCreated = 0;
      this.lastDateEntered = 0;
      this.pagesReserved = 0;
      this.pagesUsed = 0;
      this.directoryIndex = 0;
      this.defaultFileAccess = 1279;
      /**
       * Byte 47 high nibble + 1: the maximum number of object blocks this user may
       * have (1..16). 256 files per block, so this times 256 is the user's
       * "MAXIMUM NUMBER OF FILES" as SINTRAN reports it.
       * A brand-new user area gets one block, which is what SINTRAN itself does.
       */
      this.maxObjectBlocks = 1;
      /**
       * Byte 47 low nibble + 1: the number of object blocks actually allocated so
       * far (1..maxObjectBlocks). SINTRAN allocates a further block on demand when
       * the current ones are full.
       */
      this.allocatedObjectBlocks = 1;
      /** Verbatim on-disk 64 bytes, used as the base when re-serializing so
       * unmodelled bytes (38-39, 42-47) survive. Null for freshly-built entries. */
      this.raw = null;
      this.friends = [];
      for (let i = 0; i < MAX_FRIENDS; i++) {
        this.friends.push(new UserFriend());
      }
    }
    /**
     * Parse a user entry from 64 bytes at offset.
     * Returns null if the entry is not a valid user (flag != 0x81).
     */
    static fromBytes(data, offset) {
      if (data.length < offset + ENTRY_SIZE) {
        throw new Error("Insufficient data for user entry");
      }
      if ((data[offset] & USER_ENTRY_FLAG) !== USER_ENTRY_FLAG) return null;
      const entry = new _UserEntry();
      entry.raw = data.slice(offset, offset + ENTRY_SIZE);
      entry.uf = data[offset];
      entry.enterCount = data[offset + 1];
      entry.userName = readNdfsName(data, offset + 2, NDFS_NAME_MAX);
      entry.password = readUint16BE(data, offset + 18);
      entry.dateCreated = readUint32BE(data, offset + 20);
      entry.lastDateEntered = readUint32BE(data, offset + 24);
      entry.pagesReserved = readUint32BE(data, offset + 28);
      entry.pagesUsed = readUint32BE(data, offset + 32);
      entry.directoryIndex = data[offset + 36];
      entry.userIndex = data[offset + 37];
      entry.defaultFileAccess = readUint16BE(data, offset + 40);
      const b47 = data[offset + 47];
      entry.maxObjectBlocks = (b47 >> 4) + 1;
      entry.allocatedObjectBlocks = (b47 & 15) + 1;
      for (let i = 0; i < MAX_FRIENDS; i++) {
        entry.friends[i] = UserFriend.fromBytes(data, offset + 48 + i * 2);
      }
      return entry;
    }
    /** Serialize to a 64-byte Uint8Array. */
    toBytes() {
      const buf = new Uint8Array(ENTRY_SIZE);
      if (this.raw && this.raw.length === ENTRY_SIZE) {
        buf.set(this.raw, 0);
      }
      buf[0] = this.uf & 255;
      buf[1] = this.enterCount & 255;
      writeNdfsName(buf, 2, this.userName, NDFS_NAME_MAX);
      writeUint16BE(buf, 18, this.password);
      writeUint32BE(buf, 20, this.dateCreated);
      writeUint32BE(buf, 24, this.lastDateEntered);
      writeUint32BE(buf, 28, this.pagesReserved);
      writeUint32BE(buf, 32, this.pagesUsed);
      buf[36] = this.directoryIndex;
      buf[37] = this.userIndex & 255;
      writeUint16BE(buf, 40, this.defaultFileAccess);
      const mx = Math.min(16, Math.max(1, this.maxObjectBlocks));
      const ac = Math.min(mx, Math.max(1, this.allocatedObjectBlocks));
      buf[47] = mx - 1 << 4 | ac - 1;
      for (let i = 0; i < MAX_FRIENDS; i++) {
        this.friends[i].toBytes(buf, 48 + i * 2);
      }
      return buf;
    }
    /** Check if user has exceeded quota. */
    isOverQuota() {
      return this.pagesUsed > this.pagesReserved;
    }
    /** Get remaining free pages in quota. */
    getFreePages() {
      return this.pagesReserved - this.pagesUsed;
    }
    /** Set user name (max 16 chars, uppercased). */
    setName(name) {
      if (!name || name.trim().length === 0) throw new Error("User name cannot be empty");
      this.userName = name.toUpperCase().trim().substring(0, NDFS_NAME_MAX);
    }
    /** Check if userId is in this user's friend list. */
    isFriend(userId) {
      for (let i = 0; i < this.friends.length; i++) {
        if (this.friends[i].entryUsed && this.friends[i].friendUserIndex === userId) return true;
      }
      return false;
    }
    /** Add a friend. Returns false if no empty slot. */
    addFriend(friendId, permissions) {
      for (let i = 0; i < this.friends.length; i++) {
        if (!this.friends[i].entryUsed) {
          this.friends[i].setFriend(friendId, permissions);
          return true;
        }
      }
      return false;
    }
    /** Remove a friend. Returns false if not found. */
    removeFriend(friendId) {
      for (let i = 0; i < this.friends.length; i++) {
        if (this.friends[i].entryUsed && this.friends[i].friendUserIndex === friendId) {
          this.friends[i].clear();
          return true;
        }
      }
      return false;
    }
    /** Get friend entry for a user. */
    getFriend(friendId) {
      for (let i = 0; i < this.friends.length; i++) {
        if (this.friends[i].entryUsed && this.friends[i].friendUserIndex === friendId) {
          return this.friends[i];
        }
      }
      return null;
    }
  };

  // src/user-file.ts
  var UserFile = class {
    constructor() {
      this.indexPointer = null;
      this.entries = /* @__PURE__ */ new Map();
      /**
       * User-file pages that could not be read on the last load. Greater than
       * zero means some users on this floppy have no name here.
       */
      this.unreadablePages = 0;
    }
    /** Get all user entries as an array. */
    getUsers() {
      const result = [];
      this.entries.forEach((v) => result.push(v));
      return result;
    }
    /** Get a user by index. */
    getUser(index) {
      return this.entries.get(index) ?? null;
    }
    /** Find a user by name (case-insensitive). */
    findUser(userName) {
      const upper = userName.toUpperCase();
      const iter = this.entries.values();
      let next = iter.next();
      while (!next.done) {
        if (next.value.userName.toUpperCase() === upper) return next.value;
        next = iter.next();
      }
      return null;
    }
    /** Add or update a user entry. */
    addUser(entry) {
      this.entries.set(entry.userIndex, entry);
    }
    /** Remove a user entry. */
    removeUser(index) {
      return this.entries.delete(index);
    }
    /** Update a user's quota. */
    updateUserQuota(userIndex, newReservedPages) {
      const user = this.entries.get(userIndex);
      if (!user) return false;
      user.pagesReserved = newReservedPages;
      return true;
    }
    /** Update a user's usage. */
    updateUserUsage(userIndex, pagesUsed) {
      const user = this.entries.get(userIndex);
      if (!user) return false;
      user.pagesUsed = pagesUsed;
      return true;
    }
    /** Get the next available user index. */
    getNextAvailableIndex() {
      for (let i = 0; i < MAX_USERS; i++) {
        if (!this.entries.has(i)) return i;
      }
      return -1;
    }
    /** Get total pages reserved across all users. */
    getTotalPagesReserved() {
      let total = 0;
      this.entries.forEach((u) => {
        total += u.pagesReserved;
      });
      return total;
    }
    /** Get total pages used across all users. */
    getTotalPagesUsed() {
      let total = 0;
      this.entries.forEach((u) => {
        total += u.pagesUsed;
      });
      return total;
    }
    /** Clear all entries. */
    clear() {
      this.entries.clear();
    }
    /**
     * Load user entries from index block and data pages.
     * indexPage: the 2048-byte index block (contains up to 8 block pointers).
     * readPage: callback to read a data page by block ID.
     */
    loadFromPages(indexPage, readPage) {
      this.entries.clear();
      this.unreadablePages = 0;
      for (let i = 0; i < MAX_USER_FILE_POINTERS; i++) {
        const ptr = BlockPointer.fromBytes(indexPage, i * 4);
        if (!ptr.isValid()) continue;
        let dataPage;
        try {
          dataPage = readPage(ptr.blockId);
        } catch {
          this.unreadablePages++;
          continue;
        }
        for (let j = 0; j < ENTRIES_PER_PAGE; j++) {
          const entryOffset = j * ENTRY_SIZE;
          const user = UserEntry.fromBytes(dataPage, entryOffset);
          if (user !== null) {
            this.entries.set(user.userIndex, user);
          }
        }
      }
    }
    /**
     * Serialize all user entries into page-aligned buffers.
     * Returns: { indexPage, dataPages: Map<pointerIndex, pageData> }
     */
    toPageBuffers() {
      const indexPage = new Uint8Array(NDFS_PAGE_SIZE);
      const dataPages = [];
      const pageMap = /* @__PURE__ */ new Map();
      this.entries.forEach((user) => {
        const pageIndex = Math.floor(user.userIndex / ENTRIES_PER_PAGE);
        if (!pageMap.has(pageIndex)) {
          pageMap.set(pageIndex, new Uint8Array(NDFS_PAGE_SIZE));
        }
        const page = pageMap.get(pageIndex);
        const slotInPage = user.userIndex % ENTRIES_PER_PAGE;
        const bytes = user.toBytes();
        page.set(bytes, slotInPage * ENTRY_SIZE);
      });
      for (let i = 0; i < MAX_USER_FILE_POINTERS; i++) {
        const page = pageMap.get(i);
        if (page) {
          dataPages.push(page);
        } else {
          dataPages.push(new Uint8Array(NDFS_PAGE_SIZE));
        }
      }
      return { indexPage, dataPages };
    }
    /**
     * Serialize the single user-file data page `pageIndex`, zero-filled.
     * Zero-fill clears the slot of any removed user.
     */
    toDataPage(pageIndex) {
      const page = new Uint8Array(NDFS_PAGE_SIZE);
      this.entries.forEach((user) => {
        if (Math.floor(user.userIndex / ENTRIES_PER_PAGE) === pageIndex) {
          const slotInPage = user.userIndex % ENTRIES_PER_PAGE;
          page.set(user.toBytes(), slotInPage * ENTRY_SIZE);
        }
      });
      return page;
    }
  };

  // src/errors.ts
  var NdfsError = class extends Error {
  };
  var ObjectBlockLimitError = class extends NdfsError {
    constructor(userName, maxObjectBlocks, allocatedObjectBlocks, isHardLimit) {
      super(
        buildMessage(userName, maxObjectBlocks, allocatedObjectBlocks, isHardLimit)
      );
      this.name = "ObjectBlockLimitError";
      this.userName = userName;
      this.maxObjectBlocks = maxObjectBlocks;
      this.allocatedObjectBlocks = allocatedObjectBlocks;
      this.isHardLimit = isHardLimit;
    }
  };
  var ObjectBlockCollisionError = class extends NdfsError {
    constructor(userName, block, collidingUserIndex) {
      super(
        `Cannot give user ${userName} object block ${block}: those pages already belong to user index ${collidingUserIndex}. A user's second object block and a high user's first block occupy the same place. See docs/NDFS-OBJECT-BLOCKS-SPEC.md.`
      );
      this.name = "ObjectBlockCollisionError";
      this.userName = userName;
      this.block = block;
      this.collidingUserIndex = collidingUserIndex;
    }
  };
  function buildMessage(userName, maxObjectBlocks, allocatedObjectBlocks, isHardLimit) {
    const maxFiles = maxObjectBlocks * FILES_PER_OBJECT_BLOCK;
    if (isHardLimit) {
      return `User ${userName} has reached the SINTRAN maximum of ${maxFiles} files (${maxObjectBlocks} object blocks). This is a hard limit: no further object blocks can be granted. Delete files or use another user area.`;
    }
    return `User ${userName} is full at ${maxFiles} files (${allocatedObjectBlocks} of ${maxObjectBlocks} object blocks allocated, ${maxObjectBlocks} allowed). Grant more with giveObjectBlocks('${userName}', n) here, or @GIVE-OBJECT-BLOCKS ${userName},n on the machine. The ceiling is ${MAX_OBJECT_BLOCKS} blocks = ${MAX_OBJECT_BLOCKS * FILES_PER_OBJECT_BLOCK} files.`;
  }

  // src/object-entry.ts
  var FT_TERMINAL = 1 << 0;
  var FT_PERIPHERAL = 1 << 1;
  var FT_SPOOLING = 1 << 2;
  var FT_INDEXED = 1 << 3;
  var FT_CONTIGUOUS = 1 << 4;
  var FT_ALLOCATED = 1 << 5;
  var FT_MAGTAPE = 1 << 6;
  var FT_LIBRARY = 1 << 7;
  var ACCESS_DEFAULT = 1023;
  var ACCESS_PUBLIC_READ = 2047;
  var ObjectEntry = class _ObjectEntry {
    constructor() {
      this.header = OBJECT_ENTRY_IN_USE;
      this.headerWord = OBJECT_ENTRY_IN_USE << 8;
      this.objectIndex = 0;
      /**
       * The file number SINTRAN reports ("FILE n") - per user, and stable for the
       * life of the file. NOT the same as {@link objectIndex}.
       *
       * `objectIndex` is the raw PHYSICAL position in the object file
       * (`page*32 + slotInPage`) and is the write-back key. The two coincide only
       * inside a user's FIRST object block: a user may own up to 16 blocks of 256
       * files, and block `n` sits at object-file pages `n*512 + user*8`, so past
       * the first block the physical position encodes both block and slot.
       *
       * Worked example from a verified pack: `F0500` is `FILE 307` owned by user 8
       * and sits at physical position 18483. The old model reads that as file
       * `18483 & 0xFF` = 51 owned by `18483 >> 8` = 72 - a user that does not
       * exist. Both wrong; only {@link computeFileNumber} gives 307.
       *
       * Doc: NDInsight SINTRAN/XMSG/DOC/NDFS-OBJECT-BLOCKS-DECODED-2026-08-01.md
       */
      this.fileNumber = 0;
      this.objectName = "";
      this.type = "DATA";
      this.userName = "";
      this.userIndex = 0;
      this.fileType = 0;
      // 0=DATA, 1=PROG, 2=SYMB, 3=TEXT
      this.pagesInFile = 0;
      this.bytesInFile = 0;
      this.filePointer = null;
      this.accessBits = 0;
      this.nextVersion = 0;
      this.prevVersion = 0;
      this.fileTypeFlags = 0;
      this.deviceNumber = 0;
      this.diskObjectIndex = 0;
      this.currentOpenCount = 0;
      this.totalOpenCount = 0;
      this.dateCreated = 0;
      this.lastDateRead = 0;
      this.lastDateWritten = 0;
      /** Verbatim on-disk 64 bytes, used as the base when re-serializing so
       * unmodelled bytes survive. Null for freshly-built entries. */
      this.raw = null;
    }
    /** Full name in "NAME:TYPE" format. */
    get fullName() {
      return this.type ? `${this.objectName}:${this.type}` : this.objectName;
    }
    /** File type as text string. */
    get fileTypeAsText() {
      switch (this.fileType) {
        case 0:
          return "DATA";
        case 1:
          return "PROG";
        case 2:
          return "SYMB";
        case 3:
          return "TEXT";
        default:
          return `TYPE${this.fileType}`;
      }
    }
    /**
     * Parse an object entry from 64 bytes at offset.
     * Returns null if the entry is not in use (bit 7 of byte 0 not set).
     */
    static fromBytes(data, offset) {
      if (data.length < offset + ENTRY_SIZE) {
        throw new Error("Insufficient data for object entry");
      }
      if ((data[offset] & OBJECT_ENTRY_IN_USE) === 0) return null;
      const entry = new _ObjectEntry();
      entry.raw = data.slice(offset, offset + ENTRY_SIZE);
      entry.header = data[offset];
      entry.headerWord = readUint16BE(data, offset + 0);
      entry.objectName = readNdfsName(data, offset + 2, NDFS_NAME_MAX);
      entry.type = readNdfsName(data, offset + 18, NDFS_TYPE_MAX);
      entry.nextVersion = readUint16BE(data, offset + 22);
      entry.prevVersion = readUint16BE(data, offset + 24);
      entry.accessBits = readUint16BE(data, offset + 26);
      entry.fileTypeFlags = readUint16BE(data, offset + 28);
      entry.deviceNumber = readUint16BE(data, offset + 30);
      entry.fileType = data[offset + 32];
      entry.userIndex = data[offset + 34];
      entry.diskObjectIndex = readUint16BE(data, offset + 34);
      entry.currentOpenCount = readUint16BE(data, offset + 36);
      entry.totalOpenCount = readUint16BE(data, offset + 38);
      entry.dateCreated = readUint32BE(data, offset + 40);
      entry.lastDateRead = readUint32BE(data, offset + 44);
      entry.lastDateWritten = readUint32BE(data, offset + 48);
      entry.pagesInFile = readUint32BE(data, offset + 52);
      entry.bytesInFile = readUint32BE(data, offset + 56) + 1 >>> 0;
      entry.filePointer = BlockPointer.fromBytes(data, offset + 60);
      return entry;
    }
    /** Serialize to a 64-byte region in a buffer. */
    toBytes(buffer, offset) {
      if (buffer.length < offset + ENTRY_SIZE) {
        throw new Error("Insufficient buffer for object entry");
      }
      if (this.raw && this.raw.length === ENTRY_SIZE) {
        buffer.set(this.raw, offset);
      } else {
        buffer.fill(0, offset, offset + ENTRY_SIZE);
      }
      if (!this.raw || this.raw.length !== ENTRY_SIZE) {
        buffer[offset] = OBJECT_ENTRY_IN_USE;
      }
      writeNdfsName(buffer, offset + 2, this.objectName, NDFS_NAME_MAX);
      writeNdfsName(buffer, offset + 18, this.type, NDFS_TYPE_MAX);
      writeUint16BE(buffer, offset + 22, this.nextVersion);
      writeUint16BE(buffer, offset + 24, this.prevVersion);
      writeUint16BE(buffer, offset + 26, this.accessBits);
      writeUint16BE(buffer, offset + 28, this.fileTypeFlags);
      writeUint16BE(buffer, offset + 30, this.deviceNumber);
      buffer[offset + 32] = this.fileType & 255;
      buffer[offset + 34] = this.userIndex & 255;
      buffer[offset + 35] = this.diskObjectIndex & 255;
      writeUint16BE(buffer, offset + 36, this.currentOpenCount);
      writeUint16BE(buffer, offset + 38, this.totalOpenCount);
      writeUint32BE(buffer, offset + 40, this.dateCreated);
      writeUint32BE(buffer, offset + 44, this.lastDateRead);
      writeUint32BE(buffer, offset + 48, this.lastDateWritten);
      writeUint32BE(buffer, offset + 52, this.pagesInFile);
      const bytesMinusOne = this.bytesInFile > 0 ? this.bytesInFile - 1 : 0;
      writeUint32BE(buffer, offset + 56, bytesMinusOne);
      if (this.filePointer) {
        this.filePointer.toBytes(buffer, offset + 60);
      }
    }
  };
  function computeFileNumber(objectIndex, userIndex) {
    const entriesPerPage = 32;
    const pagesPerObjectBlock = 8;
    const pagesPerIndexBlock = 512;
    const filesPerObjectBlock = pagesPerObjectBlock * entriesPerPage;
    const page = Math.floor(objectIndex / entriesPerPage);
    const slotInPage = objectIndex % entriesPerPage;
    const block = Math.floor(page / pagesPerIndexBlock);
    const pageWithinBlockRow = page % pagesPerIndexBlock;
    const firstPageOfUser = userIndex * pagesPerObjectBlock;
    const offsetPages = pageWithinBlockRow - firstPageOfUser;
    if (offsetPages < 0 || offsetPages >= pagesPerObjectBlock) {
      return -1;
    }
    const slot = offsetPages * entriesPerPage + slotInPage;
    return block * filesPerObjectBlock + slot;
  }

  // src/object-file.ts
  var ObjectFile = class _ObjectFile {
    constructor() {
      this.indexPointer = null;
      this.entries = /* @__PURE__ */ new Map();
      this.nextIndex = 0;
      /**
       * Object-file pages that could not be read on the last load.
       *
       * Greater than zero means the listing is what survived on a damaged floppy,
       * not the whole file list - each lost page took up to 32 entries with it.
       */
      this.unreadablePages = 0;
    }
    /** Get all object entries. */
    getObjects() {
      const result = [];
      this.entries.forEach((v) => result.push(v));
      return result;
    }
    /** Get an object entry by index. */
    getObject(index) {
      return this.entries.get(index) ?? null;
    }
    /**
     * Uppercase a file type and drop the padding SINTRAN leaves on it - a type
     * read off a pack can carry a trailing apostrophe and spaces.
     */
    static normalizeType(fileType) {
      return (fileType ?? "").toUpperCase().trim().replace(/'+$/, "").trim();
    }
    /**
     * Find an object by name and user, and by type when one is given.
     *
     * A SINTRAN file is identified by NAME:TYPE, and two files may share a name
     * while differing only in type - a real pack carries both
     * (TCP-IP)TCP-IP-LO-D02:MODE and :LIST, and (TCP-IP)SKP-C00 exists as
     * :DEFS, :IMPT and :INTL at once.
     *
     * Matching on the name alone made writeFile treat those as one file:
     * writing AAA:MODE after AAA:LIST overwrote the LIST entry's data while
     * leaving its type as LIST, so the MODE file vanished and the LIST file
     * silently held the wrong bytes. Measured 2026-08-19 while installing the
     * COSMOS TCP/IP kit - TCP-IP-LO-D02:MODE and TCP-START-D02:MODE were both
     * lost that way.
     *
     * Omitting fileType keeps the old name-only behaviour, for callers that
     * genuinely do not know the type.
     */
    findObject(objectName, userName, fileType) {
      const nameUpper = objectName.toUpperCase();
      const userUpper = userName.toUpperCase();
      const typeUpper = fileType ? _ObjectFile.normalizeType(fileType) : null;
      const iter = this.entries.values();
      let next = iter.next();
      while (!next.done) {
        const entry = next.value;
        if (entry.objectName.toUpperCase() === nameUpper && entry.userName.toUpperCase() === userUpper && (typeUpper === null || _ObjectFile.normalizeType(entry.type) === typeUpper)) {
          return entry;
        }
        next = iter.next();
      }
      return null;
    }
    /** Add or update an object entry. */
    addObject(entry) {
      this.entries.set(entry.objectIndex, entry);
      if (entry.objectIndex >= this.nextIndex) {
        this.nextIndex = entry.objectIndex + 1;
      }
    }
    /** Remove an object entry. */
    removeObject(index) {
      return this.entries.delete(index);
    }
    /** Get objects belonging to a user (by name or index). */
    getUserObjects(userNameOrIndex) {
      const result = [];
      this.entries.forEach((entry) => {
        if (typeof userNameOrIndex === "string") {
          if (entry.userName.toUpperCase() === userNameOrIndex.toUpperCase()) {
            result.push(entry);
          }
        } else {
          if (entry.userIndex === userNameOrIndex) result.push(entry);
        }
      });
      return result;
    }
    /** Get next available object index. */
    getNextAvailableIndex() {
      for (let i = 0; i < this.nextIndex + 1; i++) {
        if (!this.entries.has(i)) return i;
      }
      return this.nextIndex;
    }
    /**
     * Physical object-file position of a slot inside one of a user's object blocks.
     *
     * Object block `block` for user `userIndex` occupies pages
     * `block*512 + user*8 .. +7`, and each page holds 32 entries, so:
     *
     * ```
     * page     = block*512 + user*8 + slotInBlock/32
     * physical = page*32 + slotInBlock%32
     * ```
     *
     * `slotInBlock` is 0..255. The value returned is what goes in
     * {@link ObjectEntry.objectIndex}; the user-VISIBLE number is
     * `block*256 + slotInBlock` (see {@link computeFileNumber}). The two coincide
     * only inside a user's FIRST block, which is why the old flat `user<<8` model
     * looked correct for years.
     */
    static physicalSlot(userIndex, block, slotInBlock) {
      return _ObjectFile.physicalSlotInGroup(
        userIndex,
        Math.floor(userIndex / USERS_PER_INDEX_BLOCK) + block,
        slotInBlock
      );
    }
    /**
     * Physical position of a slot in a given index-block group.
     *
     * A user always occupies slot `user % 64` of a group, eight pages wide. The HOME group
     * is `user / 64`, and that pairing reduces to the flat `page = user*8` for block 0.
     */
    static physicalSlotInGroup(userIndex, group, slotInBlock) {
      const page = group * PAGES_PER_INDEX_BLOCK + userIndex % USERS_PER_INDEX_BLOCK * PAGES_PER_OBJECT_BLOCK + Math.floor(slotInBlock / ENTRIES_PER_PAGE);
      return page * ENTRIES_PER_PAGE + slotInBlock % ENTRIES_PER_PAGE;
    }
    /**
     * Find the next free object slot for a user, across ALL their object blocks.
     *
     * A user area holds 256 files per object block, one by default and up to
     * `maxObjectBlocks` (16 max, 4096 files) once the operator has run
     * `@GIVE-OBJECT-BLOCKS`. Blocks are allocated on demand, so this searches every
     * block already allocated and, if they are all full, returns the first slot of
     * the NEXT block while one is still permitted.
     *
     * The caller must raise the user's allocated count when the returned slot falls
     * in a block beyond the current one, and must make the page exist. See
     * `NdfsFileSystem.allocateUserObjectSlot`.
     *
     * Defaults of 1/1 reproduce the historical single-block behaviour, so callers
     * that have not been taught about object blocks keep working unchanged.
     *
     * **Block 1 and above overlap the high-user region.** An index block holds 512
     * pages = 64 users at 8 pages each, so index-block group `g` is where this
     * library places users `g*64 .. g*64+63`. SINTRAN instead puts user U's block
     * `n` in group `n` at the same offset - so a second block for user U lands
     * exactly where user `64+U`'s FIRST block would go. This function only computes
     * placement; the caller must refuse to grow into block `n` when user
     * `n*64 + userIndex` exists.
     *
     * @returns The physical slot, or -1 when every permitted block is full - which
     * now genuinely means the user is at their SINTRAN limit rather than merely
     * past 256 files.
     */
    /**
     * Find the next free object slot for a user, across all their object blocks.
     *
     * A user's blocks all sit at slot `user % 64` of an index-block group; the HOME group
     * `user / 64` holds block 0, and overflow blocks take the same slot in a HIGHER group.
     *
     * **SINTRAN skips a group whose slot is already spoken for**, and relocates the block if
     * that group's home owner later needs it (measured live 2026-08-02). This library instead
     * never places a block in another user's home, so it produces no layout needing
     * relocation - `groupAvailable` is how the file-system layer supplies that check.
     *
     * @returns The physical slot, or -1 when every permitted block is full.
     */
    findFreeUserSlot(userIndex, maxObjectBlocks = 1, allocatedObjectBlocks = 1, groupAvailable) {
      const maxBlocks = Math.max(1, Math.min(MAX_OBJECT_BLOCKS, maxObjectBlocks));
      const allocated = Math.max(1, Math.min(maxBlocks, allocatedObjectBlocks));
      const home = Math.floor(userIndex / USERS_PER_INDEX_BLOCK);
      const occupied = new Set(this.groupsUsedBy(userIndex));
      occupied.add(home);
      for (const group of Array.from(occupied).sort((a, b) => a - b)) {
        for (let slot = 0; slot < FILES_PER_OBJECT_BLOCK; slot++) {
          const physical = _ObjectFile.physicalSlotInGroup(userIndex, group, slot);
          if (!this.entries.has(physical)) return physical;
        }
      }
      if (allocated >= maxBlocks) return -1;
      for (let group = home; group < MAX_OBJECT_FILE_POINTERS; group++) {
        if (occupied.has(group)) continue;
        if (groupAvailable && !groupAvailable(group)) continue;
        const first = _ObjectFile.physicalSlotInGroup(userIndex, group, 0);
        if (!this.entries.has(first)) return first;
      }
      return -1;
    }
    /** The index-block groups this user has entries in, ascending. */
    groupsUsedBy(userIndex) {
      const groups = /* @__PURE__ */ new Set();
      this.entries.forEach((e) => {
        if (e.userIndex !== userIndex) return;
        groups.add(Math.floor(e.objectIndex / ENTRIES_PER_PAGE / PAGES_PER_INDEX_BLOCK));
      });
      return Array.from(groups).sort((a, b) => a - b);
    }
    /**
     * Assign each entry the number SINTRAN reports - the 307 in "FILE 307".
     *
     * The number is `logicalBlock * 256 + slotInBlock`, where **logicalBlock is the ORDINAL
     * RANK of the entry's index-block group among the groups that user occupies**, ascending
     * - NOT the physical group number.
     *
     * That only shows up once an overflow block has been relocated, and SINTRAN relocates
     * them freely. Measured live 2026-08-02: user 8 with 300 files held block 0 in group 0
     * and its overflow in group 2; creating files for user 136 (home = group 2, slot 8) moved
     * user 8's overflow to group 3, and user 200 then moved it to group 4. All 300 files
     * survived and SINTRAN reported them throughout as FILE 0..299.
     *
     * The old `block = page / 512` gave that user 0..255 then 1024..1067 where SINTRAN says
     * 256..299. It looked right on the earlier BIGMAN pack only because nothing had displaced
     * that pack's overflow block, so rank equalled group number.
     */
    assignFileNumbers() {
      const byUser = /* @__PURE__ */ new Map();
      this.entries.forEach((e) => {
        const list = byUser.get(e.userIndex);
        if (list) list.push(e);
        else byUser.set(e.userIndex, [e]);
      });
      byUser.forEach((entries, userIndex) => {
        const groups = Array.from(
          new Set(
            entries.map(
              (e) => Math.floor(e.objectIndex / ENTRIES_PER_PAGE / PAGES_PER_INDEX_BLOCK)
            )
          )
        ).sort((a, b) => a - b);
        const rank = /* @__PURE__ */ new Map();
        groups.forEach((g, i) => rank.set(g, i));
        for (const e of entries) {
          const page = Math.floor(e.objectIndex / ENTRIES_PER_PAGE);
          const group = Math.floor(page / PAGES_PER_INDEX_BLOCK);
          const slotBase = userIndex % USERS_PER_INDEX_BLOCK * PAGES_PER_OBJECT_BLOCK;
          const offsetPages = page % PAGES_PER_INDEX_BLOCK - slotBase;
          if (offsetPages < 0 || offsetPages >= PAGES_PER_OBJECT_BLOCK) {
            e.fileNumber = -1;
            continue;
          }
          const slot = offsetPages * ENTRIES_PER_PAGE + e.objectIndex % ENTRIES_PER_PAGE;
          e.fileNumber = (rank.get(group) ?? 0) * FILES_PER_OBJECT_BLOCK + slot;
        }
      });
    }
    /** Get total pages used by all objects. */
    getTotalPagesUsed() {
      let total = 0;
      this.entries.forEach((e) => {
        total += e.pagesInFile;
      });
      return total;
    }
    /** Clear all entries. */
    clear() {
      this.entries.clear();
      this.nextIndex = 0;
    }
    /**
     * Load entries from an indexed or sub-indexed structure.
     * pointer: the object file's block pointer (from master block).
     * readPage: callback to read a page by block ID.
     */
    loadFromPages(pointer, readPage) {
      this.entries.clear();
      this.unreadablePages = 0;
      this.indexPointer = pointer;
      let globalObjectIndex = 0;
      if (pointer.type === 1 /* Indexed */) {
        const indexPage = readPage(pointer.blockId);
        this.loadObjectsFromIndexBlock(indexPage, readPage, globalObjectIndex);
        this.assignFileNumbers();
        return;
      } else if (pointer.type === 2 /* SubIndexed */) {
        const subIndexPage = readPage(pointer.blockId);
        for (let i = 0; i < MAX_OBJECT_FILE_POINTERS; i++) {
          const indexPtr = BlockPointer.fromBytes(subIndexPage, i * 4);
          globalObjectIndex = i * MAX_OBJECT_FILE_POINTERS * ENTRIES_PER_PAGE;
          if (!indexPtr.isValid()) continue;
          let indexPage;
          try {
            indexPage = readPage(indexPtr.blockId);
          } catch {
            this.unreadablePages++;
            continue;
          }
          globalObjectIndex = this.loadObjectsFromIndexBlock(
            indexPage,
            readPage,
            globalObjectIndex
          );
        }
      }
      this.assignFileNumbers();
    }
    loadObjectsFromIndexBlock(indexPage, readPage, startIndex) {
      let objectIndex = startIndex;
      for (let i = 0; i < MAX_OBJECT_FILE_POINTERS; i++) {
        const ptr = BlockPointer.fromBytes(indexPage, i * 4);
        if (!ptr.isValid()) {
          objectIndex += ENTRIES_PER_PAGE;
          continue;
        }
        let dataPage;
        try {
          dataPage = readPage(ptr.blockId);
        } catch {
          this.unreadablePages++;
          objectIndex += ENTRIES_PER_PAGE;
          continue;
        }
        for (let j = 0; j < ENTRIES_PER_PAGE; j++) {
          const entry = ObjectEntry.fromBytes(dataPage, j * ENTRY_SIZE);
          if (entry !== null) {
            entry.objectIndex = objectIndex + j;
            entry.fileNumber = computeFileNumber(entry.objectIndex, entry.userIndex);
            this.entries.set(entry.objectIndex, entry);
            if (entry.objectIndex >= this.nextIndex) {
              this.nextIndex = entry.objectIndex + 1;
            }
          }
        }
        objectIndex += ENTRIES_PER_PAGE;
      }
      return objectIndex;
    }
    /**
     * Serialize all object entries into page-aligned buffers.
     * Returns the data pages that contain entries.
     */
    toDataPages() {
      const pageMap = /* @__PURE__ */ new Map();
      this.entries.forEach((entry) => {
        const pageIndex = Math.floor(entry.objectIndex / ENTRIES_PER_PAGE);
        if (!pageMap.has(pageIndex)) {
          pageMap.set(pageIndex, new Uint8Array(NDFS_PAGE_SIZE));
        }
        const page = pageMap.get(pageIndex);
        const slotInPage = entry.objectIndex % ENTRIES_PER_PAGE;
        entry.toBytes(page, slotInPage * ENTRY_SIZE);
      });
      return pageMap;
    }
    /**
     * Serialize the single object-file data page `pageIndex`, zero-filled.
     * Zero-fill clears any slot freed by a deletion so a removed file does not
     * reappear when the image is reloaded.
     */
    toDataPage(pageIndex) {
      const page = new Uint8Array(NDFS_PAGE_SIZE);
      this.entries.forEach((entry) => {
        if (Math.floor(entry.objectIndex / ENTRIES_PER_PAGE) === pageIndex) {
          const slotInPage = entry.objectIndex % ENTRIES_PER_PAGE;
          entry.toBytes(page, slotInPage * ENTRY_SIZE);
        }
      });
      return page;
    }
  };

  // src/access-permissions.ts
  var PERM_READ = 0;
  var PERM_WRITE = 1;
  var PERM_APPEND = 2;
  var PERM_EXECUTE = 3;
  var PERM_DELETE = 4;
  var AccessPermissions = class _AccessPermissions {
    constructor(accessBits = 0) {
      this.bits = accessBits & 32767;
    }
    /** Create from separate tier values. */
    static fromTiers(ownPerms, friendPerms, publicPerms) {
      const bits = (publicPerms & 31) << 10 | (friendPerms & 31) << 5 | ownPerms & 31;
      return new _AccessPermissions(bits);
    }
    /** Default permissions: owner full, friends RW, public R. */
    static default() {
      return new _AccessPermissions(1279);
    }
    /** Owner-only full access. */
    static ownerOnly() {
      return _AccessPermissions.fromTiers(31, 0, 0);
    }
    /** Get raw bits. */
    get rawBits() {
      return this.bits;
    }
    /** Get permission bits for a specific tier. */
    getTierBits(tier) {
      switch (tier) {
        case 0 /* Own */:
          return this.bits & 31;
        case 1 /* Friend */:
          return this.bits >>> 5 & 31;
        case 2 /* Public */:
          return this.bits >>> 10 & 31;
      }
    }
    /** Check a specific permission for a tier. */
    hasPermission(tier, permBit) {
      return (this.getTierBits(tier) & 1 << permBit) !== 0;
    }
    canRead(tier) {
      return this.hasPermission(tier, PERM_READ);
    }
    canWrite(tier) {
      return this.hasPermission(tier, PERM_WRITE);
    }
    canAppend(tier) {
      return this.hasPermission(tier, PERM_APPEND);
    }
    canExecute(tier) {
      return this.hasPermission(tier, PERM_EXECUTE);
    }
    canDelete(tier) {
      return this.hasPermission(tier, PERM_DELETE);
    }
    /** Set a specific permission for a tier. */
    setPermission(tier, permBit, value) {
      const shift = tier === 0 /* Own */ ? 0 : tier === 1 /* Friend */ ? 5 : 10;
      const mask = 1 << shift + permBit;
      if (value) {
        this.bits |= mask;
      } else {
        this.bits &= ~mask;
      }
    }
    /** Get permission string for a tier (e.g., "DXAWR"). */
    getPermissionString(tier) {
      const t = this.getTierBits(tier);
      return ((t & 1 << PERM_DELETE) !== 0 ? "D" : "-") + ((t & 1 << PERM_EXECUTE) !== 0 ? "X" : "-") + ((t & 1 << PERM_APPEND) !== 0 ? "A" : "-") + ((t & 1 << PERM_WRITE) !== 0 ? "W" : "-") + ((t & 1 << PERM_READ) !== 0 ? "R" : "-");
    }
    toString() {
      return `Own:${this.getPermissionString(0 /* Own */)} Friend:${this.getPermissionString(1 /* Friend */)} Public:${this.getPermissionString(2 /* Public */)}`;
    }
  };

  // src/access-control.ts
  function getAccessLevel(file, user, owner) {
    if (user.userIndex === owner.userIndex) return 0 /* Own */;
    if (owner.isFriend(user.userIndex)) return 1 /* Friend */;
    return 2 /* Public */;
  }
  function getFriendPermissions(user, owner) {
    return owner.getFriend(user.userIndex);
  }
  function operationToPermBit(operation) {
    switch (operation) {
      case 0 /* Read */:
        return PERM_READ;
      case 1 /* Write */:
        return PERM_WRITE;
      case 2 /* Append */:
        return PERM_APPEND;
      case 3 /* Execute */:
        return PERM_EXECUTE;
      case 4 /* Delete */:
        return PERM_DELETE;
      case 5 /* List */:
        return PERM_READ;
    }
  }
  function checkAccess(file, user, owner, operation) {
    const accessLevel = getAccessLevel(file, user, owner);
    if (accessLevel === 0 /* Own */) {
      const perms2 = new AccessPermissions(file.accessBits);
      return perms2.hasPermission(0 /* Own */, operationToPermBit(operation));
    }
    if (accessLevel === 1 /* Friend */) {
      const friendEntry = getFriendPermissions(user, owner);
      if (friendEntry && friendEntry.entryUsed) {
        switch (operation) {
          case 0 /* Read */:
            return friendEntry.readAccess;
          case 1 /* Write */:
          case 4 /* Delete */:
            return friendEntry.writeAccess;
          case 2 /* Append */:
            return friendEntry.appendAccess;
          case 3 /* Execute */:
            return friendEntry.commonAccess;
          case 5 /* List */:
            return friendEntry.directoryAccess;
        }
      }
      const perms2 = new AccessPermissions(file.accessBits);
      return perms2.hasPermission(1 /* Friend */, operationToPermBit(operation));
    }
    const perms = new AccessPermissions(file.accessBits);
    return perms.hasPermission(2 /* Public */, operationToPermBit(operation));
  }

  // src/boot-blobs.ts
  var B64 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
  function decode(b64) {
    const clean = b64.replace(/=+$/, "");
    const out = new Uint8Array(Math.floor(clean.length * 3 / 4));
    let acc = 0;
    let bits = 0;
    let o = 0;
    for (let i = 0; i < clean.length; i++) {
      acc = acc << 6 | B64.indexOf(clean[i]);
      bits += 6;
      if (bits >= 8) {
        bits -= 8;
        out[o++] = acc >> bits & 255;
      }
    }
    return out;
  }
  var B64_SMD = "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";
  var B64_WINCHESTER = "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+Db4vhHj8QRR/fYj0Q0o8SHSzGKE5QAA8f8J2PEAUf32I9ENSCj24tENWCa1APEA0Q3xENEN9i0A79EN+j2oA0DrqPz6vagDcBiyAsxi8/zMQUgU6AvoCttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttts=";
  var B64_SCSI = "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";
  var B64_FLOPPY360 = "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";
  var B64_FLOPPY616 = "ADAALwAyAA0ACgAyACEAAAAAAAAAQAADAKAABwBbAOsAcgCxABwA8QAQAOsAcwBIAC8A6wB1APMA/ABIACgA3QAIAOsAdwBIACoA6wBzAOsAcgD6ABUAqAD+APoAJQDSAD8AQAAeALUA9QBYACIA6wBwALUA/wBIABwAzABrAFgAGADrAHAADQAAALUA/gCqABoAzABFAOsAdQDxADoA6wB3AEgAFgDrAHMA6wByAPoAFQCoAP4A+gClAKgAAwAAABAAqAD0AFgABgBOAAYADgAGALUA/gCqAAgAAAABAPwAoAAIAAAAAwCwAMAAAQAQAAAA/wBgAAIA6wABAAAADwAAAAAAAAAAAAAABAAAAIAAAAAEAAAAKAB+AABAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEBAQEABSABcA6AAYQPmAGYD5QBsBIIAbwSWAABMSVNULUZJTEUnTE9BRC1GSUxFJ1BMQUNFLUZJTEUnAE9QQ09NJ0hFTFAnACQqJwAkVE9PIExPTkcgTElORSQnQ09NTUFORCQnACRJTExFR0FMIENIQVIkJwAkRklMRSBOQU1FOiAnACRFTVBUWSBGSUxFJCcAJE5PIEJJVCBGSUxFJCckV1JPTkcgV09SRENPVU5UJCckQU1CSUdVT1VTICcAAA97D1sAAAAAAAAAAAAAAAAAAAdbC1sAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAkJwUlBrgEqANmA0kGrgTFBoYDfwVrBqwAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAdbC1sAAAHQAh8B7AKgAOsA9AD9JFRSQU5TRkVSIEVSUk9SJCcAJENIRUNLU1VNIEVSUk9SJCcAJFBMQUNFRCQnADAk63IIJfoVqBsQIwAmGCYAIkgcCCHMTQgd8QDrdcxV9Rjrd0gi63PrcvqdqP4IEPolqAhYDTgJSBPNZM1iSAbNYlgGOALMYgAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAwAwSBhKzGUISety+hWoLfEw63NIOOt1AADrcghA+iWoKwA+SECzUQA/SC7rc+ty+hWo/rgr9YCzH/H/CDRIJetz63L6Faj+uCH1wLMV8SDrc+tw2whoKLIDACWoDUgkCCTxIOtzqDE4FVgXzWJYF0gVzWzNYut0eBLMaVALSAtYDKoMwAFAAAgg63IICHAJzGIAAAAAAAAAAAAAAAAAAADwAAAAAAAAAAC48PWAs+Sox7js9cCz4Fjw9/8Y7kDwtgKoA7gjqNRI53AvYOnMafEA8gjDsM1OEOUI5mjmsg2wA83tqAL4vd0I63VIH+tz63L6Faj+qNpI1d0I63dIF+tz63L6Faj+qNXxIOtzSMPMb2AOzG7rcAwA9wHAN6j8AL/xIOtzzGIP/yAAEAAEAAAAAADMacxlCP0Y+8xHzE7EgPcB8ifANagDWPOq8/IkwDWoBPENu7jxCru4qPG7t6oBAzsAAAAAAAAAABD9SadgQQj7UPr2A0g+wbD2/8Gw+h2oAqj9UPHBsHA2CO9Q7fYDSDHBsPYDwbD6HagCqP1I5fIbxDWqKfIgxjWoB/IKxDWoBPINwDWrn1DX9gXBsPJhwjWoBfJ6wi6oAvXgUMzMYgjJEMlJp2ANCMdQxvYGwbD6HagCqP32/0i9wbBQvMxi6ABIBAB/AzsAAAAAAAAAAMxlCP5JrFBNwDWoHkmtswNBrqgGQa9Zr0+1Ca5Br8xNCO3x+wjsSa7dAvMEUbP63qgD3X/zAsxpSbS7tqgKqP4BrEjczGlZrFG0xIBBrKrYQNao6qghSarN7QmqAatJqAjMuM/dCMxpuMzLDQrGYasJq0DDQaqo9rjE3QjMabjByw1Rq8A1qApJsbIESb27t9IASanMakm7qAJJvLu3u7oIAAAAAAAAAAAAAADrcvqdqP7rcAj5SFb64PEF63NI9MxizGO49N0IzG648XBMyzWpAPH4COvRBdAF0A36YNEH8RDrc0g/+uDxBetzuOD4PfIwwjWoBPI3xi6oAqj4zEGoCbjV+D3yMMI1qAPyN8IuqAb10HAp3Q3bg6j08iHENagH8g3ANagDzE8YvajguMoIubjIze0IucxHzEG4w8wpDrH3AUCyqPu4vcQNqAfMbvEQ63NAq6jA0kq4qbIC0kuqoggFAP8AB0h9zGvxANEG8/DQQ/UItf7RB+tyUHSwAlBzEbYBs7AJzEHyIru20n+o/HBr3QgJs1hpTA2zA0hnqme7pFmK90BSZMxxUmPGMagITADIDwwA9wHNAcgPqPjX//L/xDWoHLueqBoBlAGJSZRQUcIuqA67oqgISYnyAcIuqA5BiUmUCYdJlPUBCZSo8UmJ8gHANagDSYeqPbo98QEJskg7u7cBsUg5u7fMR7u5UYK7pvINxDWoB/JAxDeroKj3SC2qJFgsAYdMALIKCYO7nLEFVAERiLILQYf3Aqj2SYfEBaoeSYf1/8IoqARJhgmFq4hIF7u3SBaqCUgVqgcBLQE3AQIADwOgAJcB5QAAAAEA/wQeBxQEiAByAHQAUQPoAKcAfACBAAAAAAAAUBqoAlAZEPvdAvMEUbP63qgD3X/zAsxpzGUI8vH7CO5I7lGzu7aoA6j+qupA56j5Sbs=";
  var B64_SCSI_LAST_PAGE = "AB5ETU0AAAAAAAAAAAAAAAAAQyAwMgfFCBEPMyAgAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAgAVNmAAAAAAAAAAAAB3NjAAAAAAAH5HwAAAAHAAAAAAAH5HgAAAAHgAAAAAAH5HQAAAAHgAAAAAAH5CQAAABTgAAAAAAH49QAAABQAAAAAAAAAAAAAAADgAAAAAAH4SgAAAKsAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=";
  function bootBlob(name) {
    switch (name) {
      case "smd":
        return decode(B64_SMD);
      case "winchester":
        return decode(B64_WINCHESTER);
      case "scsi":
        return decode(B64_SCSI);
      case "floppy360":
        return decode(B64_FLOPPY360);
      case "floppy616":
        return decode(B64_FLOPPY616);
    }
  }
  function scsiLastPage() {
    return decode(B64_SCSI_LAST_PAGE);
  }

  // src/disk-types.ts
  var DiskFamily = /* @__PURE__ */ ((DiskFamily2) => {
    DiskFamily2["Unknown"] = "unknown";
    DiskFamily2["Winchester"] = "winchester";
    DiskFamily2["Smd"] = "smd";
    return DiskFamily2;
  })(DiskFamily || {});
  var DISK_TYPES = [
    { name: "DISC-14MB", pages: 6912, family: "winchester" /* Winchester */, tested: true, drive: "CDC 9410 Finch", layoutPages: 6912 },
    { name: "DISC-16MB", pages: 8e3, family: "winchester" /* Winchester */, tested: false, drive: "Micropolis 1304 (ST506)", layoutPages: 0 },
    { name: "DISC-21MB", pages: 10728, family: "winchester" /* Winchester */, tested: true, drive: "CDC 9410 Finch", layoutPages: 10890 },
    { name: "DISC-23MB", pages: 11016, family: "winchester" /* Winchester */, tested: true, drive: "Micropolis 1304 (ST506)", layoutPages: 11205 },
    { name: "DISC-28MB", pages: 13648, family: "winchester" /* Winchester */, tested: true, drive: "Micropolis 1325 (ST506)", layoutPages: 13797 },
    { name: "DISC-45MB", pages: 22032, family: "winchester" /* Winchester */, tested: true, drive: "Micropolis 1304/1325 (ST506)", layoutPages: 22410 },
    { name: "DISC-74MB", pages: 36396, family: "winchester" /* Winchester */, tested: true, drive: "Micropolis 1325 (ST506)", layoutPages: 36792 },
    { name: "DISC-30MB", pages: 7389, family: "smd" /* Smd */, tested: false, drive: "CDC 9448 CMD big cartridge", layoutPages: 0 },
    { name: "DISC-60MB", pages: 7389, family: "smd" /* Smd */, tested: false, drive: "CDC 9762 SMD (ND-IO)", layoutPages: 0 },
    { name: "DISC-90MB", pages: 7389, family: "smd" /* Smd */, tested: false, drive: "CDC 9448 CMD", layoutPages: 0 },
    { name: "DISC-38MB", pages: 18486, family: "smd" /* Smd */, tested: true, drive: "CDC 9762 SMD (ND-IO)", layoutPages: 18495 },
    { name: "DISC-70MB", pages: 34765, family: "smd" /* Smd */, tested: true, drive: "CDC 9710 RSD", layoutPages: 37035 },
    { name: "DISC-75MB", pages: 36945, family: "smd" /* Smd */, tested: true, drive: "CDC 9762 SMD", layoutPages: 37035 },
    { name: "DISC-2-75MB", pages: 36945, family: "smd" /* Smd */, tested: false, drive: "CDC 9730 MMD (150 MB, sub-divided)", layoutPages: 0 },
    { name: "DISC-3-75MB", pages: 36945, family: "smd" /* Smd */, tested: false, drive: "CDC 9766 SMD (225 MB, sub-divided)", layoutPages: 0 },
    { name: "DISC-140MB-F", pages: 69530, family: "smd" /* Smd */, tested: false, drive: "Fujitsu M2322K", layoutPages: 0 },
    { name: "DISC-2-70MB-F", pages: 34765, family: "smd" /* Smd */, tested: false, drive: "Fujitsu M2322K (140 MB, sub-divided)", layoutPages: 0 },
    { name: "DISC-225MB-R", pages: 110292, family: "smd" /* Smd */, tested: false, drive: "CDC 9766 SMD", layoutPages: 0 },
    { name: "DISC-225MB-F", pages: 110292, family: "smd" /* Smd */, tested: false, drive: "not named in the manual", layoutPages: 0 },
    { name: "DISC-225MB-E", pages: 110292, family: "smd" /* Smd */, tested: false, drive: "not named in the manual", layoutPages: 0 },
    { name: "DISC-225MB-N", pages: 110292, family: "smd" /* Smd */, tested: false, drive: "not named in the manual", layoutPages: 0 },
    { name: "DISC-288MB-R", pages: 140391, family: "smd" /* Smd */, tested: true, drive: "CDC 9766 SMD", layoutPages: 140733 },
    { name: "DISC-288MB-F", pages: 140391, family: "smd" /* Smd */, tested: true, drive: "CDC 9715 FSD 340", layoutPages: 153576 },
    { name: "DISC-288MB-E", pages: 140391, family: "smd" /* Smd */, tested: false, drive: "CDC 9720 EMD 368", layoutPages: 158210 },
    { name: "DISC-288MB-N", pages: 140391, family: "smd" /* Smd */, tested: false, drive: "not named in the manual", layoutPages: 144025 },
    { name: "DISC-4-70MB-R", pages: 34765, family: "smd" /* Smd */, tested: false, drive: "CDC 9766 SMD (280 MB, sub-divided)", layoutPages: 0 },
    { name: "DISC-4-70MB-F", pages: 34765, family: "smd" /* Smd */, tested: false, drive: "CDC 9715 FSD 340 (280 MB, sub-divided)", layoutPages: 0 },
    { name: "DISC-4-70MB-E", pages: 34765, family: "smd" /* Smd */, tested: false, drive: "CDC 9720 EMD 368 (280 MB, sub-divided)", layoutPages: 0 },
    { name: "DISC-4-70MB-N", pages: 34765, family: "smd" /* Smd */, tested: false, drive: "not named in the manual", layoutPages: 0 },
    { name: "DISC-6-70MB-F", pages: 34765, family: "smd" /* Smd */, tested: false, drive: "CDC 9715 FSD 515 (450 MB, sub-divided)", layoutPages: 0 },
    { name: "DISC-6-70MB-N", pages: 34765, family: "smd" /* Smd */, tested: false, drive: "not named in the manual", layoutPages: 0 },
    { name: "DISC-450MB-F", pages: 220584, family: "smd" /* Smd */, tested: true, drive: "CDC 9715 FSD 515", layoutPages: 230364 },
    { name: "DISC-450MB-N", pages: 220584, family: "smd" /* Smd */, tested: true, drive: "not named in the manual", layoutPages: 223820 },
    { name: "DISC-10MB", pages: 0, family: "unknown" /* Unknown */, tested: false, drive: "CDC 9427 Hawk cartridge (manual only)", layoutPages: 0 },
    { name: "DISC-33MB", pages: 0, family: "unknown" /* Unknown */, tested: false, drive: "CDC 9762 SMD, ND-IO (manual only)", layoutPages: 0 },
    { name: "DISC-50MB", pages: 0, family: "unknown" /* Unknown */, tested: false, drive: "CDC 9448 CMD (manual only)", layoutPages: 0 },
    { name: "DISC-2-225MB-F", pages: 0, family: "unknown" /* Unknown */, tested: false, drive: "CDC 9715 FSD 515 (450 MB, sub-divided; manual only)", layoutPages: 0 },
    { name: "DISC-2-225MB-E", pages: 0, family: "unknown" /* Unknown */, tested: false, drive: "NEC D3525-H (450 MB, sub-divided; manual only)", layoutPages: 0 },
    { name: "DISC-6-70MB-E", pages: 0, family: "unknown" /* Unknown */, tested: false, drive: "NEC D3525-H (450 MB, sub-divided; manual only)", layoutPages: 0 },
    { name: "DISC-450MB-E", pages: 0, family: "unknown" /* Unknown */, tested: false, drive: "NEC D3525-H (manual only)", layoutPages: 0 }
  ];
  function diskTypeCount() {
    return DISK_TYPES.length;
  }
  function getDiskType(index) {
    return DISK_TYPES[index];
  }
  function findDiskType(name) {
    const upper = name.toUpperCase();
    return DISK_TYPES.find((t) => t.name === upper);
  }

  // src/image-creator.ts
  function getTemplateSpec(options) {
    switch (options.template) {
      case "floppy_360kb" /* Floppy360KB */:
        return { capacity: 154, devicePages: 154, extValid: false, boot: "floppy360" /* Floppy360 */, scsiLastPage: false };
      case "floppy_12mb" /* Floppy12MB */:
        return { capacity: 616, devicePages: 616, extValid: false, boot: "floppy616" /* Floppy616 */, scsiLastPage: false };
      // capacity 36945 is DISC-75MB in SINTRAN's name table; 38400 pages is the file size of the real SMD0.IMG.
      case "smd_75mb" /* Smd75MB */:
        return { capacity: 36945, devicePages: 38400, extValid: true, boot: "smd" /* Smd */, scsiLastPage: false };
      // Real Micropolis 1325 image: file 36864 pages, declared capacity 36396 (DISC-74MB).
      case "winchester_74mb" /* Winchester74MB */:
        return { capacity: 36396, devicePages: 36864, extValid: true, boot: "winchester" /* Winchester */, scsiLastPage: false };
      // Real SCSI image: 64656 pages, the disk area table that SINTRAN reads is in the second half of page 64655
      // (see docs/CREATE-DIRECTORY-ORACLE.md).
      case "scsi_126mb" /* Scsi126MB */:
        return { capacity: 61036, devicePages: 64656, extValid: true, boot: "scsi" /* Scsi */, scsiLastPage: true };
      case "custom" /* Custom */: {
        const pages = options.customPages;
        if (pages === void 0 || pages < 32) {
          throw new Error("customPages must be specified (>= 32) for Custom template");
        }
        const boot = pages === 154 ? "floppy360" /* Floppy360 */ : pages === 616 ? "floppy616" /* Floppy616 */ : "none" /* None */;
        let devicePages = pages;
        if (options.devicePages !== void 0 && options.devicePages > devicePages) {
          devicePages = options.devicePages;
        }
        return { capacity: pages, devicePages, extValid: pages > 1e3, boot, scsiLastPage: false };
      }
      default:
        throw new Error(`Unknown template: ${options.template}`);
    }
  }
  function optionsForDiskType(name, directoryName) {
    const t = findDiskType(name);
    if (!t) throw new Error(`Unknown SINTRAN disk type: ${name}`);
    if (t.pages === 0) throw new Error(`${t.name} is a valid SINTRAN disk type name but its size is not known`);
    const boot = t.family === "smd" /* Smd */ ? "smd" /* Smd */ : t.family === "winchester" /* Winchester */ ? "winchester" /* Winchester */ : "auto" /* Auto */;
    return {
      template: "custom" /* Custom */,
      directoryName,
      customPages: t.pages,
      devicePages: t.layoutPages > t.pages ? t.layoutPages : void 0,
      includeExtendedInfo: t.pages > 1e3,
      bootChoice: boot
    };
  }
  function markPageUsed(bitmap, page) {
    bitmap[page >>> 3 ^ 1] |= 1 << (page & 7);
  }
  function pageIsUsed(bitmap, page) {
    return (bitmap[page >>> 3 ^ 1] >>> (page & 7) & 1) === 1;
  }
  function allocNearHint(bitmap, capacity, hint) {
    const word = hint >>> 4;
    const nwords = capacity + 15 >>> 4;
    const ok = (p) => p < capacity && !pageIsUsed(bitmap, p);
    for (let bit = 15; bit >= 0; bit--) {
      const p = word * 16 + bit;
      if (ok(p)) {
        markPageUsed(bitmap, p);
        return p;
      }
    }
    for (let step = 1; step <= nwords; step++) {
      let w = word + step;
      if (w < nwords) {
        for (let bit = 0; bit < 16; bit++) {
          const p = w * 16 + bit;
          if (ok(p)) {
            markPageUsed(bitmap, p);
            return p;
          }
        }
      }
      if (word >= step) {
        w = word - step;
        for (let bit = 15; bit >= 0; bit--) {
          const p = w * 16 + bit;
          if (ok(p)) {
            markPageUsed(bitmap, p);
            return p;
          }
        }
      }
    }
    return -1;
  }
  function createNdfsImage(options) {
    const spec = getTemplateSpec(options);
    const cap = spec.capacity;
    const dev = spec.devicePages;
    const dirName = (options.directoryName || "NDFS").toUpperCase().substring(0, NDFS_NAME_MAX);
    const bitmapPages = Math.floor((cap + 16383) / 16384);
    const answer = options.bitFileAnswer ?? 0;
    let ba;
    if (answer === 0) ba = 9 * Math.floor(Math.floor(cap / 2) / 9);
    else if (answer === -1) ba = cap - bitmapPages;
    else if (answer > 0) ba = answer;
    else throw new Error("bitFileAnswer must be 0, -1 or a page address");
    if (ba < 8 || ba + bitmapPages > cap) throw new Error("bit file address outside the disk");
    if (cap < 40 + bitmapPages) throw new Error("disk too small");
    const avail = cap - 1 - bitmapPages - 2 - 1;
    const quota = cap > 1e3 ? Math.floor(cap / 2) : Math.min(avail, 500);
    const image = new Uint8Array(dev * NDFS_PAGE_SIZE);
    const bm = new Uint8Array(bitmapPages * NDFS_PAGE_SIZE);
    markPageUsed(bm, 0);
    for (let i = 0; i < bitmapPages; i++) markPageUsed(bm, ba + i);
    if (spec.extValid && dev > cap) {
      const end = Math.min(Math.ceil(cap / 256) * 256, dev);
      for (let i = cap; i < end; i++) markPageUsed(bm, i);
    }
    const userData = allocNearHint(bm, cap, ba - 1);
    const userIndex = allocNearHint(bm, cap, ba - 1);
    const objData = allocNearHint(bm, cap, ba - 1);
    const objIndex = allocNearHint(bm, cap, ba - 1);
    if (Math.min(userData, userIndex, objData, objIndex) < 0) throw new Error("no space for the directory files");
    const boot = options.bootChoice === void 0 || options.bootChoice === "auto" /* Auto */ ? spec.boot : options.bootChoice;
    if (options.bootData && options.bootData.length > 0) {
      image.set(options.bootData.subarray(0, Math.min(options.bootData.length, 2e3)), 0);
    } else if (boot !== "none" /* None */ && boot !== "auto" /* Auto */) {
      image.set(bootBlob(boot), 0);
    }
    const mbOff = MASTER_BLOCK_OFFSET;
    writeNdfsName(image, mbOff, dirName, NDFS_NAME_MAX);
    new BlockPointer(objIndex, 1 /* Indexed */).toBytes(image, mbOff + 16);
    new BlockPointer(userIndex, 1 /* Indexed */).toBytes(image, mbOff + 20);
    new BlockPointer(ba, 0 /* Contiguous */).toBytes(image, mbOff + 24);
    writeUint32BE(image, mbOff + 28, avail - quota);
    const writeExt = options.includeExtendedInfo === true || spec.extValid && options.includeExtendedInfo !== false;
    if (writeExt) {
      const ext = EXTENDED_INFO_OFFSET;
      const sysNum = options.systemNumber || 0;
      const flagWord = options.flagWord || 0;
      writeUint16BE(image, ext + 2, 0);
      writeUint16BE(image, ext + 4, 0);
      writeUint16BE(image, ext + 6, 0);
      writeUint16BE(image, ext + 8, flagWord);
      writeUint16BE(image, ext + 10, sysNum);
      writeUint32BE(image, ext + 12, cap);
      const pagesLo = cap & 65535;
      const pagesHi = cap >>> 16 & 65535;
      writeUint16BE(image, ext, MasterBlock.computeExtChecksum(0, 0, 0, flagWord, sysNum, pagesHi, pagesLo));
    }
    new BlockPointer(userData, 0 /* Contiguous */).toBytes(image, userIndex * NDFS_PAGE_SIZE);
    const usrDataOff = userData * NDFS_PAGE_SIZE;
    writeUserEntry(image, usrDataOff, 0, "SYSTEM", quota, 1);
    if (options.users) {
      for (let u = 0; u < options.users.length; u++) {
        const slotIndex = u + 1;
        if (slotIndex >= ENTRIES_PER_PAGE) break;
        const userOpt = options.users[u];
        writeUserEntry(image, usrDataOff + slotIndex * ENTRY_SIZE, slotIndex, userOpt.name.toUpperCase(), userOpt.reservedPages, 0);
      }
    }
    new BlockPointer(objData, 0 /* Contiguous */).toBytes(image, objIndex * NDFS_PAGE_SIZE);
    image.set(bm, ba * NDFS_PAGE_SIZE);
    if (spec.scsiLastPage) image.set(scsiLastPage(), (dev - 1) * NDFS_PAGE_SIZE);
    return image;
  }
  function writeUserEntry(image, off, userIndex, name, reservedPages, usedPages) {
    image[off] = USER_ENTRY_FLAG;
    image[off + 1] = 0;
    writeNdfsName(image, off + 2, name, NDFS_NAME_MAX);
    writeUint16BE(image, off + 18, 0);
    writeUint32BE(image, off + 28, reservedPages);
    writeUint32BE(image, off + 32, usedPages);
    image[off + 36] = 0;
    image[off + 37] = userIndex;
    writeUint16BE(image, off + 40, 1279);
  }

  // src/boot-loader.ts
  var BOOT_SCAN_LIMIT = Math.min(1024, MASTER_BLOCK_OFFSET);
  var OPCODE_PIOF = 53509;
  var OPCODE_IOF = 53505;
  var IOX_OPCODE_BASE = 59392;
  var IOX_OPCODE_MASK = 63488;
  var IOX_DEVICE_MASK = 2047;
  var IOXT_OPCODE = 53517;
  var SMD_ECC_BASES = [864, 872, 352, 360];
  var WINCHESTER_BASES = [320, 328];
  var FLOPPY_BASES = [880, 888];
  function isPrologueOpcode(word) {
    return word === OPCODE_PIOF || word === OPCODE_IOF;
  }
  function isInDeviceWindow(address, bases) {
    for (const base of bases) {
      if (address >= base && address <= base + 7) return true;
    }
    return false;
  }
  function scanControllerType(page0) {
    const wordCount = Math.floor(page0.length / 2);
    for (let i = 0; i < wordCount; i++) {
      const word = readUint16BE(page0, i * 2);
      if (word === IOXT_OPCODE) {
        return "scsi" /* Scsi */;
      }
      if ((word & IOX_OPCODE_MASK) === IOX_OPCODE_BASE) {
        const deviceAddress = word & IOX_DEVICE_MASK;
        if (isInDeviceWindow(deviceAddress, SMD_ECC_BASES)) return "smd_ecc" /* SmdEcc */;
        if (isInDeviceWindow(deviceAddress, WINCHESTER_BASES)) return "winchester" /* Winchester */;
        if (isInDeviceWindow(deviceAddress, FLOPPY_BASES)) return "floppy" /* Floppy */;
      }
    }
    return "unknown" /* Unknown */;
  }
  function detectBootFormat(page0) {
    if (page0.length < NDFS_PAGE_SIZE) return "none" /* None */;
    let exclamationPos = -1;
    for (let i = 0; i < BOOT_SCAN_LIMIT; i++) {
      if (page0[i] === 33) {
        exclamationPos = i;
        break;
      }
    }
    if (exclamationPos >= 0) {
      const afterExcl = exclamationPos + 1;
      if (afterExcl + 4 <= page0.length) {
        const address = readUint16BE(page0, afterExcl);
        const count = readUint16BE(page0, afterExcl + 2);
        if (address === 0 && count === 0) {
          return "flomon" /* FloMon */;
        }
        if (count > 0) {
          return "bpun" /* BPUN */;
        }
      }
    }
    if (isPrologueOpcode(readUint16BE(page0, 0))) {
      return "binary" /* Binary */;
    }
    return "none" /* None */;
  }
  function detectControllerType(page0) {
    const boot = loadBootCode(page0);
    return boot?.controllerType ?? "unknown" /* Unknown */;
  }
  function loadBootCode(page0) {
    const format = detectBootFormat(page0);
    if (format === "none" /* None */) return null;
    if (format === "binary" /* Binary */) {
      const data2 = new Uint8Array(BOOT_SCAN_LIMIT);
      data2.set(page0.subarray(0, BOOT_SCAN_LIMIT));
      return {
        format,
        controllerType: scanControllerType(page0),
        startAddress: 0,
        bootAddress: 0,
        loadAddress: 0,
        wordCount: 0,
        data: data2,
        checksumValid: false
      };
    }
    let exclamationPos = -1;
    for (let i = 0; i < BOOT_SCAN_LIMIT; i++) {
      if (page0[i] === 33) {
        exclamationPos = i;
        break;
      }
    }
    if (exclamationPos < 0) return null;
    const afterExcl = exclamationPos + 1;
    const address = readUint16BE(page0, afterExcl);
    const count = readUint16BE(page0, afterExcl + 2);
    if (format === "flomon" /* FloMon */) {
      const data2 = new Uint8Array(exclamationPos);
      data2.set(page0.subarray(0, exclamationPos));
      return {
        format,
        controllerType: "unknown" /* Unknown */,
        startAddress: 0,
        bootAddress: 0,
        loadAddress: 0,
        wordCount: 0,
        data: data2,
        checksumValid: true
      };
    }
    const dataStart = afterExcl + 4;
    const dataByteCount = count * 2;
    const checksumOffset = dataStart + dataByteCount;
    if (checksumOffset + 2 > MASTER_BLOCK_OFFSET) {
      const available = Math.min(dataByteCount, MASTER_BLOCK_OFFSET - dataStart);
      const data2 = new Uint8Array(available);
      data2.set(page0.subarray(dataStart, dataStart + available));
      return {
        format,
        controllerType: "unknown" /* Unknown */,
        startAddress: address,
        bootAddress: address,
        loadAddress: address,
        wordCount: count,
        data: data2,
        checksumValid: false
      };
    }
    const data = new Uint8Array(dataByteCount);
    data.set(page0.subarray(dataStart, dataStart + dataByteCount));
    let checksum = address + count;
    for (let i = 0; i < count; i++) {
      checksum += readUint16BE(page0, dataStart + i * 2);
    }
    checksum = checksum & 65535;
    const storedChecksum = readUint16BE(page0, checksumOffset);
    const checksumValid = checksum === storedChecksum;
    let bootAddress = address;
    if (checksumOffset + 4 <= page0.length) {
      const action = readUint16BE(page0, checksumOffset + 2);
      if (action > 0) bootAddress = action;
    }
    return {
      format,
      controllerType: "unknown" /* Unknown */,
      startAddress: address,
      bootAddress,
      loadAddress: address,
      wordCount: count,
      data,
      checksumValid
    };
  }

  // src/sintran.ts
  var sintran_exports = {};
  __export(sintran_exports, {
    CAP_BYTES: () => CAP_BYTES,
    INIBU: () => INIBU,
    LEN_CELL_BYTES: () => LEN_CELL_BYTES,
    MAX_TEXT_BYTES: () => MAX_TEXT_BYTES,
    buildRegionImage: () => buildRegionImage,
    encodeBuffer: () => encodeBuffer,
    enumerateCandidates: () => enumerateCandidates,
    findSegmentTablePage: () => findSegmentTablePage,
    locate: () => locate,
    locateRepairTarget: () => locateRepairTarget,
    parseBuffer: () => parseBuffer,
    reencodeMatches: () => reencodeMatches
  });
  var INIBU = {
    K: 28282,
    L: 30803,
    M: 34007
  };
  var CAP_BYTES = 262;
  var LEN_CELL_BYTES = 260;
  var MAX_TEXT_BYTES = 254;
  var SEG_ENTRY_BYTES = 16;
  var PAGE_BYTES = 2048;
  var CMD_END = 39;
  var VERSION_ORDER = ["L", "M", "K"];
  function wordBE(seg, o) {
    return seg[o] << 8 | seg[o + 1];
  }
  function segEntry(seg, page, n) {
    const o = page * PAGE_BYTES + n * SEG_ENTRY_BYTES;
    return {
      logad: wordBE(seg, o + 4),
      segle: wordBE(seg, o + 6) & 1023,
      madr: wordBE(seg, o + 8),
      flag: wordBE(seg, o + 10),
      sgsta: wordBE(seg, o + 12)
    };
  }
  function findSegmentTablePage(seg) {
    const pages = Math.floor(seg.length / PAGE_BYTES);
    let best = -1;
    let bestGood = -1;
    for (let p = 0; p < pages; p++) {
      const base = p * PAGE_BYTES;
      let zero = true;
      for (let i = 0; i < SEG_ENTRY_BYTES; i++) {
        if (seg[base + i] !== 0) {
          zero = false;
          break;
        }
      }
      if (!zero) continue;
      let good = 0;
      let selfRef = false;
      for (let n = 1; n < 128; n++) {
        const e = segEntry(seg, p, n);
        if (e.segle === 0 && e.madr === 0 && e.logad === 0) continue;
        if (e.segle > 0 && e.segle < 1024 && e.madr > 0 && (e.flag & 1) !== 0 && (e.sgsta & 57344) !== 0) {
          good++;
          if (e.madr === p && e.segle <= 32) selfRef = true;
        }
      }
      if (good >= 40 && selfRef && good > bestGood) {
        best = p;
        bestGood = good;
      }
    }
    return best;
  }
  function isPrintable(s) {
    if (s.length === 0) return false;
    for (let i = 0; i < s.length; i++) {
      const c = s.charCodeAt(i);
      if (c < 32 || c > 126) return false;
    }
    return true;
  }
  function parseBuffer(seg, off, capBytes) {
    const cmds = [];
    let i = off;
    const end = Math.min(off + capBytes, seg.length);
    while (i < end) {
      if (seg[i] === 0) {
        i++;
        continue;
      }
      if (seg[i] === CMD_END) break;
      let s = "";
      while (i < end && seg[i] !== CMD_END) {
        s += String.fromCharCode(seg[i] & 127);
        i++;
      }
      i++;
      if (i < end && seg[i] === 0 && (i - off & 1) !== 0) i++;
      if (!isPrintable(s)) return null;
      cmds.push(s);
    }
    return cmds;
  }
  function encodeBuffer(commands, maxTextBytes = MAX_TEXT_BYTES) {
    const limit = maxTextBytes > 0 ? maxTextBytes : MAX_TEXT_BYTES;
    const out = [];
    for (const cmd of commands) {
      const c = (cmd ?? "").toUpperCase();
      if (!isPrintable(c) || c.indexOf("'") !== -1) {
        throw new Error(`invalid command: ${cmd}`);
      }
      for (let j = 0; j < c.length; j++) out.push(c.charCodeAt(j) & 127);
      out.push(CMD_END);
      if ((out.length & 1) !== 0) out.push(0);
    }
    const textLen = out.length;
    if (textLen > limit) {
      throw new Error(`buffer overflow: text is ${textLen} bytes, max ${limit}`);
    }
    out.push(CMD_END);
    if ((out.length & 1) !== 0) out.push(0);
    return { bytes: Uint8Array.from(out), textLen };
  }
  function reencodeMatches(commands, storedTextLen) {
    try {
      return encodeBuffer(commands).textLen === storedTextLen;
    } catch {
      return false;
    }
  }
  function buildRegionImage(encoded, textLen) {
    if (encoded.length > LEN_CELL_BYTES) {
      throw new Error(`encoded buffer is ${encoded.length} bytes, exceeds text area ${LEN_CELL_BYTES}`);
    }
    const region = new Uint8Array(CAP_BYTES);
    region.set(encoded, 0);
    region[LEN_CELL_BYTES] = textLen >> 8 & 255;
    region[LEN_CELL_BYTES + 1] = textLen & 255;
    return region;
  }
  function locate(seg, preferVersion) {
    const stPage = findSegmentTablePage(seg);
    if (stPage < 0) return null;
    const order = [];
    if (preferVersion) {
      const pv = preferVersion.toUpperCase();
      if (pv in INIBU) order.push(pv);
    }
    for (const v of VERSION_ORDER) if (!order.includes(v)) order.push(v);
    for (const letter of order) {
      const inibu = INIBU[letter];
      if (inibu === void 0) continue;
      for (let n = 1; n < 128; n++) {
        const e = segEntry(seg, stPage, n);
        if (e.madr === 0 || e.segle === 0) continue;
        const segBase = (e.logad & 63) * 1024;
        if (inibu < segBase || inibu >= segBase + e.segle * 1024) continue;
        const off = inibu - segBase;
        const byteOffset = e.madr * PAGE_BYTES + off * 2;
        if (byteOffset + CAP_BYTES > seg.length) continue;
        const textLen = wordBE(seg, byteOffset + LEN_CELL_BYTES);
        if (textLen === 0 || textLen > LEN_CELL_BYTES) continue;
        const cmds = parseBuffer(seg, byteOffset, textLen);
        if (cmds && cmds.length > 0 && reencodeMatches(cmds, textLen)) {
          return {
            version: letter,
            segmentNumber: n,
            madr: e.madr,
            byteOffset,
            segmentTablePage: stPage,
            textLength: textLen,
            lengthCellOffset: byteOffset + LEN_CELL_BYTES,
            commands: cmds
          };
        }
      }
    }
    return null;
  }
  var REPAIR_KEYWORDS = [
    "DIRECTORY",
    "DISC-",
    "SET-AVAIL",
    "APPEND-BATCH",
    "LOAD-MODE",
    "HENT-MODE",
    "CONNECT",
    "ENTER-DIR",
    "SYSTEM-OUTPUT"
  ];
  function locateRepairTarget(seg) {
    const stPage = findSegmentTablePage(seg);
    if (stPage < 0) return null;
    let bestOffset = -1;
    let bestScore = 0;
    let secondScore = 0;
    for (const letter of VERSION_ORDER) {
      const inibu = INIBU[letter];
      for (let n = 1; n < 128; n++) {
        const e = segEntry(seg, stPage, n);
        if (e.madr === 0 || e.segle === 0) continue;
        const segBase = (e.logad & 63) * 1024;
        if (inibu < segBase || inibu >= segBase + e.segle * 1024) continue;
        const off = inibu - segBase;
        const byteOffset = e.madr * PAGE_BYTES + off * 2;
        if (byteOffset + CAP_BYTES > seg.length) continue;
        let text = "";
        for (let i = 0; i < CAP_BYTES; i++) {
          const c = seg[byteOffset + i] & 127;
          text += c >= 32 && c < 127 ? String.fromCharCode(c) : " ";
        }
        let score = 0;
        for (const kw of REPAIR_KEYWORDS) if (text.indexOf(kw) !== -1) score++;
        if (score > bestScore) {
          secondScore = bestScore;
          bestScore = score;
          bestOffset = byteOffset;
        } else if (score > secondScore) {
          secondScore = score;
        }
      }
    }
    if (bestOffset < 0 || bestScore < 2 || bestScore === secondScore) return null;
    return { byteOffset: bestOffset, score: bestScore };
  }
  function enumerateCandidates(seg) {
    const result = [];
    const stPage = findSegmentTablePage(seg);
    if (stPage < 0) return result;
    for (const letter of VERSION_ORDER) {
      const inibu = INIBU[letter];
      for (let n = 1; n < 128; n++) {
        const e = segEntry(seg, stPage, n);
        if (e.madr === 0 || e.segle === 0) continue;
        const segBase = (e.logad & 63) * 1024;
        if (inibu < segBase || inibu >= segBase + e.segle * 1024) continue;
        const off = inibu - segBase;
        const byteOffset = e.madr * PAGE_BYTES + off * 2;
        if (byteOffset + CAP_BYTES > seg.length) continue;
        const textLen = wordBE(seg, byteOffset + LEN_CELL_BYTES);
        const plausible = textLen > 0 && textLen <= LEN_CELL_BYTES;
        const cmds = plausible ? parseBuffer(seg, byteOffset, textLen) : null;
        const consistent = !!cmds && cmds.length > 0 && reencodeMatches(cmds, textLen);
        result.push({
          version: letter,
          segmentNumber: n,
          madr: e.madr,
          byteOffset,
          lengthCell: textLen,
          lengthPlausible: plausible,
          consistent,
          commands: cmds
        });
      }
    }
    return result;
  }

  // src/parity.ts
  var TEXT_TYPES = /* @__PURE__ */ new Set([
    "MODE",
    "SYMB",
    "TEXT",
    "C",
    "BATC",
    "OUT",
    "LOG",
    "LIST",
    "FADM",
    "BASM",
    "FORT",
    "NPL",
    "COBO",
    "PASC",
    "PLAN",
    "BAS",
    "MAC",
    "EDIT"
  ]);
  function popcount7(b) {
    let v = b & 127;
    let count = 0;
    while (v) {
      count += v & 1;
      v >>>= 1;
    }
    return count;
  }
  function stripParity(data) {
    const result = new Uint8Array(data.length);
    for (let i = 0; i < data.length; i++) {
      result[i] = data[i] & 127;
    }
    return result;
  }
  function setParity(data) {
    const result = new Uint8Array(data.length);
    for (let i = 0; i < data.length; i++) {
      const lo7 = data[i] & 127;
      const ones = popcount7(lo7);
      result[i] = ones % 2 !== 0 ? lo7 | 128 : lo7;
    }
    return result;
  }
  function isTextType(fileType) {
    return TEXT_TYPES.has(fileType.toUpperCase());
  }

  // src/sintran-identity.ts
  var SEGNAME_IMAGE_DPIT = "S3IDPIT";
  var SEGNAME_SAVE_DPIT = "S3SDPIT";
  var RTFIL_TYPE_SEGMENT_NAME = 21;
  var SEGNAME_MAX = 8;
  var PAGE_BYTES2 = 2048;
  var SEG_ENTRY_BYTES2 = 16;
  var NAME_RECORD_BYTES = 16;
  var INIBU_TO_VERSION = { 28282: "K", 30803: "L", 34007: "M" };
  var CpuIdentityError = class extends Error {
    constructor(message, identity = null) {
      super(message);
      this.name = "CpuIdentityError";
      this.identity = identity;
    }
  };
  function newCopy(name, role) {
    return {
      name,
      role,
      segmentNumber: -1,
      present: false,
      logad: 0,
      segle: 0,
      madr: 0,
      flag: 0,
      segmentFile: 0,
      filePath: "",
      fileFound: false,
      sysnoOffset: -1,
      fcpunOffset: -1,
      typeOffset: -1,
      revleOffset: -1,
      sysno: -1,
      fcpun: -1,
      cpuType: -1,
      revle: -1
    };
  }
  function newIdentity() {
    return {
      version: "?",
      sym: { sysno: -1, hwinf: -1, revle: -1, fcpun: -1, cpn33: -1, cpu33: -1, inibu: -1 },
      symbol1Path: "",
      symbol2Path: "",
      namesPath: "",
      cpn33ValueOffset: -1,
      cpu33ValueOffset: -1,
      cpn33ValueWidth: 0,
      cpu33ValueWidth: 0,
      symbol2HasParity: false,
      segmentTablePage: -1,
      copies: [newCopy(SEGNAME_IMAGE_DPIT, "image"), newCopy(SEGNAME_SAVE_DPIT, "save")],
      dirExtValid: false,
      dirEntered: false,
      dirSystemNumber: 0
    };
  }
  function wordBE2(b, o) {
    return b[o] << 8 | b[o + 1];
  }
  function segmentWordOffset(logad, segle, madr, addr) {
    const base = (logad & 63) * 1024;
    if (addr < base || addr >= base + segle * 1024) return -1;
    return madr * PAGE_BYTES2 + (addr - base) * 2;
  }
  function findSymbol(text, name) {
    if (name.length === 0) return null;
    const nlen = name.length;
    const n = text.length;
    let i = 0;
    while (i < n) {
      let p = i;
      while (p < n && (text[p] === 32 || text[p] === 9)) p++;
      if (p + nlen < n && text[p + nlen] === 61) {
        let same = true;
        for (let k = 0; k < nlen; k++) {
          if (text[p + k] !== name.charCodeAt(k)) {
            same = false;
            break;
          }
        }
        if (same) {
          const d = p + nlen + 1;
          let value = 0;
          let width = 0;
          while (d + width < n && text[d + width] >= 48 && text[d + width] <= 55) {
            value = value * 8 + (text[d + width] - 48);
            width++;
          }
          if (width > 0) return { value, offset: d, width };
        }
      }
      while (i < n && text[i] !== 10 && text[i] !== 13) i++;
      while (i < n && (text[i] === 10 || text[i] === 13)) i++;
    }
    return null;
  }
  function decodePackedName(w0, w1, w2) {
    let n = BigInt(w0) << 32n | BigInt(w1) << 16n | BigInt(w2);
    if (n === 0n) return null;
    const chars = [];
    while (n !== 0n) {
      const c6 = Number(n & 0x3fn);
      n >>= 6n;
      if (chars.length >= SEGNAME_MAX) return null;
      if (c6 >= 1 && c6 <= 26) chars.push(String.fromCharCode(65 + c6 - 1));
      else if (c6 >= 48 && c6 <= 57) chars.push(String.fromCharCode(c6));
      else return null;
    }
    chars.reverse();
    return chars.join("");
  }
  function* nameRecords(buf) {
    const size = buf.length;
    for (let o = 0; o + NAME_RECORD_BYTES <= size; o += 2) {
      if (wordBE2(buf, o + 10) !== RTFIL_TYPE_SEGMENT_NAME) continue;
      if (wordBE2(buf, o + 8) !== 0 || wordBE2(buf, o + 14) !== 0) continue;
      const segno = wordBE2(buf, o + 6);
      if (segno === 0 || segno > 255 || segno !== wordBE2(buf, o + 12)) continue;
      const name = decodePackedName(wordBE2(buf, o), wordBE2(buf, o + 2), wordBE2(buf, o + 4));
      if (name === null) continue;
      yield { segno, name };
    }
  }
  function findSegmentByName(buf, name) {
    if (buf.length < NAME_RECORD_BYTES) return -1;
    for (const r of nameRecords(buf)) {
      if (r.name === name) return r.segno;
    }
    return -1;
  }
  function trimType(t) {
    return t.replace(/['\s]+$/, "");
  }
  function findSystemFile(fs, name, wantType) {
    const objs = fs.getObjectEntries();
    for (let i = 0; i < objs.length; i++) {
      const obj = objs[i];
      if (obj.userName.toUpperCase() !== "SYSTEM") continue;
      if (obj.objectName.toUpperCase() !== name.toUpperCase()) continue;
      const t = trimType(obj.type ?? "");
      if (t.toUpperCase() !== wantType.toUpperCase()) continue;
      return `${obj.userName}/${obj.objectName}:${t}`;
    }
    return null;
  }
  function findSegfil(fs) {
    return findSystemFile(fs, "SEGFIL0", "DATA") ?? findSystemFile(fs, "SEGFIL", "DATA");
  }
  function readSymlist(fs, path) {
    const raw = fs.readFile(path);
    let hasParity = false;
    for (let i = 0; i < raw.length; i++) {
      if (raw[i] & 128) {
        hasParity = true;
        break;
      }
    }
    return { text: stripParity(raw), hasParity };
  }
  function symOrMinusOne(a, b, name) {
    const hit = findSymbol(a, name) ?? findSymbol(b, name);
    return hit === null ? -1 : hit.value;
  }
  function segEntry2(seg, page, n) {
    const o = page * PAGE_BYTES2 + n * SEG_ENTRY_BYTES2;
    return { logad: wordBE2(seg, o + 4), segle: wordBE2(seg, o + 6) & 1023, madr: wordBE2(seg, o + 8), flag: wordBE2(seg, o + 10) };
  }
  function resolveSegmentNames(fs, seg, out) {
    for (const c of out.copies) c.segmentNumber = -1;
    out.namesPath = "";
    const path = findSystemFile(fs, "RTFIL", "DATA");
    if (path !== null) {
      const rt = fs.readFile(path);
      for (const c of out.copies) c.segmentNumber = findSegmentByName(rt, c.name);
      if (out.copies.every((c) => c.segmentNumber > 0)) {
        out.namesPath = path;
        return;
      }
    }
    for (const c of out.copies) {
      if (c.segmentNumber <= 0) c.segmentNumber = findSegmentByName(seg, c.name);
    }
    if (out.copies.every((c) => c.segmentNumber > 0)) out.namesPath = "SEGFIL0 (loader table copy)";
  }
  function segmentFilePath(fs, segmentFile, segfilPath) {
    if (segmentFile === 0) return segfilPath;
    if (segmentFile === 4) return findSystemFile(fs, "SINTRAN", "DATA");
    return null;
  }
  function offsetInFile(offset, fileSize) {
    if (offset < 0 || offset + 2 > fileSize) return -1;
    return offset;
  }
  function readCopyWords(fs, sym, c) {
    c.sysno = c.fcpun = c.cpuType = c.revle = -1;
    c.sysnoOffset = segmentWordOffset(c.logad, c.segle, c.madr, sym.sysno);
    c.fcpunOffset = segmentWordOffset(c.logad, c.segle, c.madr, sym.fcpun);
    c.typeOffset = sym.hwinf >= 0 ? segmentWordOffset(c.logad, c.segle, c.madr, sym.hwinf + 2) : -1;
    c.revleOffset = sym.revle >= 0 ? segmentWordOffset(c.logad, c.segle, c.madr, sym.revle) : -1;
    c.fileFound = false;
    if (c.filePath === "") return;
    let data;
    try {
      data = fs.readFile(c.filePath);
    } catch {
      return;
    }
    const size = data.length;
    if (size > c.madr * PAGE_BYTES2) {
      c.fileFound = true;
      c.sysnoOffset = offsetInFile(c.sysnoOffset, size);
      c.fcpunOffset = offsetInFile(c.fcpunOffset, size);
      c.typeOffset = offsetInFile(c.typeOffset, size);
      c.revleOffset = offsetInFile(c.revleOffset, size);
      if (c.sysnoOffset >= 0) c.sysno = wordBE2(data, c.sysnoOffset);
      if (c.fcpunOffset >= 0) c.fcpun = wordBE2(data, c.fcpunOffset);
      if (c.typeOffset >= 0) c.cpuType = wordBE2(data, c.typeOffset);
      if (c.revleOffset >= 0) c.revle = wordBE2(data, c.revleOffset);
    }
  }
  function readCpuIdentity(fs) {
    const out = newIdentity();
    const mb = fs.getMasterBlock();
    out.dirExtValid = mb.extValid;
    out.dirEntered = (mb.extFlagWord & MasterBlock.EXT_FLAG_ENTERED) !== 0;
    out.dirSystemNumber = mb.extLastSystemNumber;
    const p1 = findSystemFile(fs, "SYMBOL-1-LIST", "SYMB");
    const p2 = findSystemFile(fs, "SYMBOL-2-LIST", "SYMB");
    if (p1 === null || p2 === null) {
      throw new CpuIdentityError("not a SINTRAN system pack: no SYMBOL-1-LIST / SYMBOL-2-LIST under SYSTEM", out);
    }
    out.symbol1Path = p1;
    out.symbol2Path = p2;
    const s1 = readSymlist(fs, p1).text;
    const l2 = readSymlist(fs, p2);
    const s2 = l2.text;
    out.symbol2HasParity = l2.hasParity;
    out.sym.sysno = symOrMinusOne(s1, s2, "SYSNO");
    out.sym.hwinf = symOrMinusOne(s1, s2, "HWINF");
    out.sym.revle = symOrMinusOne(s1, s2, "REVLE");
    out.sym.fcpun = symOrMinusOne(s2, s1, "FCPUN");
    out.sym.inibu = symOrMinusOne(s1, s2, "INIBU");
    let hit = findSymbol(s2, "33CPN");
    if (hit !== null) {
      out.sym.cpn33 = hit.value;
      out.cpn33ValueOffset = hit.offset;
      out.cpn33ValueWidth = hit.width;
    }
    hit = findSymbol(s2, "33CPU");
    if (hit !== null) {
      out.sym.cpu33 = hit.value;
      out.cpu33ValueOffset = hit.offset;
      out.cpu33ValueWidth = hit.width;
    }
    out.version = INIBU_TO_VERSION[out.sym.inibu] ?? "?";
    if (out.sym.sysno < 0 || out.sym.fcpun < 0) {
      throw new CpuIdentityError("SYSNO or FCPUN missing from the symbol lists", out);
    }
    const segfilPath = findSegfil(fs);
    if (segfilPath === null) throw new CpuIdentityError("no SEGFIL0:DATA", out);
    const seg = fs.readFile(segfilPath);
    out.segmentTablePage = findSegmentTablePage(seg);
    if (out.segmentTablePage < 0) throw new CpuIdentityError("no segment table found in SEGFIL0", out);
    resolveSegmentNames(fs, seg, out);
    if (out.copies.some((c) => c.segmentNumber <= 0)) {
      throw new CpuIdentityError("DEFINED SEGMENT NAME records for S3IDPIT / S3SDPIT not found", out);
    }
    for (const c of out.copies) {
      const e = segEntry2(seg, out.segmentTablePage, c.segmentNumber);
      c.logad = e.logad;
      c.segle = e.segle;
      c.madr = e.madr;
      c.flag = e.flag;
      c.segmentFile = e.flag >> 13 & 7;
      c.filePath = "";
      c.present = e.segle > 0 && segmentWordOffset(e.logad, e.segle, e.madr, out.sym.sysno) >= 0;
      if (!c.present) continue;
      const path = segmentFilePath(fs, c.segmentFile, segfilPath);
      if (path === null) continue;
      c.filePath = path;
      readCopyWords(fs, out.sym, c);
    }
    return out;
  }
  function patchWord(fs, path, offset, value) {
    if (offset < 0) throw new CpuIdentityError(`${path}: word not reachable`);
    fs.patchFileRegion(path, offset, Uint8Array.from([value >> 8 & 255, value & 255]));
  }
  function patchSymbolValue(fs, path, offset, width, parity, value) {
    if (offset < 0 || width <= 0 || width > 15) throw new CpuIdentityError(`${path}: symbol value not reachable`);
    if (width < 6 && value >= 1 << 3 * width) throw new RangeError(`${value} does not fit ${width} octal digits`);
    const digits = new Uint8Array(width);
    let v = value;
    for (let i = width - 1; i >= 0; i--) {
      digits[i] = 48 + (v & 7);
      v >>= 3;
    }
    fs.patchFileRegion(path, offset, parity ? setParity(digits) : digits);
  }
  function writeCpuIdentity(fs, cpuNumber, cpuType = null, keepStamp = false) {
    if (!Number.isInteger(cpuNumber) || cpuNumber < 0 || cpuNumber > 65535) throw new RangeError("cpuNumber must be 0..65535");
    if (cpuType !== null && (!Number.isInteger(cpuType) || cpuType < 0 || cpuType > 65535)) throw new RangeError("cpuType must be 0..65535");
    const ident = readCpuIdentity(fs);
    for (const c of ident.copies) {
      if (!c.present || !c.fileFound) throw new CpuIdentityError(`${c.name} (${c.role} copy) has no reachable disk copy`, ident);
      if (c.sysnoOffset < 0 || c.fcpunOffset < 0) throw new CpuIdentityError(`${c.name}: SYSNO or FCPUN is outside ${c.filePath}`, ident);
      if (cpuType !== null && c.typeOffset < 0) throw new CpuIdentityError(`${c.name}: HWINF+2 is outside ${c.filePath}`, ident);
    }
    for (const c of ident.copies) {
      patchWord(fs, c.filePath, c.sysnoOffset, cpuNumber);
      patchWord(fs, c.filePath, c.fcpunOffset, cpuNumber);
      if (cpuType !== null) patchWord(fs, c.filePath, c.typeOffset, cpuType);
    }
    if (ident.cpn33ValueOffset >= 0) {
      patchSymbolValue(fs, ident.symbol2Path, ident.cpn33ValueOffset, ident.cpn33ValueWidth, ident.symbol2HasParity, cpuNumber);
    }
    if (cpuType !== null && ident.cpu33ValueOffset >= 0) {
      patchSymbolValue(fs, ident.symbol2Path, ident.cpu33ValueOffset, ident.cpu33ValueWidth, ident.symbol2HasParity, cpuType);
    }
    if (!keepStamp && (ident.dirEntered || ident.dirSystemNumber !== 0)) fs.releaseDirectory();
    const after = readCpuIdentity(fs);
    for (const c of after.copies) {
      if (c.sysno !== cpuNumber || c.fcpun !== cpuNumber) throw new Error(`read-back of ${c.name} does not show CPU number ${cpuNumber}`);
      if (cpuType !== null && c.cpuType !== cpuType) throw new Error(`read-back of ${c.name} does not show CPU type ${cpuType}`);
    }
    if (after.cpn33ValueOffset >= 0 && after.sym.cpn33 !== cpuNumber) throw new Error("read-back of 33CPN does not show the new CPU number");
    if (cpuType !== null && after.cpu33ValueOffset >= 0 && after.sym.cpu33 !== cpuType) throw new Error("read-back of 33CPU does not show the new CPU type");
    if (!keepStamp && (after.dirEntered || after.dirSystemNumber !== 0)) throw new Error("the directory stamp is still set after the release");
    return after;
  }

  // src/sintran-segments.ts
  var SEGFILE_COUNT = 5;
  var PAGE_BYTES3 = 2048;
  var SEG_ENTRY_BYTES3 = 16;
  var NAME_RECORD_BYTES2 = 16;
  var INIBU_TO_VERSION2 = { 28282: "K", 30803: "L", 34007: "M" };
  function newSegFile() {
    return { defined: false, dblst: 0, blocksPerPage: 0, massno: 0, onThisDisk: true, basePage: -1, source: "unknown", filePath: "" };
  }
  function wordBE3(b, o) {
    return b[o] << 8 | b[o + 1];
  }
  function collectSegmentNames(buf) {
    const names = /* @__PURE__ */ new Map();
    if (buf.length < NAME_RECORD_BYTES2) return names;
    for (const r of nameRecords(buf)) {
      if (!names.has(r.segno)) names.set(r.segno, r.name);
    }
    return names;
  }
  function readSymbol(fs, path, name) {
    const hit = findSymbol(stripParity(fs.readFile(path)), name);
    return hit === null ? null : hit.value;
  }
  function readEntry(seg, page, n) {
    const o = page * PAGE_BYTES3 + n * SEG_ENTRY_BYTES3;
    const flag = wordBE3(seg, o + 10);
    const segle = wordBE3(seg, o + 6) & 1023;
    return {
      number: n,
      name: "",
      segli: wordBE3(seg, o + 0),
      prese: wordBE3(seg, o + 2),
      logad: wordBE3(seg, o + 4),
      segle,
      madr: wordBE3(seg, o + 8),
      flag,
      sgsta: wordBE3(seg, o + 12),
      bpagl: wordBE3(seg, o + 14),
      segfile: flag >> 13 & 7,
      ok5: (flag & 1) !== 0,
      // No pages: S3DPIT, S3RPIT ... MADR 0 is a real offset (S3IMAGE, S3SAVE).
      memoryOnly: segle === 0,
      diskPage: -1
    };
  }
  function labelFileAtPage(fs, page) {
    if (page < 0) return "";
    const objs = fs.getObjectEntries();
    for (let i = 0; i < objs.length; i++) {
      const obj = objs[i];
      if (obj.pagesInFile === 0) continue;
      const t = (obj.type ?? "").replace(/['\s]+$/, "");
      const candidate = `${obj.userName}/${obj.objectName}:${t}`;
      let blocks;
      try {
        blocks = fs.getFileBlocks(candidate);
      } catch {
        continue;
      }
      if (blocks.length > 0 && blocks[0] === page) return candidate;
    }
    return "";
  }
  function readSegfileTables(fs, seg, out, idpit) {
    for (const sf of out.segfiles) {
      sf.defined = false;
      sf.basePage = -1;
      sf.source = "unknown";
      sf.filePath = "";
      sf.onThisDisk = true;
    }
    const dpitOk = idpit !== null && !idpit.memoryOnly && out.haveSymbols && (idpit.madr + idpit.segle) * PAGE_BYTES3 <= seg.length;
    if (dpitOk && idpit !== null) {
      let ablpage0 = 0;
      let massno0 = 0;
      for (let n = 0; n < SEGFILE_COUNT; n++) {
        const sf = out.segfiles[n];
        const bl = segmentWordOffset(idpit.logad, idpit.segle, idpit.madr, out.blstSym + 2 * n);
        const ab = segmentWordOffset(idpit.logad, idpit.segle, idpit.madr, out.ablpaSym + n);
        const mn = segmentWordOffset(idpit.logad, idpit.segle, idpit.madr, out.massnSym + n);
        if (bl < 0 || ab < 0 || mn < 0) continue;
        sf.dblst = wordBE3(seg, bl) * 65536 + wordBE3(seg, bl + 2);
        sf.blocksPerPage = wordBE3(seg, ab);
        sf.massno = wordBE3(seg, mn);
        if (n === 0) {
          ablpage0 = sf.blocksPerPage;
          massno0 = sf.massno;
        }
        if (sf.blocksPerPage === 0) sf.blocksPerPage = ablpage0;
        sf.onThisDisk = sf.massno === 0 || sf.massno === massno0;
        if (sf.dblst !== 0 && sf.blocksPerPage > 0) {
          sf.defined = true;
          sf.basePage = Math.floor(sf.dblst / sf.blocksPerPage);
          sf.source = "DBLST / ABLPAGE in S3IDPIT";
        } else if (n === 4 && ablpage0 > 0) {
          sf.defined = true;
          sf.blocksPerPage = ablpage0;
          sf.basePage = 1;
          sf.source = "start-up rule, ABLPAGE(0) blocks (OPPSTART:751)";
        }
      }
    }
    if (!out.segfiles[0].defined) {
      const blocks = fs.getFileBlocks(out.segfilPath);
      if (blocks.length > 0) {
        out.segfiles[0].defined = true;
        out.segfiles[0].basePage = blocks[0];
        out.segfiles[0].blocksPerPage = 0;
        out.segfiles[0].source = "first page of SEGFIL0:DATA (no symbol list)";
      }
    }
    for (const sf of out.segfiles) {
      if (sf.defined && sf.onThisDisk) sf.filePath = labelFileAtPage(fs, sf.basePage);
    }
  }
  function listSegments(fs) {
    const out = {
      version: "?",
      segmentTablePage: -1,
      segfilPath: "",
      namesPath: "",
      haveSymbols: false,
      blstSym: -1,
      ablpaSym: -1,
      massnSym: -1,
      segfiles: [newSegFile(), newSegFile(), newSegFile(), newSegFile(), newSegFile()],
      segments: []
    };
    const symPath = findSystemFile(fs, "SYMBOL-1-LIST", "SYMB");
    if (symPath !== null) {
      const inibu = readSymbol(fs, symPath, "INIBU");
      if (inibu !== null) out.version = INIBU_TO_VERSION2[inibu] ?? "?";
      const blst = readSymbol(fs, symPath, "BLST");
      const ablpa = readSymbol(fs, symPath, "ABLPA");
      const massn = readSymbol(fs, symPath, "MASSN");
      if (blst !== null && ablpa !== null && massn !== null) {
        out.haveSymbols = true;
        out.blstSym = blst;
        out.ablpaSym = ablpa;
        out.massnSym = massn;
      }
    }
    const segfil = findSystemFile(fs, "SEGFIL0", "DATA") ?? findSystemFile(fs, "SEGFIL", "DATA");
    if (segfil === null) throw new CpuIdentityError("no SEGFIL0:DATA");
    out.segfilPath = segfil;
    const seg = fs.readFile(segfil);
    out.segmentTablePage = findSegmentTablePage(seg);
    if (out.segmentTablePage < 0) throw new CpuIdentityError("no segment table found in SEGFIL0");
    let names = /* @__PURE__ */ new Map();
    const rtPath = findSystemFile(fs, "RTFIL", "DATA");
    if (rtPath !== null) {
      names = collectSegmentNames(fs.readFile(rtPath));
      if (names.size > 0) out.namesPath = rtPath;
    }
    if (out.namesPath === "") {
      names = collectSegmentNames(seg);
      if (names.size > 0) out.namesPath = "SEGFIL0 (loader table copy)";
    }
    let idpit = null;
    for (let n = 1; n < 256; n++) {
      const s = readEntry(seg, out.segmentTablePage, n);
      if (s.segle === 0 && s.madr === 0 && s.logad === 0 && !names.has(n)) continue;
      s.name = names.get(n) ?? "";
      if (s.name === SEGNAME_IMAGE_DPIT) idpit = s;
      out.segments.push(s);
    }
    readSegfileTables(fs, seg, out, idpit);
    for (const s of out.segments) {
      const sf = out.segfiles[s.segfile];
      if (s.memoryOnly || s.segle === 0) continue;
      if (!sf.defined || !sf.onThisDisk) continue;
      s.diskPage = sf.basePage + s.madr;
    }
    return out;
  }
  function findSegment(list, nameOrNumber) {
    if (!nameOrNumber) return -1;
    let text = nameOrNumber;
    let base = 10;
    const last = text[text.length - 1];
    if (last === "B" || last === "b") {
      base = 8;
      text = text.slice(0, -1);
    }
    const digits = base === 8 ? /^[0-7]+$/ : /^[0-9]+$/;
    if (digits.test(text)) {
      const v = parseInt(text, base);
      for (let i = 0; i < list.segments.length; i++) {
        if (list.segments[i].number === v) return i;
      }
      return -1;
    }
    const want = nameOrNumber.toUpperCase();
    for (let i = 0; i < list.segments.length; i++) {
      const s = list.segments[i];
      if (s.name !== "" && s.name.toUpperCase() === want) return i;
    }
    return -1;
  }
  function checkPlace(fs, list, index) {
    if (index < 0 || index >= list.segments.length) throw new RangeError("segment index out of range");
    const s = list.segments[index];
    if (s.memoryOnly || s.segle === 0 || s.diskPage < 0) throw new CpuIdentityError(`segment ${s.number} has no disk copy on this pack`);
    if (s.diskPage + s.segle > fs.totalPages) throw new RangeError(`segment ${s.number} runs past the end of the image`);
    return s;
  }
  function exportSegment(fs, list, index) {
    const s = checkPlace(fs, list, index);
    const out = new Uint8Array(s.segle * PAGE_BYTES3);
    for (let p = 0; p < s.segle; p++) out.set(fs.readDiskPage(s.diskPage + p), p * PAGE_BYTES3);
    return out;
  }
  function importSegment(fs, list, index, data) {
    const s = checkPlace(fs, list, index);
    const size = data.length;
    if (size > s.segle * PAGE_BYTES3) throw new RangeError("data is longer than the segment");
    let done = 0;
    while (done < size) {
      const pg = s.diskPage + Math.floor(done / PAGE_BYTES3);
      const chunk = Math.min(size - done, PAGE_BYTES3);
      const page = chunk < PAGE_BYTES3 ? fs.readDiskPage(pg) : new Uint8Array(PAGE_BYTES3);
      page.set(data.subarray(done, done + chunk), 0);
      fs.writeDiskPage(pg, page);
      done += chunk;
    }
  }

  // src/wildmatch.ts
  function charEq(a, b, ci) {
    if (a === b) return true;
    if (ci) return a.toLowerCase() === b.toLowerCase();
    return false;
  }
  function wildmatch(pattern, name, caseInsensitive = false) {
    let p = 0;
    let n = 0;
    let starP = -1;
    let starN = -1;
    while (n < name.length) {
      if (p < pattern.length && (pattern[p] === "?" || charEq(pattern[p], name[n], caseInsensitive))) {
        p++;
        n++;
      } else if (p < pattern.length && pattern[p] === "*") {
        starP = ++p;
        starN = n;
      } else if (starP >= 0) {
        p = starP;
        n = ++starN;
      } else {
        return false;
      }
    }
    while (p < pattern.length && pattern[p] === "*") p++;
    return p === pattern.length;
  }

  // src/xat.ts
  var XAT_KEYS = {
    OBJECT_NAME: "ndfs.object_name",
    TYPE: "ndfs.type",
    USER_NAME: "ndfs.user_name",
    USER_INDEX: "ndfs.user_index",
    ACCESS_BITS: "ndfs.access_bits",
    FILE_TYPE_FLAGS: "ndfs.file_type_flags",
    FILE_TYPE: "ndfs.file_type",
    DEVICE_NUMBER: "ndfs.device_number",
    NEXT_VERSION: "ndfs.next_version",
    PREV_VERSION: "ndfs.prev_version",
    PAGES_IN_FILE: "ndfs.pages_in_file",
    BYTES_IN_FILE: "ndfs.bytes_in_file",
    DATE_CREATED: "ndfs.date_created",
    LAST_READ_DATE: "ndfs.last_read_date",
    LAST_WRITE_DATE: "ndfs.last_write_date"
  };
  var XAT_KEY_HOLES = "ndfs.holes";
  var XAT_EXTENSION = ".xat";
  function objectEntryToXat(entry, holes) {
    const props = {};
    props[XAT_KEYS.OBJECT_NAME] = entry.objectName;
    props[XAT_KEYS.TYPE] = entry.type;
    props[XAT_KEYS.USER_NAME] = entry.userName;
    props[XAT_KEYS.USER_INDEX] = entry.userIndex;
    props[XAT_KEYS.ACCESS_BITS] = entry.accessBits;
    props[XAT_KEYS.FILE_TYPE_FLAGS] = entry.fileTypeFlags;
    props[XAT_KEYS.FILE_TYPE] = entry.fileType;
    props[XAT_KEYS.DEVICE_NUMBER] = entry.deviceNumber;
    props[XAT_KEYS.NEXT_VERSION] = entry.nextVersion;
    props[XAT_KEYS.PREV_VERSION] = entry.prevVersion;
    props[XAT_KEYS.PAGES_IN_FILE] = entry.pagesInFile;
    props[XAT_KEYS.BYTES_IN_FILE] = entry.bytesInFile;
    props[XAT_KEYS.DATE_CREATED] = entry.dateCreated;
    props[XAT_KEYS.LAST_READ_DATE] = entry.lastDateRead;
    props[XAT_KEYS.LAST_WRITE_DATE] = entry.lastDateWritten;
    if (holes !== void 0) {
      props[XAT_KEY_HOLES] = [...holes];
    }
    return props;
  }
  function xatToObjectEntry(xat, entry) {
    if (XAT_KEYS.OBJECT_NAME in xat && typeof xat[XAT_KEYS.OBJECT_NAME] === "string") {
      entry.objectName = xat[XAT_KEYS.OBJECT_NAME];
    }
    if (XAT_KEYS.TYPE in xat && typeof xat[XAT_KEYS.TYPE] === "string") {
      entry.type = xat[XAT_KEYS.TYPE];
    }
    if (XAT_KEYS.USER_NAME in xat && typeof xat[XAT_KEYS.USER_NAME] === "string") {
      entry.userName = xat[XAT_KEYS.USER_NAME];
    }
    if (XAT_KEYS.USER_INDEX in xat && typeof xat[XAT_KEYS.USER_INDEX] === "number") {
      entry.userIndex = xat[XAT_KEYS.USER_INDEX];
    }
    if (XAT_KEYS.ACCESS_BITS in xat && typeof xat[XAT_KEYS.ACCESS_BITS] === "number") {
      entry.accessBits = xat[XAT_KEYS.ACCESS_BITS];
    }
    if (XAT_KEYS.FILE_TYPE in xat && typeof xat[XAT_KEYS.FILE_TYPE] === "number") {
      entry.fileType = xat[XAT_KEYS.FILE_TYPE];
    }
    if (XAT_KEYS.FILE_TYPE_FLAGS in xat && typeof xat[XAT_KEYS.FILE_TYPE_FLAGS] === "number") {
      entry.fileTypeFlags = xat[XAT_KEYS.FILE_TYPE_FLAGS];
    }
    if (XAT_KEYS.DEVICE_NUMBER in xat && typeof xat[XAT_KEYS.DEVICE_NUMBER] === "number") {
      entry.deviceNumber = xat[XAT_KEYS.DEVICE_NUMBER];
    }
    if (XAT_KEYS.PAGES_IN_FILE in xat && typeof xat[XAT_KEYS.PAGES_IN_FILE] === "number") {
      entry.pagesInFile = xat[XAT_KEYS.PAGES_IN_FILE];
    }
    if (XAT_KEYS.BYTES_IN_FILE in xat && typeof xat[XAT_KEYS.BYTES_IN_FILE] === "number") {
      entry.bytesInFile = xat[XAT_KEYS.BYTES_IN_FILE];
    }
    if (XAT_KEYS.DATE_CREATED in xat && typeof xat[XAT_KEYS.DATE_CREATED] === "number") {
      entry.dateCreated = xat[XAT_KEYS.DATE_CREATED];
    }
    if (XAT_KEYS.LAST_READ_DATE in xat && typeof xat[XAT_KEYS.LAST_READ_DATE] === "number") {
      entry.lastDateRead = xat[XAT_KEYS.LAST_READ_DATE];
    }
    if (XAT_KEYS.LAST_WRITE_DATE in xat && typeof xat[XAT_KEYS.LAST_WRITE_DATE] === "number") {
      entry.lastDateWritten = xat[XAT_KEYS.LAST_WRITE_DATE];
    }
  }
  function serializeXat(props) {
    return JSON.stringify(props, null, 2);
  }
  function deserializeXat(json) {
    const parsed = JSON.parse(json);
    if (typeof parsed !== "object" || parsed === null || Array.isArray(parsed)) {
      throw new Error("Invalid XAT data: expected a JSON object");
    }
    return parsed;
  }
  function getXatFileName(dataFile) {
    return dataFile + XAT_EXTENSION;
  }
  function isXatFile(fileName) {
    return fileName.length > XAT_EXTENSION.length && fileName.toLowerCase().endsWith(XAT_EXTENSION);
  }

  // src/ndfs-filesystem.ts
  var NdfsFileSystem = class _NdfsFileSystem {
    /**
     * Open an NDFS disk image from a buffer.
     * @param data - The raw disk image bytes. A trailing partial page (size not a
     *   whole multiple of 2048) is dropped and the image opens read-only.
     * @param readOnly - If true, write operations will throw.
     */
    constructor(data, readOnly = false) {
      this._unaligned = false;
      this.bitFile = new BitFile();
      /** bit-file pages that could not be read on load - see getDamageReport() */
      this.unreadableBitFilePages = 0;
      this.userFile = new UserFile();
      this.objectFile = new ObjectFile();
      if (data instanceof ArrayBuffer) {
        this.data = new Uint8Array(data);
      } else {
        this.data = new Uint8Array(data.length);
        this.data.set(data);
      }
      this.readOnly = readOnly;
      if (this.data.length < NDFS_PAGE_SIZE) {
        throw new Error("Image too small: must be at least one NDFS page (2048 bytes)");
      }
      this._unaligned = this.data.length % NDFS_PAGE_SIZE !== 0;
      const pages = Math.floor(this.data.length / NDFS_PAGE_SIZE);
      if (this._unaligned) {
        this.data = this.data.subarray(0, pages * NDFS_PAGE_SIZE);
        this.readOnly = true;
      }
      const page0 = this.readPage(0);
      this.masterBlock = MasterBlock.fromBytes(page0);
      if (!this.masterBlock.isValid()) {
        throw new Error("Invalid NDFS master block");
      }
      this.masterBlock.imageSize = pages;
      this.loadStructures();
    }
    /**
     * Create a new NDFS disk image from options.
     * Returns a fully initialized NdfsFileSystem ready for use.
     */
    static createImage(options) {
      const imageData = createNdfsImage(options);
      return new _NdfsFileSystem(imageData, false);
    }
    // ── Lifecycle ──────────────────────────────────────────────────────
    /** Export the current image as a new Uint8Array. */
    toBuffer() {
      const copy = new Uint8Array(this.data.length);
      copy.set(this.data);
      return copy;
    }
    // ── Read operations ────────────────────────────────────────────────
    /** Get the parsed master block. */
    getMasterBlock() {
      return this.masterBlock;
    }
    /** Get the volume/directory name. */
    getDirectoryName() {
      return this.masterBlock.directoryName;
    }
    /**
     * List directory contents.
     * - path="" or "/": lists users as directories.
     * - path="USERNAME": lists that user's files.
     */
    listDirectory(path = "") {
      const normalized = path.replace(/^\/+|\/+$/g, "");
      const entries = [];
      if (normalized === "") {
        const users = this.userFile.getUsers();
        for (let i = 0; i < users.length; i++) {
          const u = users[i];
          entries.push({
            name: u.userName,
            type: "",
            fullName: u.userName,
            userName: u.userName,
            size: 0,
            pages: 0,
            isDirectory: true,
            lastModified: null
          });
        }
      } else {
        const parts = normalized.split("/");
        if (parts.length > 1) {
          throw new Error("NDFS does not support subdirectories");
        }
        const userName = parts[0];
        const objects = this.objectFile.getUserObjects(userName);
        for (let i = 0; i < objects.length; i++) {
          const obj = objects[i];
          const fullName = obj.type ? `${obj.objectName}:${obj.type}` : obj.objectName;
          entries.push({
            name: obj.objectName,
            type: obj.type,
            fullName,
            userName: obj.userName,
            size: obj.bytesInFile,
            pages: obj.pagesInFile,
            isDirectory: false,
            lastModified: null
          });
        }
      }
      return entries;
    }
    /**
     * Read a file's contents.
     * @param path - "USERNAME/FILENAME:TYPE" or "FILENAME:TYPE"
     * @param parity - Parity handling: 'none' (default, raw bytes),
     *   'strip' (clear bit 7, for reading ND text as ASCII).
     */
    readFile(path, parity = "none") {
      const obj = this.findObject(path);
      if (!obj) throw new Error(`File not found: ${path}`);
      const data = this.readObjectData(obj);
      if (parity === "strip") return stripParity(data);
      return data;
    }
    /** Get file metadata, or null if not found. */
    getMetadata(path) {
      const obj = this.findObject(path);
      if (!obj) return null;
      const fullName = obj.type ? `${obj.objectName}:${obj.type}` : obj.objectName;
      return {
        name: obj.objectName,
        type: obj.type,
        fullName,
        userName: obj.userName,
        size: obj.bytesInFile,
        pages: obj.pagesInFile,
        isDirectory: false,
        lastModified: null
      };
    }
    /** Check if a file exists. */
    fileExists(path) {
      return this.findObject(path) !== null;
    }
    // ── Write operations ───────────────────────────────────────────────
    /**
     * Write (create or overwrite) a file.
     * @param path - "USERNAME/FILENAME:TYPE" or "FILENAME:TYPE"
     * @param fileData - The raw bytes to write.
     * @param parity - Parity handling: 'none' (default, write raw bytes),
     *   'set' (apply ND-100 even parity before writing, for text files).
     */
    /**
     * Write (create or overwrite) a file.
     *
     * Every logical page is allocated a real disk block unless it is named in
     * `holes`. An all-zero page is NOT a hole: a hole is a property of the file,
     * so it has to be stated. Inferring one from the data produces a file SINTRAN
     * cannot read -- READ-BI and READ-PROGFILE fail on a hole with
     * "NO SUCH PAGE / ERROR IN ACCESSING INPUT FILE" -- see writeDataPageToIndex.
     *
     * @param holes Logical page indices to leave unallocated. The only
     *   legitimate source is the holes recorded from an original: the XAT
     *   sidecar's "ndfs.holes".
     * @param accessBits 15-bit access word to stamp on a NEWLY CREATED file, or
     *   undefined to inherit the owning user's default file access. Ignored
     *   entirely when overwriting an existing file.
     *
     *   Layout (offset 26 of the object entry, uint16 BE): bits 14-10 PUBLIC,
     *   9-5 FRIEND, 4-0 OWN; within each 5-bit tier: bit 4 Delete, bit 3
     *   Execute/Common, bit 2 Append, bit 1 Write, bit 0 Read.
     *
     *   PASS ACCESS_PUBLIC_READ WHEN BUILDING DISTRIBUTION MEDIA. A user
     *   created by a real SINTRAN carries defaultFileAccess 0x03FF -- owner
     *   and friends everything, PUBLIC NOTHING -- so files inherited from it
     *   are invisible to every other user, SYSTEM included, and @LIST-FILES
     *   from SYSTEM prints nothing while the pack itself is perfectly valid.
     *   Measured on a real ND product floppy (210580B01-XX-01D): every file on
     *   it carries 0x07FF, the same owner/friend rights plus PUBLIC READ (see
     *   ACCESS_PUBLIC_READ in object-entry.ts for the full measurement).
     */
    writeFile(path, fileData, parity = "none", holePages, accessBits) {
      const holes = holePages === void 0 ? void 0 : new Set(holePages);
      this.ensureWritable();
      if (parity === "set") {
        fileData = setParity(fileData);
      }
      const { userName, objectName, fileType } = this.parsePath(path);
      if (!objectName) throw new Error("Invalid path: filename required");
      const user = this.resolveUser(userName);
      if (!user) throw new Error(`User not found: ${userName || "(default)"}`);
      let requiredRealPages = this.countRealDataPages(fileData, holes);
      const dataPagesForQuota = Math.max(1, Math.ceil(fileData.length / NDFS_PAGE_SIZE));
      requiredRealPages += dataPagesForQuota <= MAX_OBJECT_FILE_POINTERS ? 1 : 1 + Math.ceil(dataPagesForQuota / MAX_OBJECT_FILE_POINTERS);
      const existing = this.objectFile.findObject(objectName, user.userName, fileType);
      let additionalNeeded = requiredRealPages;
      if (existing && (existing.fileTypeFlags & FT_CONTIGUOUS) !== 0) {
        additionalNeeded = 0;
      } else if (existing) {
        const existingRealPages = this.countChargedPagesForObject(existing);
        additionalNeeded = requiredRealPages > existingRealPages ? requiredRealPages - existingRealPages : 0;
      }
      if (!existing && this.countUserObjectPages(user.userIndex) === 0) additionalNeeded++;
      if (additionalNeeded > 0) {
        const availableToUser = user.pagesReserved - user.pagesUsed;
        if (availableToUser < additionalNeeded) {
          const expansion = additionalNeeded - availableToUser;
          const freeOnDisk = this.bitFile.getFreePages();
          if (freeOnDisk < expansion) {
            throw new Error(`Insufficient disk space: need ${expansion} pages, only ${freeOnDisk} available`);
          }
          user.pagesReserved += expansion;
        }
      }
      if (existing) {
        this.updateExistingFile(existing, user, fileData, holes);
      } else {
        this.createNewFile(objectName, fileType, user, fileData, holes, accessBits);
      }
    }
    /** Delete a file. */
    deleteFile(path) {
      this.ensureWritable();
      const obj = this.findObject(path);
      if (!obj) throw new Error(`File not found: ${path}`);
      const chargedPages = this.countChargedPagesForObject(obj);
      if (obj.filePointer && obj.filePointer.blockId > 0) {
        this.freeFileBlocks(obj);
      }
      const user = this.userFile.getUser(obj.userIndex);
      if (user) {
        user.pagesUsed = user.pagesUsed >= chargedPages ? user.pagesUsed - chargedPages : 0;
      }
      const freedIndex = obj.objectIndex;
      const owner = obj.userIndex;
      this.objectFile.removeObject(obj.objectIndex);
      this.writeObjectPage(freedIndex);
      this.writeUserPage(owner);
      this.writeBitFile();
    }
    /** Rename a file. */
    rename(oldPath, newPath) {
      this.ensureWritable();
      const obj = this.findObject(oldPath);
      if (!obj) throw new Error(`File not found: ${oldPath}`);
      const { objectName, fileType } = this.parsePath(newPath);
      if (!objectName) throw new Error("Invalid new path");
      obj.objectName = objectName.toUpperCase().substring(0, NDFS_NAME_MAX);
      obj.type = fileType.toUpperCase().substring(0, NDFS_TYPE_MAX);
      this.writeObjectPage(obj.objectIndex);
    }
    // ── User management ────────────────────────────────────────────────
    /** Get all users. */
    getUsers() {
      return this.userFile.getUsers();
    }
    /** Get a user by index. */
    getUser(index) {
      return this.userFile.getUser(index);
    }
    /** Add a new user. */
    addUser(name, reservedPages) {
      this.ensureWritable();
      if (this.userFile.findUser(name)) return false;
      const idx = this.userFile.getNextAvailableIndex();
      if (idx < 0) return false;
      const user = new UserEntry();
      user.setName(name);
      user.userIndex = idx;
      user.pagesReserved = reservedPages;
      this.userFile.addUser(user);
      this.ensureUserDirPage(user.userIndex);
      this.writeUserPage(user.userIndex);
      this.writeBitFile();
      return true;
    }
    /** Remove a user (only if they have no files). */
    removeUser(index) {
      this.ensureWritable();
      const files = this.objectFile.getUserObjects(index);
      if (files.length > 0) return false;
      const ok = this.userFile.removeUser(index);
      if (ok) {
        this.writeUserPage(index);
        this.persistMasterBlock();
      }
      return ok;
    }
    /** Update a user's page quota. */
    updateUserQuota(index, newPages) {
      this.ensureWritable();
      const ok = this.userFile.updateUserQuota(index, newPages);
      if (ok) {
        this.writeUserPage(index);
        this.persistMasterBlock();
      }
      return ok;
    }
    // ------------------------------------------------------------------
    // Object blocks: files per user
    // ------------------------------------------------------------------
    /**
     * Pick a free object slot for `user`, growing into a new object block if needed.
     *
     * A user area holds 256 files per object block, one by default and up to
     * `user.maxObjectBlocks` (raised with `@GIVE-OBJECT-BLOCKS`, or
     * {@link giveObjectBlocks} here). Blocks are allocated on demand, so when every
     * allocated block is full this takes the first slot of the next one and raises
     * the user's allocated count to match - which is what SINTRAN does, and what
     * makes creating file 257 work at all.
     *
     * @throws {ObjectBlockLimitError} when the user is genuinely at their ceiling,
     * rather than merely past 256 files. Read `isHardLimit` to tell a grantable
     * limit from the SINTRAN maximum of 4096 files.
     * @throws {ObjectBlockCollisionError} when the next block's pages belong to
     * another user.
     */
    allocateUserObjectSlot(user) {
      const groupAvailable = (group) => {
        const homeOwner = group * USERS_PER_INDEX_BLOCK + user.userIndex % USERS_PER_INDEX_BLOCK;
        if (homeOwner === user.userIndex) return true;
        if (homeOwner >= MAX_USERS) return true;
        return this.userFile.getUser(homeOwner) === null;
      };
      const slot = this.objectFile.findFreeUserSlot(
        user.userIndex,
        user.maxObjectBlocks,
        user.allocatedObjectBlocks,
        groupAvailable
      );
      if (slot < 0) {
        throw new ObjectBlockLimitError(
          user.userName,
          user.maxObjectBlocks,
          user.allocatedObjectBlocks,
          user.maxObjectBlocks >= MAX_OBJECT_BLOCKS
        );
      }
      const groups = new Set(this.objectFile.groupsUsedBy(user.userIndex));
      groups.add(Math.floor(slot / ENTRIES_PER_PAGE / PAGES_PER_INDEX_BLOCK));
      user.allocatedObjectBlocks = Math.max(
        1,
        Math.min(user.maxObjectBlocks, groups.size)
      );
      return slot;
    }
    /**
     * Grant a user additional object blocks, raising the number of files they may hold.
     *
     * The library equivalent of the SINTRAN operator command
     * `@GIVE-OBJECT-BLOCKS (<directory>:)<user>,<count>`, which likewise ADDS to
     * the maximum rather than setting it. Each block is 256 files, so granting 3
     * blocks to a default user takes their ceiling from 256 to 1024 - exactly what
     * `@USER-STATISTICS` then reports as MAXIMUM NUMBER OF FILES. VERIFIED on a
     * live SINTRAN III K pack: user BIGMAN went from 256 to 1024 after
     * `@GIVE-OBJECT-BLOCKS BIGMAN,3`, with byte 47 reading back `0x31`.
     *
     * What this deliberately does NOT do:
     *  - It does not allocate the blocks. Only the MAXIMUM moves; a block is
     *    allocated the first time a file needs it, as SINTRAN does. A user granted
     *    4 blocks who holds 300 files still has `allocatedObjectBlocks` of 2.
     *  - It does not reserve disk pages. Object blocks cap the NUMBER of files,
     *    not their size; page quota is separate (`@GIVE-USER-SPACE`).
     *  - It does not convert an Indexed object file to SubIndexed. A second block
     *    lives at page 512 and up, which an Indexed object file cannot address at
     *    all, so growth into it fails later - when a file actually needs the block.
     *
     * @param indexOrName User index, or user name (case-insensitive).
     * @param count Object blocks to ADD. Must be 1 or more. Defaults to 1.
     * @returns The user's new maximum object block count, 2..16.
     * @throws {Error} when no such user exists, when `count` is below 1, or when
     * the grant would push the maximum past the SINTRAN limit of 16 blocks. The
     * limit case reports how many blocks are still grantable.
     */
    giveObjectBlocks(indexOrName, count = 1) {
      this.ensureWritable();
      if (count < 1) throw new Error(`count must be 1 or more, got ${count}`);
      const user = this.requireUser(indexOrName);
      const newMax = user.maxObjectBlocks + count;
      if (newMax > MAX_OBJECT_BLOCKS) {
        const grantable = MAX_OBJECT_BLOCKS - user.maxObjectBlocks;
        throw new Error(
          `Cannot give user ${user.userName} ${count} more object block(s): they have ${user.maxObjectBlocks} and SINTRAN allows at most ${MAX_OBJECT_BLOCKS} (${MAX_OBJECT_BLOCKS * FILES_PER_OBJECT_BLOCK} files). At most ${grantable} more can be granted.`
        );
      }
      user.maxObjectBlocks = newMax;
      this.writeUserPage(user.userIndex);
      return newMax;
    }
    /**
     * Lower a user's object-block maximum.
     *
     * **This has no SINTRAN equivalent.** No command to remove object blocks is
     * documented in the manuals, nor was one found while carving the kernel -
     * consistent with the structure, since a file's number is derived from the
     * block it sits in, so dropping a block would orphan every file in it. This
     * exists only so a tool can undo its own grant on an image it is building, and
     * refuses anything that would strand a file.
     *
     * @param indexOrName User index, or user name (case-insensitive).
     * @param count Object blocks to remove. Must be 1 or more. Defaults to 1.
     * @returns The user's new maximum object block count.
     * @throws {Error} when no such user exists, when `count` is below 1, or when
     * the reduction would drop the maximum below the allocated count.
     */
    takeObjectBlocks(indexOrName, count = 1) {
      this.ensureWritable();
      if (count < 1) throw new Error(`count must be 1 or more, got ${count}`);
      const user = this.requireUser(indexOrName);
      const newMax = user.maxObjectBlocks - count;
      if (newMax < user.allocatedObjectBlocks) {
        throw new Error(
          `Cannot take ${count} object block(s) from user ${user.userName}: ${user.allocatedObjectBlocks} of ${user.maxObjectBlocks} are allocated and hold files. Lowering the maximum below the allocated count would orphan them.`
        );
      }
      if (newMax < 1) throw new Error("A user must keep at least one object block");
      user.maxObjectBlocks = newMax;
      this.writeUserPage(user.userIndex);
      return newMax;
    }
    /**
     * Report a user's object-block position: what they hold and what they may hold.
     *
     * This is the query a user interface needs in order to answer "why can I not
     * add another file". Blocks are allocated on demand, so `allocatedObjectBlocks`
     * climbs by itself as files are created; only `maxObjectBlocks` needs an
     * operator.
     *
     * @param indexOrName User index, or user name (case-insensitive).
     * @throws {Error} when no such user exists.
     */
    getObjectBlockInfo(indexOrName) {
      const user = this.requireUser(indexOrName);
      const filesInUse = this.objectFile.getUserObjects(user.userIndex).length;
      return {
        userName: user.userName,
        userIndex: user.userIndex,
        allocatedObjectBlocks: user.allocatedObjectBlocks,
        maxObjectBlocks: user.maxObjectBlocks,
        filesInUse,
        maxFiles: user.maxObjectBlocks * FILES_PER_OBJECT_BLOCK,
        allocatedFiles: user.allocatedObjectBlocks * FILES_PER_OBJECT_BLOCK,
        canGrant: user.maxObjectBlocks < MAX_OBJECT_BLOCKS,
        grantableBlocks: MAX_OBJECT_BLOCKS - user.maxObjectBlocks
      };
    }
    /** Look a user up by index or name, throwing when absent. */
    requireUser(indexOrName) {
      const user = typeof indexOrName === "number" ? this.userFile.getUser(indexOrName) : this.userFile.findUser(indexOrName);
      if (!user) throw new Error(`User not found: ${indexOrName}`);
      return user;
    }
    /** Clear a user's password (set to 0). */
    clearUserPassword(indexOrName) {
      this.ensureWritable();
      let user;
      if (typeof indexOrName === "number") {
        user = this.userFile.getUser(indexOrName);
      } else {
        user = this.userFile.findUser(indexOrName);
      }
      if (!user) return false;
      user.password = 0;
      this.writeUserPage(user.userIndex);
      return true;
    }
    // ── Friends ────────────────────────────────────────────────────────
    //
    // A user has 0..8 friends in its own entry; a friend grants another user
    // RWACD rights to this user's files. Owner/friend may be a name or a
    // decimal index (0-255). Persists only the owner's user page.
    /** Resolve a user ref (name or index 0-255) to a UserEntry, or null. */
    resolveUserRef(ref) {
      if (typeof ref === "number") return this.userFile.getUser(ref);
      if (/^\d+$/.test(ref)) {
        const v = parseInt(ref, 10);
        return v >= 0 && v <= 255 ? this.userFile.getUser(v) : null;
      }
      return this.userFile.findUser(ref);
    }
    /** Resolve a friend ref to a user index (numeric = literal index). */
    resolveFriendIndex(ref) {
      if (typeof ref === "number") {
        if (ref < 0 || ref > 255) throw new Error(`User index out of range: ${ref}`);
        return ref;
      }
      if (/^\d+$/.test(ref)) {
        const v = parseInt(ref, 10);
        if (v < 0 || v > 255) throw new Error(`User index out of range: ${ref}`);
        return v;
      }
      const u = this.userFile.findUser(ref);
      if (!u) throw new Error(`No such user: ${ref}`);
      return u.userIndex;
    }
    /** List a user's friends. Throws if the user does not exist. */
    listFriends(userRef) {
      const owner = this.resolveUserRef(userRef);
      if (!owner) throw new Error(`No such user: ${userRef}`);
      const out = [];
      for (const f of owner.friends) {
        if (!f.entryUsed) continue;
        const idx = f.friendUserIndex;
        const fu = this.userFile.getUser(idx);
        out.push({
          index: idx,
          name: fu ? fu.userName : "",
          bits: f.bits,
          perms: f.getPermissionString()
        });
      }
      return out;
    }
    /**
     * Add a friend to a user with the given permission letters (default 'RWA').
     * Throws if owner/friend unknown, already a friend, or the list is full.
     */
    addFriend(userRef, friendRef, perms = "RWA") {
      this.ensureWritable();
      const owner = this.resolveUserRef(userRef);
      if (!owner) throw new Error(`No such user: ${userRef}`);
      const friendIndex = this.resolveFriendIndex(friendRef);
      const permBits = UserFriend.parsePermissions(perms ? perms : "RWA");
      if (owner.isFriend(friendIndex)) throw new Error(`Already a friend: ${friendRef}`);
      if (!owner.addFriend(friendIndex, permBits)) throw new Error("Friend list is full (max 8)");
      this.writeUserPage(owner.userIndex);
    }
    /** Remove a friend from a user. Throws if owner unknown or not a friend. */
    removeFriend(userRef, friendRef) {
      this.ensureWritable();
      const owner = this.resolveUserRef(userRef);
      if (!owner) throw new Error(`No such user: ${userRef}`);
      const friendIndex = this.resolveFriendIndex(friendRef);
      if (!owner.removeFriend(friendIndex)) throw new Error(`Not a friend: ${friendRef}`);
      this.writeUserPage(owner.userIndex);
    }
    // ── Bitmap queries ─────────────────────────────────────────────────
    isBlockUsed(blockId) {
      return this.bitFile.isBlockUsed(blockId);
    }
    /**
     * True if the image size was not a whole multiple of the page size. The
     * trailing partial page was dropped and the filesystem forced read-only.
     * False for cleanly page-aligned images.
     */
    get unaligned() {
      return this._unaligned;
    }
    getFreePages() {
      return this.bitFile.getFreePages();
    }
    getUsedPages() {
      return this.bitFile.calcUsedPages();
    }
    // ── Low-level access ───────────────────────────────────────────────
    getObjectEntries() {
      return this.objectFile.getObjects();
    }
    /**
     * Look up one object entry. Pass fileType to distinguish files that share a
     * name, e.g. TCP-IP-LO-D02:MODE from TCP-IP-LO-D02:LIST.
     */
    getObjectEntry(name, userName, fileType) {
      return this.objectFile.findObject(name, userName, fileType);
    }
    // ── Boot loader ────────────────────────────────────────────────────
    /** Detect the boot format of this image. */
    detectBootFormat() {
      const page0 = this.readPage(0);
      return detectBootFormat(page0);
    }
    /** Load boot code from this image, or null if no boot format detected. */
    loadBootCode() {
      const page0 = this.readPage(0);
      return loadBootCode(page0);
    }
    /** Check if this image contains bootable code. */
    isBootable() {
      return this.detectBootFormat() !== "none" /* None */;
    }
    /**
     * Detect the hard-disk controller family (SMD/ECC, Winchester, SCSI) targeted by
     * a raw-binary bootstrap. Returns BootControllerType.Unknown for BPUN/FloMon
     * (floppy) boots or non-bootable disks.
     */
    detectBootControllerType() {
      const page0 = this.readPage(0);
      return detectControllerType(page0);
    }
    // ── Diagnostics ────────────────────────────────────────────────────
    /** Basic integrity verification. */
    verifyIntegrity() {
      if (!this.masterBlock.isValid()) return false;
      const objects = this.objectFile.getObjects();
      for (let i = 0; i < objects.length; i++) {
        const obj = objects[i];
        if (!obj.filePointer || !obj.filePointer.isValid()) continue;
        if (!this.bitFile.isBlockUsed(obj.filePointer.blockId)) return false;
      }
      return true;
    }
    /** Generate a text report about the filesystem. */
    generateReport() {
      const totalPages = this.data.length / NDFS_PAGE_SIZE;
      const usedPages = this.bitFile.calcUsedPages();
      const freePages = this.bitFile.getFreePages();
      const users = this.userFile.getUsers();
      const objects = this.objectFile.getObjects();
      let report = `NDFS Filesystem Report
`;
      report += `======================
`;
      report += `Volume: ${this.masterBlock.directoryName}
`;
      report += `Total pages: ${totalPages}
`;
      report += `Used pages: ${usedPages}
`;
      report += `Free pages: ${freePages}
`;
      report += `Users: ${users.length}
`;
      report += `Files: ${objects.length}

`;
      report += `Users:
`;
      for (let i = 0; i < users.length; i++) {
        const u = users[i];
        report += `  [${u.userIndex}] ${u.userName} - Reserved: ${u.pagesReserved}, Used: ${u.pagesUsed}
`;
      }
      report += `
Files:
`;
      for (let i = 0; i < objects.length; i++) {
        const o = objects[i];
        report += `  ${o.userName}/${o.objectName}:${o.type} - ${o.bytesInFile} bytes (${o.pagesInFile} pages)
`;
      }
      return report;
    }
    // ── XAT (Extended Attribute) support ────────────────────────────
    /**
     * Get XAT properties for a file, or null if not found.
     * @param path - "USERNAME/FILENAME:TYPE" or "FILENAME:TYPE"
     */
    getFileProperties(path) {
      const obj = this.findObject(path);
      if (!obj) return null;
      return objectEntryToXat(obj, this.findHoles(path));
    }
    /**
     * Ascending logical page indices of a file's sparse holes; empty when solid.
     *
     * Contiguous files are solid by construction, so this is only ever non-empty
     * for Indexed and SubIndexed ones.
     * @param path - "USERNAME/FILENAME:TYPE" or "FILENAME:TYPE"
     */
    findHoles(path) {
      const blocks = this.getFileBlocks(path);
      const holes = [];
      for (let i = 0; i < blocks.length; i++) {
        if (blocks[i] === 0) holes.push(i);
      }
      return holes;
    }
    /**
     * Read a file's data along with its XAT properties.
     * @param path - "USERNAME/FILENAME:TYPE" or "FILENAME:TYPE"
     */
    readFileWithProperties(path) {
      const obj = this.findObject(path);
      if (!obj) throw new Error(`File not found: ${path}`);
      const data = this.readObjectData(obj);
      const properties = objectEntryToXat(obj, this.findHoles(path));
      return { data, properties };
    }
    /**
     * Write a file and apply XAT properties to restore metadata.
     * The file is written first, then the XAT properties are applied
     * to the resulting object entry.
     *
     * @param path - "USERNAME/FILENAME:TYPE" or "FILENAME:TYPE"
     * @param data - The raw bytes to write.
     * @param properties - XAT properties to apply after writing.
     */
    writeFileWithProperties(path, data, properties) {
      const recorded = properties[XAT_KEY_HOLES];
      const holes = Array.isArray(recorded) ? recorded : void 0;
      this.writeFile(path, data, "none", holes);
      const obj = this.findObject(path);
      if (obj) {
        if (typeof properties["ndfs.access_bits"] === "number") {
          obj.accessBits = properties["ndfs.access_bits"];
        }
        if (typeof properties["ndfs.file_type"] === "number") {
          obj.fileType = properties["ndfs.file_type"];
        }
        if (typeof properties["ndfs.date_created"] === "number") {
          obj.dateCreated = properties["ndfs.date_created"];
        }
        if (typeof properties["ndfs.last_read_date"] === "number") {
          obj.lastDateRead = properties["ndfs.last_read_date"];
        }
        if (typeof properties["ndfs.last_write_date"] === "number") {
          obj.lastDateWritten = properties["ndfs.last_write_date"];
        }
        this.writeObjectPage(obj.objectIndex);
      }
    }
    // ══════════════════════════════════════════════════════════════════
    //  Private implementation
    // ══════════════════════════════════════════════════════════════════
    // -- SINTRAN initial commands ------------------------------------------
    /**
     * Return the ordered data-block IDs of a file (0 marks a sparse hole).
     *
     * The list is indexed by LOGICAL page, so a hole keeps its own position and
     * the pages after it are not shifted.
     *
     * FIXED 2026-07-30. This used to walk the index for `pagesInFile` slots. That
     * is wrong for a sparse file: `pagesInFile` counts the pages really allocated,
     * while the index is as long as the file's logical extent, holes included.
     * Measured on `(SYSTEM)S3-CONFIG-E01:PROG` in `BIGDISK0-K-103.IMG`:
     * `pagesInFile` is 89, the last used index slot is 98, and slots 54..63 are
     * holes. Walking only 89 slots stopped at 88, dropping the last 10 real pages
     * while still reporting the 10 holes -- 79 real blocks instead of 89, with
     * every page past slot 53 at the wrong offset.
     *
     * Confirmed independently on real hardware: transferring that file between two
     * ND-100s sends 89 messages carrying page numbers 0..53 then 64..98.
     */
    getFileBlocks(path) {
      const obj = this.findObject(path);
      if (!obj) throw new Error(`File not found: ${path}`);
      const blocks = [];
      const fp = obj.filePointer;
      if (!fp || fp.blockId === 0) return blocks;
      const logicalPages = Math.ceil(obj.bytesInFile / NDFS_PAGE_SIZE);
      if (fp.type === 0 /* Contiguous */) {
        for (let i = 0; i < obj.pagesInFile; i++) blocks.push(fp.blockId + i);
      } else if (fp.type === 1 /* Indexed */) {
        const ib = this.readPage(fp.blockId);
        for (let i = 0; i < Math.min(logicalPages, MAX_OBJECT_FILE_POINTERS); i++) {
          blocks.push(BlockPointer.fromBytes(ib, i * 4).blockId);
        }
      } else if (fp.type === 2 /* SubIndexed */) {
        const sib = this.readPage(fp.blockId);
        let remaining = logicalPages;
        for (let si = 0; si < MAX_OBJECT_FILE_POINTERS && remaining > 0; si++) {
          const ip = BlockPointer.fromBytes(sib, si * 4);
          if (ip.blockId === 0) {
            for (let j = 0; j < MAX_OBJECT_FILE_POINTERS && remaining > 0; j++) {
              blocks.push(0);
              remaining--;
            }
            continue;
          }
          const ib = this.readPage(ip.blockId);
          for (let j = 0; j < MAX_OBJECT_FILE_POINTERS && remaining > 0; j++) {
            blocks.push(BlockPointer.fromBytes(ib, j * 4).blockId);
            remaining--;
          }
        }
      }
      return blocks;
    }
    /**
     * Overwrite `data` at file-relative `fileOffset` IN PLACE, touching only the
     * page(s) that overlap. The file's allocation never changes, so this is safe
     * on a large contiguous system file (e.g. SEGFIL0).
     */
    patchFileRegion(path, fileOffset, data) {
      this.ensureWritable();
      if (data.length === 0) return;
      const blocks = this.getFileBlocks(path);
      const end = fileOffset + data.length;
      const startPage = Math.floor(fileOffset / NDFS_PAGE_SIZE);
      const endPage = Math.floor((end - 1) / NDFS_PAGE_SIZE);
      if (endPage >= blocks.length) throw new Error("patch region extends past the file");
      for (let pg = startPage; pg <= endPage; pg++) {
        if (blocks[pg] === 0) throw new Error("patch region overlaps a sparse hole");
        const page = new Uint8Array(this.readPage(blocks[pg]));
        const pageStart = pg * NDFS_PAGE_SIZE;
        const ovStart = Math.max(fileOffset, pageStart);
        const ovEnd = Math.min(end, pageStart + NDFS_PAGE_SIZE);
        page.set(data.subarray(ovStart - fileOffset, ovEnd - fileOffset), ovStart - pageStart);
        this.writePage(blocks[pg], page);
      }
    }
    /** Path (USER/NAME:TYPE) of the SEGFIL0/SEGFIL object, or null. */
    findSegfilPath() {
      for (const obj of this.getObjectEntries()) {
        const name = obj.objectName.toUpperCase();
        if (name === "SEGFIL0" || name === "SEGFIL") {
          const t = (obj.type ?? "").replace(/['\s]+$/, "");
          return t ? `${obj.userName}/${obj.objectName}:${t}` : `${obj.userName}/${obj.objectName}`;
        }
      }
      return null;
    }
    /** Locate and decode the SINTRAN initial-command buffer, or null. */
    readInitialCommands() {
      const path = this.findSegfilPath();
      if (path === null) return null;
      return locate(this.readFile(path));
    }
    /**
     * Replace the initial-command buffer and write it back to SEGFIL0 in place.
     * Returns false when the pack has no locatable buffer.
     */
    writeInitialCommands(commands) {
      this.ensureWritable();
      const path = this.findSegfilPath();
      if (path === null) return false;
      const loc = locate(this.readFile(path));
      if (!loc) return false;
      const { bytes, textLen } = encodeBuffer(commands);
      this.patchFileRegion(path, loc.byteOffset, buildRegionImage(bytes, textLen));
      return true;
    }
    /**
     * Repair a header-corrupted buffer the normal locator can no longer see, by
     * matching the surviving command text. Returns { byteOffset, score } or null
     * when no unambiguous target is found.
     */
    repairInitialCommands(commands) {
      this.ensureWritable();
      const path = this.findSegfilPath();
      if (path === null) return null;
      const target = locateRepairTarget(this.readFile(path));
      if (!target) return null;
      const { bytes, textLen } = encodeBuffer(commands);
      this.patchFileRegion(path, target.byteOffset, buildRegionImage(bytes, textLen));
      return target;
    }
    /** Enumerate every INIBU-containing segment candidate (diagnostic). */
    diagnoseInitialCommands() {
      const path = this.findSegfilPath();
      if (path === null) return [];
      return enumerateCandidates(this.readFile(path));
    }
    /**
     * What could not be read off this image.
     *
     * All three counts are zero on an intact floppy. Any of them above zero
     * means the listing is what survived a damaged one: each lost object page
     * took up to 32 file entries with it, each lost user page took up to 32
     * user names, and a lost bit-file page leaves the pages it covered reading
     * as free. Nothing here says WHICH entries were lost - that cannot be known
     * from the media - only that the picture is incomplete.
     */
    getDamageReport() {
      return {
        objectPages: this.objectFile.unreadablePages,
        userPages: this.userFile.unreadablePages,
        bitFilePages: this.unreadableBitFilePages
      };
    }
    // -- Raw disk pages ----------------------------------------------------
    //
    // The SINTRAN segment tools (sintran-segments.ts) address the pack by DISK page,
    // not through the file system: a segment file's pages come from the kernel's own
    // DBLST table, and segment file 4 is absolute on the pack. These three mirror
    // ndfs_get_total_pages / ndfs_read_disk_page / ndfs_write_disk_page.
    /** Number of whole 2048-byte pages in the image. */
    get totalPages() {
      return Math.floor(this.data.length / NDFS_PAGE_SIZE);
    }
    /** One raw disk page (a copy). Throws past the end of the image. */
    readDiskPage(page) {
      if (page < 0 || page >= this.totalPages) throw new RangeError(`Disk page ${page} out of range`);
      return new Uint8Array(this.readPage(page));
    }
    /** Overwrite one raw disk page. Throws past the end of the image and when `pageData` is not exactly one page. */
    writeDiskPage(page, pageData) {
      this.ensureWritable();
      if (page < 0 || page >= this.totalPages) throw new RangeError(`Disk page ${page} out of range`);
      if (pageData.length !== NDFS_PAGE_SIZE) throw new Error("A disk page is exactly 2048 bytes");
      this.writePage(page, pageData);
    }
    /**
     * Clear the "entered by system N" stamp in the Extended Info Block.
     *
     * The kernel sets flag bit 15 (word 1754B) at ENTER-DIRECTORY (CHDSI) and stores its
     * own SYSNO in word 1755B; a pack that still carries the stamp of another system is
     * refused with error 3203 "DIRECTORY ENTERED BY ANOTHER SYSTEM". This clears the bit,
     * zeroes the system number and rewrites the additive checksum, exactly as
     * ndfs_release_directory in ndfs-c does. Returns the stamp as it was before.
     */
    releaseDirectory() {
      this.ensureWritable();
      const mb = this.masterBlock;
      const wasEntered = mb.isDirectoryEntered;
      const wasSystemNumber = mb.extLastSystemNumber;
      mb.extFlagWord &= ~MasterBlock.EXT_FLAG_ENTERED & 65535;
      mb.extLastSystemNumber = 0;
      const page0 = new Uint8Array(this.readPage(0));
      mb.writeExtendedInfo(page0);
      this.writePage(0, page0);
      mb.extChecksum = mb.extCalculatedChecksum = page0[EXTENDED_INFO_OFFSET] << 8 | page0[EXTENDED_INFO_OFFSET + 1];
      mb.checksumState = "valid" /* Valid */;
      mb.extValid = true;
      return { wasEntered, wasSystemNumber };
    }
    readPage(blockId) {
      const offset = blockId * NDFS_PAGE_SIZE;
      if (offset + NDFS_PAGE_SIZE > this.data.length) {
        throw new Error(`Block ${blockId} out of range`);
      }
      return this.data.subarray(offset, offset + NDFS_PAGE_SIZE);
    }
    writePage(blockId, pageData) {
      const offset = blockId * NDFS_PAGE_SIZE;
      if (offset + NDFS_PAGE_SIZE > this.data.length) {
        throw new Error(`Block ${blockId} out of range`);
      }
      this.data.set(pageData.subarray(0, NDFS_PAGE_SIZE), offset);
    }
    loadStructures() {
      const mb = this.masterBlock;
      const userMap = /* @__PURE__ */ new Map();
      if (mb.userFilePointer && mb.userFilePointer.isValid()) {
        try {
          const indexPage = this.readPage(mb.userFilePointer.blockId);
          this.userFile.loadFromPages(indexPage, (id) => this.readPage(id));
          const users = this.userFile.getUsers();
          for (let i = 0; i < users.length; i++) {
            userMap.set(users[i].userIndex, users[i].userName);
          }
        } catch {
        }
      }
      if (mb.objectFilePointer && mb.objectFilePointer.isValid()) {
        this.objectFile.loadFromPages(mb.objectFilePointer, (id) => this.readPage(id));
        const objects = this.objectFile.getObjects();
        for (let i = 0; i < objects.length; i++) {
          const name = userMap.get(objects[i].userIndex);
          if (name) objects[i].userName = name;
        }
      }
      if (mb.bitFilePointer && mb.bitFilePointer.isValid()) {
        const totalPages = this.data.length / NDFS_PAGE_SIZE;
        this.bitFile.initialize(totalPages);
        this.bitFile.bitAddress = mb.bitFilePointer.blockId;
        if (mb.extValid && mb.extPagesAvailable > 0 && mb.extPagesAvailable <= totalPages) {
          this.bitFile.allocCeiling = mb.extPagesAvailable;
        }
        const bitmapBytes = Math.ceil(totalPages / 8) + 1 & ~1;
        const bitmapPages = _NdfsFileSystem.bitFileDiskPages(mb, totalPages);
        const bitmapData = new Uint8Array(Math.max(bitmapPages * NDFS_PAGE_SIZE, bitmapBytes));
        for (let i = 0; i < bitmapPages; i++) {
          try {
            const page = this.readPage(mb.bitFilePointer.blockId + i);
            bitmapData.set(page, i * NDFS_PAGE_SIZE);
          } catch {
            this.unreadableBitFilePages++;
          }
        }
        this.bitFile.loadBitmap(bitmapData.subarray(0, bitmapBytes));
      }
    }
    /**
     * Pages the bit file occupies on disk: ceil(capacity / 16384), the capacity being the declared
     * directory size when a valid Extended Info Block gives it, else the device length.
     */
    static bitFileDiskPages(mb, totalPages) {
      let basis = totalPages;
      if (mb.extValid && mb.extPagesAvailable > 0 && mb.extPagesAvailable <= totalPages) {
        basis = mb.extPagesAvailable;
      }
      const bitmapBytes = Math.ceil(basis / 8) + 1 & ~1;
      return Math.ceil(bitmapBytes / NDFS_PAGE_SIZE);
    }
    /**
     * Index and sub-index blocks that belong to `obj`: none for a contiguous file, one for an
     * Indexed file, the top block plus one per valid slot for a SubIndexed file. SINTRAN charges
     * them to the owner like data pages (docs/NDFS-ALLOCATION-RULES.md section 7).
     */
    countIndexBlocksForObject(obj) {
      if (!obj.filePointer || obj.filePointer.blockId === 0) return 0;
      if (obj.filePointer.type === 1 /* Indexed */) return 1;
      if (obj.filePointer.type === 2 /* SubIndexed */) {
        const subIndexPage = this.readPage(obj.filePointer.blockId);
        let count = 1;
        for (let si = 0; si < MAX_OBJECT_FILE_POINTERS; si++) {
          if (BlockPointer.fromBytes(subIndexPage, si * 4).isValid()) count++;
        }
        return count;
      }
      return 0;
    }
    /** Pages SINTRAN charges to the owner for one file: real data pages + index blocks. */
    countChargedPagesForObject(obj) {
      return this.countRealDataPagesInList(this.resolveDataPointers(obj)) + this.countIndexBlocksForObject(obj);
    }
    /**
     * Object data pages that belong to one user: the valid pointers in the user's 8 slots of the
     * object index (slot = user*8 .. user*8+7, in the user's group of 64). Each is charged to the user.
     */
    countUserObjectPages(userIndex) {
      const mb = this.masterBlock;
      if (!mb.objectFilePointer || !mb.objectFilePointer.isValid()) return 0;
      const group = Math.floor(userIndex / USERS_PER_INDEX_BLOCK);
      const first = userIndex % USERS_PER_INDEX_BLOCK * PAGES_PER_OBJECT_BLOCK;
      let indexPage;
      if (mb.objectFilePointer.type === 1 /* Indexed */) {
        if (group !== 0) return 0;
        indexPage = this.readPage(mb.objectFilePointer.blockId);
      } else if (mb.objectFilePointer.type === 2 /* SubIndexed */) {
        const subPage = this.readPage(mb.objectFilePointer.blockId);
        const gp = BlockPointer.fromBytes(subPage, group * 4);
        if (!gp.isValid()) return 0;
        indexPage = this.readPage(gp.blockId);
      } else {
        return 0;
      }
      let count = 0;
      for (let k = 0; k < PAGES_PER_OBJECT_BLOCK; k++) {
        if (BlockPointer.fromBytes(indexPage, (first + k) * 4).isValid()) count++;
      }
      return count;
    }
    readObjectData(obj) {
      if (!obj.filePointer || obj.filePointer.blockId === 0) {
        return new Uint8Array(0);
      }
      const result = new Uint8Array(obj.bytesInFile);
      let bytesRead = 0;
      if (obj.filePointer.type === 0 /* Contiguous */) {
        for (let i = 0; i < obj.pagesInFile && bytesRead < obj.bytesInFile; i++) {
          const page = this.readPage(obj.filePointer.blockId + i);
          const toCopy = Math.min(NDFS_PAGE_SIZE, obj.bytesInFile - bytesRead);
          result.set(page.subarray(0, toCopy), bytesRead);
          bytesRead += toCopy;
        }
      } else if (obj.filePointer.type === 1 /* Indexed */) {
        bytesRead = this.readIndexedData(obj.filePointer.blockId, obj, result);
      } else if (obj.filePointer.type === 2 /* SubIndexed */) {
        bytesRead = this.readSubIndexedData(obj.filePointer.blockId, obj, result);
      }
      return result;
    }
    readIndexedData(indexBlockId, obj, result) {
      const indexPage = this.readPage(indexBlockId);
      let bytesRead = 0;
      for (let i = 0; i < MAX_OBJECT_FILE_POINTERS && bytesRead < obj.bytesInFile; i++) {
        const ptr = BlockPointer.fromBytes(indexPage, i * 4);
        if (ptr.blockId === 0) {
          const toCopy = Math.min(NDFS_PAGE_SIZE, obj.bytesInFile - bytesRead);
          bytesRead += toCopy;
        } else {
          const page = this.readPage(ptr.blockId);
          const toCopy = Math.min(NDFS_PAGE_SIZE, obj.bytesInFile - bytesRead);
          result.set(page.subarray(0, toCopy), bytesRead);
          bytesRead += toCopy;
        }
      }
      return bytesRead;
    }
    readSubIndexedData(subIndexBlockId, obj, result) {
      const subIndexPage = this.readPage(subIndexBlockId);
      let bytesRead = 0;
      for (let si = 0; si < MAX_OBJECT_FILE_POINTERS && bytesRead < obj.bytesInFile; si++) {
        const indexPtr = BlockPointer.fromBytes(subIndexPage, si * 4);
        bytesRead = si * MAX_OBJECT_FILE_POINTERS * NDFS_PAGE_SIZE;
        if (bytesRead >= obj.bytesInFile) break;
        if (!indexPtr.isValid()) continue;
        const indexPage = this.readPage(indexPtr.blockId);
        for (let i = 0; i < MAX_OBJECT_FILE_POINTERS && bytesRead < obj.bytesInFile; i++) {
          const dataPtr = BlockPointer.fromBytes(indexPage, i * 4);
          if (dataPtr.blockId === 0) {
            const toCopy = Math.min(NDFS_PAGE_SIZE, obj.bytesInFile - bytesRead);
            bytesRead += toCopy;
          } else {
            const page = this.readPage(dataPtr.blockId);
            const toCopy = Math.min(NDFS_PAGE_SIZE, obj.bytesInFile - bytesRead);
            result.set(page.subarray(0, toCopy), bytesRead);
            bytesRead += toCopy;
          }
        }
      }
      return bytesRead;
    }
    /**
     * Allocate blocks and write file data to disk.
     * Returns { topBlockId, pointerType, indexBlocksUsed } describing the allocation.
     * Supports indexed (<=512 pages) and sub-indexed (>512 pages) layouts.
     */
    allocateAndWriteData(fileData, dataPages, holes) {
      const useSubIndexed = dataPages > MAX_OBJECT_FILE_POINTERS;
      if (!useSubIndexed) {
        const indexBlockId = this.bitFile.findFreeHint();
        if (indexBlockId < 0) throw new Error("No free blocks for index block");
        this.bitFile.markBlockUsed(indexBlockId);
        const indexPage = new Uint8Array(NDFS_PAGE_SIZE);
        for (let i = 0; i < dataPages; i++) {
          this.writeDataPageToIndex(fileData, i, indexPage, i, holes);
        }
        this.writePage(indexBlockId, indexPage);
        return { topBlockId: indexBlockId, pointerType: 1 /* Indexed */, indexBlocksUsed: 1 };
      }
      const subIndexBlockId = this.bitFile.findFreeHint();
      if (subIndexBlockId < 0) throw new Error("No free blocks for sub-index block");
      this.bitFile.markBlockUsed(subIndexBlockId);
      const subIndexPage = new Uint8Array(NDFS_PAGE_SIZE);
      const numIndexBlocks = Math.ceil(dataPages / MAX_OBJECT_FILE_POINTERS);
      let indexBlocksUsed = 1;
      for (let si = 0; si < numIndexBlocks; si++) {
        const idxBlockId = this.bitFile.findFreeHint();
        if (idxBlockId < 0) throw new Error("No free blocks for index block");
        this.bitFile.markBlockUsed(idxBlockId);
        indexBlocksUsed++;
        const idxPtr = new BlockPointer(idxBlockId, 0 /* Contiguous */);
        idxPtr.toBytes(subIndexPage, si * 4);
        const indexPage = new Uint8Array(NDFS_PAGE_SIZE);
        const startPage = si * MAX_OBJECT_FILE_POINTERS;
        const endPage = Math.min(startPage + MAX_OBJECT_FILE_POINTERS, dataPages);
        for (let i = startPage; i < endPage; i++) {
          this.writeDataPageToIndex(fileData, i, indexPage, i - startPage, holes);
        }
        this.writePage(idxBlockId, indexPage);
      }
      this.writePage(subIndexBlockId, subIndexPage);
      return { topBlockId: subIndexBlockId, pointerType: 2 /* SubIndexed */, indexBlocksUsed };
    }
    /**
     * Write a single data page and store its pointer in an index page.
     *
     * A page becomes a sparse hole ONLY when `holes` names it. What the page
     * contains never decides it.
     *
     * It used to: any page that was entirely zero and filled a whole page was
     * silently made a hole. That was wrong in a way this library could not see,
     * because reading such a file back returns the same bytes either way.
     * SINTRAN is not so forgiving -- READ-BI and READ-PROGFILE stop at a hole
     * with
     *
     *     NO SUCH PAGE
     *     ERROR IN ACCESSING INPUT FILE
     *
     * so a :BPUN or :PROG copied onto a pack that way is a file the machine
     * refuses to load. Measured on a SINTRAN III VSX-K pack 2026-08-18: the
     * (TCP-IP)TCP-SER-B0..B3-B05:BPUN PIOC bank images arrived with 0/48/62/53
     * invented holes, and banks 1-3 all failed with NO SUCH PAGE while bank 0
     * (which had no all-zero page) loaded. The same files on genuine ND media
     * have no holes at all -- a 128 KB bank dump is fully allocated even where
     * the bank is empty.
     *
     * Holes are still supported; they just have to be declared, which is what
     * the XAT sidecar's "ndfs.holes" records them for.
     */
    writeDataPageToIndex(fileData, dataPageIndex, indexPage, slotInIndex, holes) {
      const pageOffset = dataPageIndex * NDFS_PAGE_SIZE;
      const pageEnd = Math.min(pageOffset + NDFS_PAGE_SIZE, fileData.length);
      const pageSlice = fileData.subarray(pageOffset, pageEnd);
      if (holes && holes.has(dataPageIndex)) {
        writeUint32BE(indexPage, slotInIndex * 4, 0);
      } else {
        const dataBlockId = this.bitFile.findFreeDataBlock();
        if (dataBlockId < 0) throw new Error("No free blocks for data");
        this.bitFile.markBlockUsed(dataBlockId);
        const dataPage = new Uint8Array(NDFS_PAGE_SIZE);
        dataPage.set(pageSlice);
        this.writePage(dataBlockId, dataPage);
        const dataPtr = new BlockPointer(dataBlockId, 0 /* Contiguous */);
        dataPtr.toBytes(indexPage, slotInIndex * 4);
      }
    }
    /**
     * Ensure the object-file directory data page holding `objectIndex` exists,
     * allocating and linking it on demand (SINTRAN/RetroCore do this so each
     * user's region grows as needed). The page index in the object-file index
     * block is objectIndex/32; for user U that maps to slots U*8..U*8+7.
     */
    ensureObjectDirPage(objectIndex) {
      const mb = this.masterBlock;
      if (!mb.objectFilePointer || !mb.objectFilePointer.isValid()) return;
      const pageIdx = Math.floor(objectIndex / ENTRIES_PER_PAGE);
      if (mb.objectFilePointer.type === 1 /* Indexed */ && pageIdx < MAX_OBJECT_FILE_POINTERS) {
        this.ensureObjectDirPageInGroup(mb.objectFilePointer.blockId, pageIdx, pageIdx);
        return;
      }
      if (mb.objectFilePointer.type === 1 /* Indexed */) {
        const oldIndexBlockId = mb.objectFilePointer.blockId;
        const subIndexBlock = this.bitFile.findFreeHint();
        if (subIndexBlock < 0) throw new Error("No free block for object-file sub-index conversion");
        this.bitFile.markBlockUsed(subIndexBlock);
        const subIndexBuffer = new Uint8Array(NDFS_PAGE_SIZE);
        new BlockPointer(oldIndexBlockId, 0 /* Contiguous */).toBytes(subIndexBuffer, 0);
        this.writePage(subIndexBlock, subIndexBuffer);
        mb.objectFilePointer = new BlockPointer(subIndexBlock, 2 /* SubIndexed */);
        this.persistMasterBlock();
      }
      const subIdx = Math.floor(pageIdx / MAX_OBJECT_FILE_POINTERS);
      const innerIdx = pageIdx % MAX_OBJECT_FILE_POINTERS;
      const subPage = this.readPage(mb.objectFilePointer.blockId);
      let subPtr = BlockPointer.fromBytes(subPage, subIdx * 4);
      if (!subPtr.isValid()) {
        const ib = this.bitFile.findFreeHint();
        if (ib < 0) throw new Error("No free block for object-file group index page");
        this.bitFile.markBlockUsed(ib);
        this.writePage(ib, new Uint8Array(NDFS_PAGE_SIZE));
        new BlockPointer(ib, 0 /* Contiguous */).toBytes(subPage, subIdx * 4);
        this.writePage(mb.objectFilePointer.blockId, subPage);
        subPtr = new BlockPointer(ib, 0 /* Contiguous */);
      }
      this.ensureObjectDirPageInGroup(subPtr.blockId, innerIdx, pageIdx);
    }
    /**
     * Ensure the directory data page at `pageIdx` within a single Indexed block
     * (either the object file's top-level block, or one SubIndexed group's own
     * index block) exists, allocating and linking it on demand.
     */
    ensureObjectDirPageInGroup(indexBlockId, pageIdx, globalPageIdx) {
      const indexPage = this.readPage(indexBlockId);
      const ptr = BlockPointer.fromBytes(indexPage, pageIdx * 4);
      if (ptr.isValid()) return;
      const blk = this.bitFile.findFreeHint();
      if (blk < 0) throw new Error("No free blocks for object directory page");
      this.bitFile.markBlockUsed(blk);
      const ownerUser = Math.floor(globalPageIdx / PAGES_PER_INDEX_BLOCK) * USERS_PER_INDEX_BLOCK + Math.floor(globalPageIdx % PAGES_PER_INDEX_BLOCK / PAGES_PER_OBJECT_BLOCK);
      const owner = this.userFile.getUser(ownerUser);
      if (owner) owner.pagesUsed++;
      this.writePage(blk, new Uint8Array(NDFS_PAGE_SIZE));
      new BlockPointer(blk, 0 /* Contiguous */).toBytes(indexPage, pageIdx * 4);
      this.writePage(indexBlockId, indexPage);
    }
    /**
     * Ensure the UserFile directory data page holding `userIndex` exists,
     * allocating and linking it on demand. Mirrors ensureObjectDirPage()'s
     * Indexed-branch logic, but the UserFile index block is always a plain
     * Indexed structure (max 256 users fits in a single 512-pointer index
     * block, per docs\NDFS-FORMAT.md's "User File | Indexed (01)" table), so
     * there is no SubIndexed case to handle here.
     */
    ensureUserDirPage(userIndex) {
      const mb = this.masterBlock;
      if (!mb.userFilePointer || !mb.userFilePointer.isValid()) return;
      const pageIdx = Math.floor(userIndex / ENTRIES_PER_PAGE);
      if (pageIdx >= MAX_USER_FILE_POINTERS) return;
      const indexPage = this.readPage(mb.userFilePointer.blockId);
      const ptr = BlockPointer.fromBytes(indexPage, pageIdx * 4);
      if (ptr.isValid()) return;
      const blk = this.bitFile.findFreeHint();
      if (blk < 0) throw new Error("No free blocks for user directory page");
      this.bitFile.markBlockUsed(blk);
      this.writePage(blk, new Uint8Array(NDFS_PAGE_SIZE));
      new BlockPointer(blk, 0 /* Contiguous */).toBytes(indexPage, pageIdx * 4);
      this.writePage(mb.userFilePointer.blockId, indexPage);
    }
    createNewFile(objectName, fileType, user, fileData, holes, accessBits) {
      let dataPages = Math.ceil(fileData.length / NDFS_PAGE_SIZE);
      if (dataPages === 0) dataPages = 1;
      const slot = this.allocateUserObjectSlot(user);
      this.ensureObjectDirPage(slot);
      const { topBlockId, pointerType, indexBlocksUsed } = this.allocateAndWriteData(fileData, dataPages, holes);
      const entry = new ObjectEntry();
      entry.objectIndex = slot;
      entry.objectName = objectName.toUpperCase().substring(0, NDFS_NAME_MAX);
      entry.type = fileType.toUpperCase().substring(0, NDFS_TYPE_MAX);
      entry.userIndex = user.userIndex;
      entry.fileNumber = computeFileNumber(entry.objectIndex, entry.userIndex);
      entry.userName = user.userName;
      entry.pagesInFile = this.countRealDataPages(fileData, holes);
      entry.bytesInFile = fileData.length > 0 ? fileData.length : 1;
      entry.filePointer = new BlockPointer(topBlockId, pointerType);
      entry.accessBits = accessBits !== void 0 ? accessBits & 32767 : user.defaultFileAccess ? user.defaultFileAccess & 32767 : ACCESS_DEFAULT;
      entry.fileTypeFlags = pointerType === 0 /* Contiguous */ ? FT_CONTIGUOUS : FT_INDEXED;
      entry.diskObjectIndex = entry.objectIndex;
      entry.nextVersion = entry.objectIndex;
      entry.prevVersion = entry.objectIndex;
      this.objectFile.addObject(entry);
      user.pagesUsed += this.countRealDataPages(fileData, holes) + indexBlocksUsed;
      this.writeObjectPage(entry.objectIndex);
      this.writeUserPage(user.userIndex);
      this.writeBitFile();
    }
    /**
     * Create an empty contiguous file occupying a fixed run of `pages` pages.
     *
     * This is SINTRAN's `@CREATE-FILE name pages` -- the form that produces a file the
     * machine reports as CONTINUOUS FILE. Every page is allocated up front and the pages
     * are consecutive on the pack, but the file itself is created empty.
     *
     * The reservation is fixed for the life of the file. A later write of more than
     * `pages` pages throws instead of growing the file or converting it to an indexed one,
     * because the pages following the run belong to other files and cannot be claimed --
     * SINTRAN cannot grow a continuous file either.
     *
     * @param path  "USERNAME/FILENAME:TYPE" or "FILENAME:TYPE".
     * @param pages Number of pages to reserve. Must be at least 1.
     */
    createContiguousFile(path, pages) {
      this.ensureWritable();
      if (!Number.isInteger(pages) || pages < 1) {
        throw new Error("A contiguous file needs at least one page");
      }
      const { userName, objectName, fileType } = this.parsePath(path);
      if (!objectName) throw new Error("Invalid path: filename required");
      const user = this.resolveUser(userName);
      if (!user) throw new Error(`User not found: ${userName || "(default)"}`);
      if (this.objectFile.findObject(objectName, user.userName, fileType)) {
        throw new Error(`File already exists: ${path}`);
      }
      const availableToUser = user.pagesReserved - user.pagesUsed;
      if (availableToUser < pages) {
        const expansion = pages - availableToUser;
        const freeOnDisk = this.bitFile.getFreePages();
        if (freeOnDisk < expansion) {
          throw new Error(
            `Insufficient disk space: need ${expansion} more pages for the quota, only ${freeOnDisk} available`
          );
        }
        user.pagesReserved += expansion;
      }
      const slot = this.allocateUserObjectSlot(user);
      this.ensureObjectDirPage(slot);
      const startBlock = pages === 1 ? this.bitFile.findFreeDataBlock() : this.bitFile.findFreeBlockRange(pages);
      if (startBlock < 0) {
        throw new Error(`No contiguous run of ${pages} free pages is available on this pack`);
      }
      this.bitFile.allocateBlocks(startBlock, pages);
      const emptyPage = new Uint8Array(NDFS_PAGE_SIZE);
      for (let i = 0; i < pages; i++) {
        this.writePage(startBlock + i, emptyPage);
      }
      const entry = new ObjectEntry();
      entry.objectIndex = slot;
      entry.objectName = objectName.toUpperCase().substring(0, NDFS_NAME_MAX);
      entry.type = fileType.toUpperCase().substring(0, NDFS_TYPE_MAX);
      entry.userIndex = user.userIndex;
      entry.fileNumber = computeFileNumber(entry.objectIndex, entry.userIndex);
      entry.userName = user.userName;
      entry.pagesInFile = pages;
      entry.bytesInFile = 0;
      entry.filePointer = new BlockPointer(startBlock, 0 /* Contiguous */);
      entry.accessBits = ACCESS_DEFAULT;
      entry.fileTypeFlags = FT_CONTIGUOUS;
      entry.diskObjectIndex = entry.objectIndex;
      entry.nextVersion = entry.objectIndex;
      entry.prevVersion = entry.objectIndex;
      this.objectFile.addObject(entry);
      user.pagesUsed += pages;
      this.writeObjectPage(entry.objectIndex);
      this.writeUserPage(user.userIndex);
      this.writeBitFile();
      this.persistMasterBlock();
    }
    /**
     * Write into an existing contiguous file, in place and within its reservation.
     *
     * The run is never reallocated, so unlike the indexed path this neither frees nor
     * claims blocks, and the user's page count does not move: the pages were charged at
     * creation and stay charged until the file is deleted.
     */
    updateExistingContiguousFile(existing, fileData) {
      const reservedPages = existing.pagesInFile;
      const neededPages = Math.ceil(fileData.length / NDFS_PAGE_SIZE);
      if (neededPages > reservedPages) {
        throw new Error(
          `Cannot write ${fileData.length} bytes (${neededPages} pages) to contiguous file '${existing.objectName}': it reserved ${reservedPages} pages and a contiguous file cannot grow.`
        );
      }
      if (!existing.filePointer || existing.filePointer.blockId === 0) {
        throw new Error(`Contiguous file '${existing.objectName}' has no allocated run`);
      }
      const startBlock = existing.filePointer.blockId;
      for (let i = 0; i < reservedPages; i++) {
        const page = new Uint8Array(NDFS_PAGE_SIZE);
        const offset = i * NDFS_PAGE_SIZE;
        if (offset < fileData.length) {
          page.set(fileData.subarray(offset, Math.min(offset + NDFS_PAGE_SIZE, fileData.length)));
        }
        this.writePage(startBlock + i, page);
      }
      existing.bytesInFile = fileData.length;
      this.writeObjectPage(existing.objectIndex);
    }
    updateExistingFile(existing, user, fileData, holes) {
      if ((existing.fileTypeFlags & FT_CONTIGUOUS) !== 0) {
        this.updateExistingContiguousFile(existing, fileData);
        return;
      }
      const oldRealPages = this.countChargedPagesForObject(existing);
      this.freeFileBlocks(existing);
      user.pagesUsed = user.pagesUsed >= oldRealPages ? user.pagesUsed - oldRealPages : 0;
      let dataPages = Math.ceil(fileData.length / NDFS_PAGE_SIZE);
      if (dataPages === 0) dataPages = 1;
      const { topBlockId, pointerType, indexBlocksUsed } = this.allocateAndWriteData(fileData, dataPages, holes);
      existing.pagesInFile = this.countRealDataPages(fileData, holes);
      existing.bytesInFile = fileData.length > 0 ? fileData.length : 1;
      existing.filePointer = new BlockPointer(topBlockId, pointerType);
      user.pagesUsed += this.countRealDataPages(fileData, holes) + indexBlocksUsed;
      this.writeObjectPage(existing.objectIndex);
      this.writeUserPage(user.userIndex);
      this.writeBitFile();
    }
    freeFileBlocks(obj) {
      if (!obj.filePointer || obj.filePointer.blockId === 0) return;
      if (obj.filePointer.type === 0 /* Contiguous */) {
        this.bitFile.freeBlocks(obj.filePointer.blockId, obj.pagesInFile);
        return;
      }
      const dataPointers = this.resolveDataPointers(obj);
      for (let i = 0; i < dataPointers.length; i++) {
        if (dataPointers[i].blockId > 0) {
          this.bitFile.markBlockFree(dataPointers[i].blockId);
        }
      }
      if (obj.filePointer.type === 1 /* Indexed */) {
        this.bitFile.markBlockFree(obj.filePointer.blockId);
      } else if (obj.filePointer.type === 2 /* SubIndexed */) {
        const subIndexPage = this.readPage(obj.filePointer.blockId);
        for (let si = 0; si < MAX_OBJECT_FILE_POINTERS; si++) {
          const indexPtr = BlockPointer.fromBytes(subIndexPage, si * 4);
          if (!indexPtr.isValid()) continue;
          this.bitFile.markBlockFree(indexPtr.blockId);
        }
        this.bitFile.markBlockFree(obj.filePointer.blockId);
      }
    }
    /**
     * Resolve a file's real data-block pointers into a flat list, one entry per
     * logical data page — excludes the index/sub-index structural blocks
     * entirely. Sparse holes report blockId===0 (BlockPointer.isValid() false),
     * matching writeDataPageToIndex()'s sparse encoding. Used both to free real
     * data blocks (freeFileBlocks) and to count real (non-sparse) pages for
     * user quota accounting (countRealDataPagesInList).
     */
    resolveDataPointers(obj) {
      const pointers = [];
      if (!obj.filePointer || obj.filePointer.blockId === 0) return pointers;
      if (obj.filePointer.type === 0 /* Contiguous */) {
        for (let i = 0; i < obj.pagesInFile; i++) {
          pointers.push(new BlockPointer(obj.filePointer.blockId + i, 0 /* Contiguous */));
        }
      } else if (obj.filePointer.type === 1 /* Indexed */) {
        const indexPage = this.readPage(obj.filePointer.blockId);
        for (let i = 0; i < obj.pagesInFile && i < MAX_OBJECT_FILE_POINTERS; i++) {
          pointers.push(BlockPointer.fromBytes(indexPage, i * 4));
        }
      } else if (obj.filePointer.type === 2 /* SubIndexed */) {
        const subIndexPage = this.readPage(obj.filePointer.blockId);
        let pageCount = 0;
        for (let si = 0; si < MAX_OBJECT_FILE_POINTERS && pageCount < obj.pagesInFile; si++) {
          const indexPtr = BlockPointer.fromBytes(subIndexPage, si * 4);
          if (!indexPtr.isValid()) continue;
          const indexPage = this.readPage(indexPtr.blockId);
          for (let i = 0; i < MAX_OBJECT_FILE_POINTERS && pageCount < obj.pagesInFile; i++) {
            pointers.push(BlockPointer.fromBytes(indexPage, i * 4));
            pageCount++;
          }
        }
      }
      return pointers;
    }
    /**
     * Count how many of a file's logical pages are NOT sparse holes — i.e. how
     * many pages writeDataPageToIndex() will actually allocate a real disk
     * block for. User quota (pagesUsed) must track only real disk consumption:
     * the logical page count counts sparse holes as if they consumed space,
     * and the index/sub-index structural blocks are filesystem overhead, not
     * user data.
     */
    countRealDataPages(data, holes) {
      let filePages = Math.ceil(data.length / NDFS_PAGE_SIZE);
      if (filePages === 0) filePages = 1;
      let realPages = 0;
      for (let i = 0; i < filePages; i++) {
        if (!(holes && holes.has(i))) realPages++;
      }
      return realPages;
    }
    /**
     * Count real (non-sparse) data-block pointers in an already-resolved block
     * list, as returned by resolveDataPointers(). Sparse holes report
     * blockId===0, matching writeDataPageToIndex()'s sparse encoding.
     */
    countRealDataPagesInList(pointers) {
      let count = 0;
      for (let i = 0; i < pointers.length; i++) {
        if (pointers[i].blockId > 0) count++;
      }
      return count;
    }
    /**
     * Persist all three structures to the image buffer.
     * Order: BitFile -> UserFile -> ObjectFile (matching C# reference).
     */
    // NDFS writes are immediate and surgical (matching RetroCommander/RetroCore):
    // a mutation rewrites ONLY the block(s) it touched, never the whole
    // filesystem. Each helper rebuilds a single 2048-byte page from the
    // in-memory model; rebuilding zero-filled also clears freed slots so a
    // deleted file/user does not reappear on reload.
    /** Write the BitFile allocation bitmap (small, contiguous). */
    writeBitFile() {
      const mb = this.masterBlock;
      if (!mb.bitFilePointer || !mb.bitFilePointer.isValid()) return;
      const pages = this.bitFile.toPageBuffers(
        _NdfsFileSystem.bitFileDiskPages(mb, this.bitFile.totalPages)
      );
      for (let i = 0; i < pages.length; i++) {
        this.writePage(mb.bitFilePointer.blockId + i, pages[i]);
      }
      this.persistMasterBlock();
    }
    /**
     * Rewrite only the 32-byte master block region of page 0 with the current
     * free-page count from the live bit file. Must NOT disturb the adjacent
     * Extended Info Block (page 0 offset 0x07D0) or its checksum -- RetroCore
     * (the golden reference) never rewrites that checksum, and
     * MasterBlock.writeToBytes() only clears/writes its own 32-byte region
     * starting at MASTER_BLOCK_OFFSET (0x07E0), so this is safe.
     */
    persistMasterBlock() {
      const total = this.bitFile.totalPages;
      const cap = this.bitFile.allocCeiling || total;
      const bitmapPages = _NdfsFileSystem.bitFileDiskPages(this.masterBlock, total);
      const avail = Math.max(0, cap - bitmapPages - 4);
      let reserved = 0;
      for (const u of this.userFile.getUsers()) reserved += u.pagesReserved;
      this.masterBlock.unreservedPages = Math.max(0, avail - reserved);
      const page0 = this.readPage(0);
      this.masterBlock.writeToBytes(page0);
      this.writePage(0, page0);
    }
    /** Write only the UserFile data page holding `userIndex`. */
    writeUserPage(userIndex) {
      const mb = this.masterBlock;
      if (!mb.userFilePointer || !mb.userFilePointer.isValid()) return;
      const pageIndex = Math.floor(userIndex / ENTRIES_PER_PAGE);
      if (pageIndex >= MAX_USER_FILE_POINTERS) return;
      const indexPage = this.readPage(mb.userFilePointer.blockId);
      const ptr = BlockPointer.fromBytes(indexPage, pageIndex * 4);
      if (!ptr.isValid()) return;
      this.writePage(ptr.blockId, this.userFile.toDataPage(pageIndex));
    }
    /** Resolve the on-disk data block backing ObjectFile page `pageIndex`. */
    objectPageBlock(pageIndex) {
      const mb = this.masterBlock;
      if (!mb.objectFilePointer || !mb.objectFilePointer.isValid()) return null;
      if (mb.objectFilePointer.type === 1 /* Indexed */) {
        if (pageIndex >= MAX_OBJECT_FILE_POINTERS) return null;
        const indexPage = this.readPage(mb.objectFilePointer.blockId);
        const ptr = BlockPointer.fromBytes(indexPage, pageIndex * 4);
        return ptr.isValid() ? ptr.blockId : null;
      }
      if (mb.objectFilePointer.type === 2 /* SubIndexed */) {
        const subIdx = Math.floor(pageIndex / MAX_OBJECT_FILE_POINTERS);
        const innerIdx = pageIndex % MAX_OBJECT_FILE_POINTERS;
        const subIndexPage = this.readPage(mb.objectFilePointer.blockId);
        const subPtr = BlockPointer.fromBytes(subIndexPage, subIdx * 4);
        if (!subPtr.isValid()) return null;
        const innerIndexPage = this.readPage(subPtr.blockId);
        const dataPtr = BlockPointer.fromBytes(innerIndexPage, innerIdx * 4);
        return dataPtr.isValid() ? dataPtr.blockId : null;
      }
      return null;
    }
    /**
     * Write only the ObjectFile data page holding `objectIndex`.
     * Rebuilt zero-filled, which clears any slot freed by a delete.
     */
    writeObjectPage(objectIndex) {
      const pageIndex = Math.floor(objectIndex / ENTRIES_PER_PAGE);
      const dataBlock = this.objectPageBlock(pageIndex);
      if (dataBlock === null) return;
      this.writePage(dataBlock, this.objectFile.toDataPage(pageIndex));
    }
    findObject(path) {
      const { userName, objectName, fileType } = this.parsePath(path);
      const searchName = objectName ? fileType ? `${objectName}:${fileType}` : objectName : "";
      const objects = this.objectFile.getObjects();
      for (let i = 0; i < objects.length; i++) {
        const o = objects[i];
        if (userName && o.userName.toUpperCase() !== userName.toUpperCase()) continue;
        const fullName = o.type ? `${o.objectName}:${o.type}` : o.objectName;
        if (fullName.toUpperCase() === searchName.toUpperCase()) return o;
        if (!fileType && o.objectName.toUpperCase() === objectName.toUpperCase()) return o;
      }
      return null;
    }
    parsePath(path) {
      const normalized = path.replace(/^\/+|\/+$/g, "");
      const parts = normalized.split("/");
      let userName = "";
      let fileNamePart = "";
      if (parts.length >= 2) {
        userName = parts[0];
        fileNamePart = parts.slice(1).join("/");
      } else {
        fileNamePart = parts[0];
      }
      let objectName = fileNamePart;
      let fileType = "";
      const colonIdx = fileNamePart.indexOf(":");
      if (colonIdx >= 0) {
        objectName = fileNamePart.substring(0, colonIdx);
        fileType = fileNamePart.substring(colonIdx + 1);
      } else {
        const dotIdx = fileNamePart.lastIndexOf(".");
        if (dotIdx >= 0) {
          objectName = fileNamePart.substring(0, dotIdx);
          fileType = fileNamePart.substring(dotIdx + 1);
        }
      }
      return { userName, objectName, fileType };
    }
    resolveUser(userName) {
      if (userName) {
        return this.userFile.findUser(userName);
      }
      const users = this.userFile.getUsers();
      return users.length > 0 ? users[0] : null;
    }
    ensureWritable() {
      if (this.readOnly) {
        throw new Error("Filesystem is read-only");
      }
    }
  };
  return __toCommonJS(index_exports);
})();
