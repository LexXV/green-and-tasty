import { readdirSync, readFileSync, statSync } from 'node:fs';
import { join } from 'node:path';

const browser = 'dist/web/browser';
const index = statSync(join(browser, 'index.html'));
if (!index.isFile() || index.size === 0) {
  throw new Error('Expected a nonempty dist/web/browser/index.html');
}

for (const entry of readdirSync(browser, { recursive: true, withFileTypes: true })) {
  if (!entry.isFile() || !/\.(?:[cm]?js|html|css)$/i.test(entry.name)) continue;
  const file = join(entry.parentPath, entry.name);
  if (readFileSync(file, 'utf8').includes('BACKEND_URL_PLACEHOLDER')) {
    throw new Error(`BACKEND_URL_PLACEHOLDER found in ${file}`);
  }
}

console.log('Bundle check passed');
