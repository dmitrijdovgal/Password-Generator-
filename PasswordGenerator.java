// PasswordGenerator.java
import java.io.*;
import java.nio.file.*;
import java.security.SecureRandom;
import java.util.*;

public class PasswordGenerator {
    private static final int DEFAULT_LENGTH = 16;
    private static final int DEFAULT_COUNT = 1;
    private static final String AMBIGUOUS_CHARS = "0OIl1|";
    private static final SecureRandom random = new SecureRandom();

    public static String buildCharset(boolean upper, boolean lower, boolean digits, boolean special, String exclude) {
        StringBuilder sb = new StringBuilder();
        if (upper) sb.append("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
        if (lower) sb.append("abcdefghijklmnopqrstuvwxyz");
        if (digits) sb.append("0123456789");
        if (special) sb.append("!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~");
        if (exclude != null && !exclude.isEmpty()) {
            for (char c : exclude.toCharArray()) {
                int idx = sb.indexOf(String.valueOf(c));
                while (idx != -1) {
                    sb.deleteCharAt(idx);
                    idx = sb.indexOf(String.valueOf(c));
                }
            }
        }
        // Remove duplicates
        Set<Character> set = new LinkedHashSet<>();
        for (char c : sb.toString().toCharArray()) set.add(c);
        sb.setLength(0);
        for (char c : set) sb.append(c);
        if (sb.length() == 0) {
            throw new IllegalArgumentException("No characters available for password generation.");
        }
        return sb.toString();
    }

    public static String generatePassword(String charset, int length) {
        char[] pwd = new char[length];
        for (int i=0; i<length; i++) {
            pwd[i] = charset.charAt(random.nextInt(charset.length()));
        }
        return new String(pwd);
    }

    public static void main(String[] args) throws Exception {
        Map<String, String> params = new HashMap<>();
        for (int i=0; i<args.length; i++) {
            if (args[i].startsWith("--")) {
                String key = args[i].substring(2);
                if (i+1 < args.length && !args[i+1].startsWith("--")) {
                    params.put(key, args[++i]);
                } else {
                    params.put(key, "");
                }
            }
        }
        int length = Integer.parseInt(params.getOrDefault("length", params.getOrDefault("l", String.valueOf(DEFAULT_LENGTH))));
        int count = Integer.parseInt(params.getOrDefault("count", params.getOrDefault("n", String.valueOf(DEFAULT_COUNT))));
        boolean upper = params.containsKey("upper") || params.containsKey("u");
        boolean lower = params.containsKey("lower") || params.containsKey("lo");
        boolean digits = params.containsKey("digits") || params.containsKey("d");
        boolean special = params.containsKey("special") || params.containsKey("s");
        String exclude = params.get("exclude") != null ? params.get("exclude") : params.get("e");
        boolean noAmbiguous = params.containsKey("no-ambiguous");
        String output = params.get("output") != null ? params.get("output") : params.get("o");

        // Default to all true if none specified
        if (!upper && !lower && !digits && !special) {
            upper = lower = digits = special = true;
        }

        if (noAmbiguous) {
            exclude = (exclude != null ? exclude : "") + AMBIGUOUS_CHARS;
        }

        String charset;
        try {
            charset = buildCharset(upper, lower, digits, special, exclude);
        } catch (IllegalArgumentException e) {
            System.err.println("Error: " + e.getMessage());
            System.exit(1);
            return;
        }

        if (length < 1) {
            System.err.println("Error: length must be at least 1");
            System.exit(1);
        }
        if (count < 1) {
            System.err.println("Error: count must be at least 1");
            System.exit(1);
        }

        List<String> passwords = new ArrayList<>();
        for (int i=0; i<count; i++) {
            passwords.add(generatePassword(charset, length));
        }

        if (output != null) {
            Files.write(Paths.get(output), passwords);
            System.out.printf("✅ Saved %d passwords to %s%n", count, output);
        } else {
            System.out.println("\n🔐 Password Generator");
            System.out.printf("Generating %d passwords (length: %d)%n", count, length);
            for (int i=0; i<passwords.size(); i++) {
                System.out.printf("%d. %s%n", i+1, passwords.get(i));
            }
        }
    }
}
