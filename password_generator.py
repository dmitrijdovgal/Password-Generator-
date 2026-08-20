# password_generator.py
import sys
import argparse
import secrets
import string

DEFAULT_LENGTH = 16
DEFAULT_COUNT = 1

AMBIGUOUS_CHARS = "0OIl1|"

def build_charset(use_upper, use_lower, use_digits, use_special, exclude=None):
    charset = ""
    if use_upper:
        charset += string.ascii_uppercase
    if use_lower:
        charset += string.ascii_lowercase
    if use_digits:
        charset += string.digits
    if use_special:
        charset += string.punctuation
    if exclude:
        for ch in exclude:
            charset = charset.replace(ch, "")
    # Remove duplicates by converting to set and back
    charset = ''.join(sorted(set(charset)))
    if not charset:
        raise ValueError("No characters available for password generation.")
    return charset

def generate_password(charset, length):
    return ''.join(secrets.choice(charset) for _ in range(length))

def main():
    parser = argparse.ArgumentParser(description="Secure Password Generator")
    parser.add_argument("-l", "--length", type=int, default=DEFAULT_LENGTH,
                        help="Password length (default: 16)")
    parser.add_argument("-n", "--count", type=int, default=DEFAULT_COUNT,
                        help="Number of passwords (default: 1)")
    parser.add_argument("-u", "--upper", action="store_true", default=True,
                        help="Include uppercase letters")
    parser.add_argument("-lo", "--lower", action="store_true", default=True,
                        help="Include lowercase letters")
    parser.add_argument("-d", "--digits", action="store_true", default=True,
                        help="Include digits")
    parser.add_argument("-s", "--special", action="store_true", default=True,
                        help="Include special characters")
    parser.add_argument("-e", "--exclude", help="Characters to exclude (e.g., '0OIl')")
    parser.add_argument("--no-ambiguous", action="store_true",
                        help="Exclude ambiguous characters: 0 O I l 1 |")
    parser.add_argument("-o", "--output", help="Output file to save passwords")
    args = parser.parse_args()

    # Build charset
    exclude_chars = args.exclude or ""
    if args.no_ambiguous:
        exclude_chars += AMBIGUOUS_CHARS
    try:
        charset = build_charset(args.upper, args.lower, args.digits, args.special, exclude_chars)
    except ValueError as e:
        print(f"Error: {e}", file=sys.stderr)
        sys.exit(1)

    if args.length < 1:
        print("Error: length must be at least 1", file=sys.stderr)
        sys.exit(1)
    if args.count < 1:
        print("Error: count must be at least 1", file=sys.stderr)
        sys.exit(1)

    passwords = [generate_password(charset, args.length) for _ in range(args.count)]

    if args.output:
        with open(args.output, 'w') as f:
            f.write('\n'.join(passwords) + '\n')
        print(f"✅ Saved {args.count} passwords to {args.output}")
    else:
        print("\n🔐 Password Generator")
        print(f"Generating {args.count} passwords (length: {args.length})")
        for i, pwd in enumerate(passwords, 1):
            print(f"{i}. {pwd}")

if __name__ == "__main__":
    main()
