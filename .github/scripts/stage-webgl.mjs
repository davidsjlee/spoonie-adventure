#!/usr/bin/env node
// Copy a Unity WebGL player into the filenames pretty-in-pain-studio serves.
// Unity names the export from the product name and writes gzip payloads itself.
// This script renames those files and refuses a second layer of gzip.

import { mkdirSync, readFileSync, readdirSync, writeFileSync } from "node:fs";
import path from "node:path";
import { deflateRawSync } from "node:zlib";

const GZIP_MAGIC = Buffer.from([0x1f, 0x8b]);
const FILE_MAP = [
  [".loader.js", "game.loader.js"],
  [".framework.js.gz", "game.framework.js.gz"],
  [".wasm.gz", "game.wasm.gz"],
  [".data.gz", "game.data.gz"],
];

const buildRootArg = process.argv[2];
const stagingArg = process.argv[3];
if (!buildRootArg || !stagingArg || process.argv.length !== 4) {
  console.error("usage: stage-webgl.mjs <build-root> <staging-dir>");
  process.exit(1);
}

const buildRoot = path.resolve(buildRootArg);
const staging = path.resolve(stagingArg);
if (!directoryExists(buildRoot)) {
  fail(`Build root not found: ${buildRoot}`);
}
if (isInside(buildRoot, staging) || isInside(staging, buildRoot)) {
  fail("staging dir must be outside the build root");
}

const loaders = walk(buildRoot).filter(
  (file) =>
    file.endsWith(".loader.js") && !file.split(path.sep).includes("TemplateData"),
);
if (loaders.length !== 1) {
  const listing = walk(buildRoot).join("\n");
  fail(
    `Expected one Unity loader under ${buildRoot}, found ${loaders.length}.\n${listing}`,
  );
}

const buildDir = path.dirname(loaders[0]);
const playerDir = path.dirname(buildDir);
mkdirSync(staging, { recursive: true });

for (const [suffix, destName] of FILE_MAP) {
  const matches = readdirSync(buildDir)
    .map((name) => path.join(buildDir, name))
    .filter((file) => file.endsWith(suffix) && isFile(file));
  if (matches.length !== 1) {
    const found = matches.map((file) => path.basename(file)).join(", ") || "none";
    fail(`Expected one *${suffix} in ${buildDir}, found ${matches.length}: ${found}`);
  }
  writeFileSync(path.join(staging, destName), readFileSync(matches[0]));
}

const streaming = path.join(playerDir, "StreamingAssets");
const streamed = directoryExists(streaming) ? walk(streaming) : [];
if (streamed.length > 0) {
  writeZip(
    streamed.map((file) => ({
      name: path.relative(streaming, file).split(path.sep).join("/"),
      data: readFileSync(file),
    })),
    path.join(staging, "StreamingAssets.zip"),
  );
}

validate(staging);
console.log(`Staged WebGL build in ${staging}`);

function validate(dir) {
  for (const name of ["game.data.gz", "game.framework.js.gz", "game.wasm.gz"]) {
    const payload = readFileSync(path.join(dir, name));
    if (!payload.subarray(0, 2).equals(GZIP_MAGIC)) {
      const magic = payload.subarray(0, 2).toString("hex") || "empty";
      fail(`${name} is not a single gzip payload (magic ${magic})`);
    }
  }

  const loader = readFileSync(path.join(dir, "game.loader.js"));
  if (loader.subarray(0, 2).equals(GZIP_MAGIC)) {
    fail("game.loader.js is gzip-compressed; it must stay plain JavaScript");
  }
  if (!loader.includes("createUnityInstance")) {
    fail("game.loader.js does not define createUnityInstance");
  }
}

function walk(dir) {
  const files = [];
  for (const entry of readdirSync(dir, { withFileTypes: true })) {
    const full = path.join(dir, entry.name);
    if (entry.isDirectory()) files.push(...walk(full));
    else if (entry.isFile()) files.push(full);
  }
  return files;
}

function directoryExists(dir) {
  try {
    return readdirSync(dir) && true;
  } catch {
    return false;
  }
}

function isFile(file) {
  try {
    return readdirSync(path.dirname(file)).includes(path.basename(file)) && !directoryExists(file);
  } catch {
    return false;
  }
}

function isInside(parent, child) {
  const relative = path.relative(parent, child);
  return relative === "" || (!relative.startsWith("..") && !path.isAbsolute(relative));
}

function fail(message) {
  console.error(message);
  process.exit(1);
}

function writeZip(entries, destination) {
  const now = dosDateTime(new Date());
  const locals = [];
  const centrals = [];
  let offset = 0;

  for (const entry of entries) {
    const name = Buffer.from(entry.name, "utf8");
    const compressed = deflateRawSync(entry.data);
    const crc = crc32(entry.data);
    const local = Buffer.alloc(30 + name.length);
    local.writeUInt32LE(0x04034b50, 0);
    local.writeUInt16LE(20, 4);
    local.writeUInt16LE(8, 8);
    local.writeUInt16LE(now.time, 10);
    local.writeUInt16LE(now.date, 12);
    local.writeUInt32LE(crc, 14);
    local.writeUInt32LE(compressed.length, 18);
    local.writeUInt32LE(entry.data.length, 22);
    local.writeUInt16LE(name.length, 26);
    name.copy(local, 30);

    const blob = Buffer.concat([local, compressed]);
    locals.push(blob);

    const central = Buffer.alloc(46 + name.length);
    central.writeUInt32LE(0x02014b50, 0);
    central.writeUInt16LE(20, 4);
    central.writeUInt16LE(20, 6);
    central.writeUInt16LE(8, 10);
    central.writeUInt16LE(now.time, 12);
    central.writeUInt16LE(now.date, 14);
    central.writeUInt32LE(crc, 16);
    central.writeUInt32LE(compressed.length, 20);
    central.writeUInt32LE(entry.data.length, 24);
    central.writeUInt16LE(name.length, 28);
    central.writeUInt32LE(offset, 42);
    name.copy(central, 46);
    centrals.push(central);
    offset += blob.length;
  }

  const centralDir = Buffer.concat(centrals);
  const end = Buffer.alloc(22);
  end.writeUInt32LE(0x06054b50, 0);
  end.writeUInt16LE(entries.length, 8);
  end.writeUInt16LE(entries.length, 10);
  end.writeUInt32LE(centralDir.length, 12);
  end.writeUInt32LE(offset, 16);
  writeFileSync(destination, Buffer.concat([...locals, centralDir, end]));
}

function crc32(buffer) {
  let crc = 0xffffffff;
  for (const byte of buffer) {
    crc ^= byte;
    for (let bit = 0; bit < 8; bit += 1) {
      crc = (crc >>> 1) ^ (crc & 1 ? 0xedb88320 : 0);
    }
  }
  return (crc ^ 0xffffffff) >>> 0;
}

function dosDateTime(date) {
  return {
    time: (date.getHours() << 11) | (date.getMinutes() << 5) | (date.getSeconds() >> 1),
    date: ((date.getFullYear() - 1980) << 9) | ((date.getMonth() + 1) << 5) | date.getDate(),
  };
}
