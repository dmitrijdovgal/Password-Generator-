🔐 Password Generator — Multi‑Language Secure Password Creator
8 languages, one powerful password generator – create strong, customizable passwords with exclusion rules, entropy control, and bulk generation – right from your terminal.

✨ Features
🔢 Custom length – from 4 to 256 characters

📦 Bulk generation – generate multiple passwords at once

🔠 Character sets – include/exclude uppercase, lowercase, digits, and special characters

🚫 Exclude specific characters – avoid ambiguous symbols like 0, O, I, l, 1, |

🔒 Cryptographically secure – uses secrets / crypto/rand / SecureRandom

📁 Save to file – export generated passwords to a text file

🧰 Supported Languages & Files
Language	File
Python	password_generator.py
Go	password_generator.go
JavaScript (Node)	password_generator.js
Ruby	password_generator.rb
PHP	password_generator.php
Java	PasswordGenerator.java
C#	PasswordGenerator.cs
C++	password_generator.cpp
🚀 Common Usage
bash
# Generate one strong password (length 16, all character types)
<command>

# Generate a 20‑character password without special symbols
<command> -l 20 -s false

# Generate 5 passwords with excluded ambiguous characters
<command> -n 5 --no-ambiguous

# Exclude custom characters
<command> -e "0OIl1|"

# Save to file
<command> -n 3 -o passwords.txt
Arguments:

-l, --length <n> – password length (default: 16)

-n, --count <n> – number of passwords to generate (default: 1)

-u, --upper – include uppercase letters (default: true)

-lo, --lower – include lowercase letters (default: true)

-d, --digits – include digits (default: true)

-s, --special – include special characters (default: true)

-e, --exclude <chars> – exclude specific characters

--no-ambiguous – exclude ambiguous characters (0 O I l 1 |)

-o, --output <file> – save passwords to a file

📸 Example Output
text
🔐 Password Generator
Generating 3 passwords (length: 16)
1. G7k#mP9xQ$rTzNvL
2. wJ3%rFq2&aB9XcMw
3. pR8$mKj4#lU6yEwA
📁 Repository Structure
text
.
├── README.md
├── python/
│   └── password_generator.py
├── go/
│   └── password_generator.go
├── javascript/
│   └── password_generator.js
├── ruby/
│   └── password_generator.rb
├── php/
│   └── password_generator.php
├── java/
│   └── PasswordGenerator.java
├── csharp/
│   └── PasswordGenerator.cs
└── cpp/
    └── password_generator.cpp
