# password_generator.php
#!/usr/bin/env php
<?php

define('DEFAULT_LENGTH', 16);
define('DEFAULT_COUNT', 1);
define('AMBIGUOUS_CHARS', '0OIl1|');

function buildCharset($upper, $lower, $digits, $special, $exclude) {
    $charset = '';
    if ($upper) $charset .= 'ABCDEFGHIJKLMNOPQRSTUVWXYZ';
    if ($lower) $charset .= 'abcdefghijklmnopqrstuvwxyz';
    if ($digits) $charset .= '0123456789';
    if ($special) $charset .= '!"#$%&\'()*+,-./:;<=>?@[\\]^_`{|}~';
    if ($exclude !== null && $exclude !== '') {
        $charset = str_replace(str_split($exclude), '', $charset);
    }
    // Remove duplicates
    $charset = implode('', array_unique(str_split($charset)));
    if (strlen($charset) === 0) {
        throw new Exception("No characters available for password generation.");
    }
    return $charset;
}

function generatePassword($charset, $length) {
    $charset = str_split($charset);
    $pwd = '';
    for ($i=0; $i<$length; $i++) {
        $pwd .= $charset[random_int(0, count($charset)-1)];
    }
    return $pwd;
}

$opts = getopt("l:n:u::lo::d::s::e:o:", ["length:", "count:", "upper", "lower", "digits", "special", "exclude:", "no-ambiguous", "output:"]);

$length = isset($opts['l']) ? (int)$opts['l'] : (isset($opts['length']) ? (int)$opts['length'] : DEFAULT_LENGTH);
$count = isset($opts['n']) ? (int)$opts['n'] : (isset($opts['count']) ? (int)$opts['count'] : DEFAULT_COUNT);
$upper = isset($opts['u']) || isset($opts['upper']);
$lower = isset($opts['lo']) || isset($opts['lower']);
$digits = isset($opts['d']) || isset($opts['digits']);
$special = isset($opts['s']) || isset($opts['special']);
$exclude = $opts['e'] ?? $opts['exclude'] ?? null;
$noAmbiguous = isset($opts['no-ambiguous']);
$output = $opts['o'] ?? $opts['output'] ?? null;

if (!$upper && !$lower && !$digits && !$special) {
    // Default to all true if none specified
    $upper = $lower = $digits = $special = true;
}

if ($noAmbiguous) {
    $exclude = ($exclude ?? '') . AMBIGUOUS_CHARS;
}

try {
    $charset = buildCharset($upper, $lower, $digits, $special, $exclude);
} catch (Exception $e) {
    fwrite(STDERR, "Error: " . $e->getMessage() . "\n");
    exit(1);
}

if ($length < 1) {
    fwrite(STDERR, "Error: length must be at least 1\n");
    exit(1);
}
if ($count < 1) {
    fwrite(STDERR, "Error: count must be at least 1\n");
    exit(1);
}

$passwords = [];
for ($i=0; $i<$count; $i++) {
    $passwords[] = generatePassword($charset, $length);
}

if ($output) {
    file_put_contents($output, implode("\n", $passwords) . "\n");
    echo "✅ Saved $count passwords to $output\n";
} else {
    echo "\n🔐 Password Generator\n";
    echo "Generating $count passwords (length: $length)\n";
    foreach ($passwords as $i => $pwd) {
        echo ($i+1) . ". $pwd\n";
    }
}
?>
