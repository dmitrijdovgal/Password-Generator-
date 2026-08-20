// password_generator.js
#!/usr/bin/env node
const { program } = require('commander');
const crypto = require('crypto');

const DEFAULT_LENGTH = 16;
const DEFAULT_COUNT = 1;
const AMBIGUOUS_CHARS = '0OIl1|';

function buildCharset(upper, lower, digits, special, exclude) {
    let charset = '';
    if (upper) charset += 'ABCDEFGHIJKLMNOPQRSTUVWXYZ';
    if (lower) charset += 'abcdefghijklmnopqrstuvwxyz';
    if (digits) charset += '0123456789';
    if (special) charset += '!\"#$%&\'()*+,-./:;<=>?@[\\]^_`{|}~';
    if (exclude) {
        for (const ch of exclude) {
            charset = charset.split(ch).join('');
        }
    }
    // Remove duplicates
    charset = [...new Set(charset)].join('');
    if (!charset) throw new Error('No characters available for password generation.');
    return charset;
}

function generatePassword(charset, length) {
    const charsetArray = charset.split('');
    let pwd = '';
    for (let i = 0; i < length; i++) {
        const idx = crypto.randomInt(0, charsetArray.length);
        pwd += charsetArray[idx];
    }
    return pwd;
}

program
    .option('-l, --length <n>', 'Password length', parseInt, DEFAULT_LENGTH)
    .option('-n, --count <n>', 'Number of passwords', parseInt, DEFAULT_COUNT)
    .option('-u, --upper', 'Include uppercase letters', true)
    .option('-lo, --lower', 'Include lowercase letters', true)
    .option('-d, --digits', 'Include digits', true)
    .option('-s, --special', 'Include special characters', true)
    .option('-e, --exclude <chars>', 'Characters to exclude')
    .option('--no-ambiguous', 'Exclude ambiguous characters')
    .option('-o, --output <file>', 'Output file')
    .parse(process.argv);

const opts = program.opts();

let exclude = opts.exclude || '';
if (opts.noAmbiguous) exclude += AMBIGUOUS_CHARS;

let charset;
try {
    charset = buildCharset(opts.upper, opts.lower, opts.digits, opts.special, exclude);
} catch (err) {
    console.error('Error:', err.message);
    process.exit(1);
}

if (opts.length < 1) {
    console.error('Error: length must be at least 1');
    process.exit(1);
}
if (opts.count < 1) {
    console.error('Error: count must be at least 1');
    process.exit(1);
}

const passwords = [];
for (let i = 0; i < opts.count; i++) {
    passwords.push(generatePassword(charset, opts.length));
}

if (opts.output) {
    const fs = require('fs');
    fs.writeFileSync(opts.output, passwords.join('\n') + '\n');
    console.log(`✅ Saved ${opts.count} passwords to ${opts.output}`);
} else {
    console.log('\n🔐 Password Generator');
    console.log(`Generating ${opts.count} passwords (length: ${opts.length})`);
    passwords.forEach((pwd, i) => console.log(`${i+1}. ${pwd}`));
}
