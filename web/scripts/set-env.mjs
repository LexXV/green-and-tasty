import { writeFileSync } from 'node:fs';

const value = process.env.BACKEND_URL?.trim();
if (!value) {
  throw new Error('BACKEND_URL is required');
}

const hasHttpAuthority = /^https?:\/\/[^/@?#\\\s]+(?:\/|$)/i.test(value);
if (
  value === 'BACKEND_URL_PLACEHOLDER' ||
  !hasHttpAuthority ||
  /[?#\\\s]/.test(value) ||
  !URL.canParse(value)
) {
  throw new Error(
    'BACKEND_URL must be an absolute HTTP(S) URL without credentials, query or fragment',
  );
}

const backendUrl = value.replace(/\/+$/, '');
const source = `export const environment = { backendUrl: ${JSON.stringify(backendUrl)} };\n`;
writeFileSync('src/environments/environment.production.ts', source, 'utf8');
