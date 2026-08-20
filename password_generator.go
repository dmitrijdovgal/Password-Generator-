// password_generator.go
package main

import (
	"crypto/rand"
	"flag"
	"fmt"
	"math/big"
	"os"
	"strings"
)

const (
	DEFAULT_LENGTH = 16
	DEFAULT_COUNT  = 1
)

var ambiguousChars = "0OIl1|"

func buildCharset(useUpper, useLower, useDigits, useSpecial bool, exclude string) string {
	var parts []string
	if useUpper {
		parts = append(parts, "ABCDEFGHIJKLMNOPQRSTUVWXYZ")
	}
	if useLower {
		parts = append(parts, "abcdefghijklmnopqrstuvwxyz")
	}
	if useDigits {
		parts = append(parts, "0123456789")
	}
	if useSpecial {
		parts = append(parts, "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~")
	}
	charset := strings.Join(parts, "")
	// Remove excluded characters
	if exclude != "" {
		for _, ch := range exclude {
			charset = strings.ReplaceAll(charset, string(ch), "")
		}
	}
	// Remove duplicates
	seen := make(map[rune]bool)
	var result []rune
	for _, ch := range charset {
		if !seen[ch] {
			seen[ch] = true
			result = append(result, ch)
		}
	}
	if len(result) == 0 {
		panic("No characters available for password generation.")
	}
	return string(result)
}

func generatePassword(charset string, length int) string {
	charsetRunes := []rune(charset)
	max := big.NewInt(int64(len(charsetRunes)))
	pwd := make([]rune, length)
	for i := range pwd {
		n, err := rand.Int(rand.Reader, max)
		if err != nil {
			panic(err)
		}
		pwd[i] = charsetRunes[n.Int64()]
	}
	return string(pwd)
}

func main() {
	var (
		length       = flag.Int("l", DEFAULT_LENGTH, "Password length")
		count        = flag.Int("n", DEFAULT_COUNT, "Number of passwords")
		upper        = flag.Bool("u", true, "Include uppercase letters")
		lower        = flag.Bool("lo", true, "Include lowercase letters")
		digits       = flag.Bool("d", true, "Include digits")
		special      = flag.Bool("s", true, "Include special characters")
		exclude      = flag.String("e", "", "Characters to exclude")
		noAmbiguous  = flag.Bool("no-ambiguous", false, "Exclude ambiguous characters")
		output       = flag.String("o", "", "Output file")
	)
	flag.Parse()

	excludeChars := *exclude
	if *noAmbiguous {
		excludeChars += ambiguousChars
	}

	var charset string
	func() {
		defer func() {
			if r := recover(); r != nil {
				fmt.Fprintf(os.Stderr, "Error: %v\n", r)
				os.Exit(1)
			}
		}()
		charset = buildCharset(*upper, *lower, *digits, *special, excludeChars)
	}()

	if *length < 1 {
		fmt.Fprintln(os.Stderr, "Error: length must be at least 1")
		os.Exit(1)
	}
	if *count < 1 {
		fmt.Fprintln(os.Stderr, "Error: count must be at least 1")
		os.Exit(1)
	}

	passwords := make([]string, *count)
	for i := 0; i < *count; i++ {
		passwords[i] = generatePassword(charset, *length)
	}

	if *output != "" {
		f, err := os.Create(*output)
		if err != nil {
			fmt.Fprintf(os.Stderr, "Error creating file: %v\n", err)
			os.Exit(1)
		}
		defer f.Close()
		for _, pwd := range passwords {
			f.WriteString(pwd + "\n")
		}
		fmt.Printf("✅ Saved %d passwords to %s\n", *count, *output)
	} else {
		fmt.Println("\n🔐 Password Generator")
		fmt.Printf("Generating %d passwords (length: %d)\n", *count, *length)
		for i, pwd := range passwords {
			fmt.Printf("%d. %s\n", i+1, pwd)
		}
	}
}
