# password_generator.rb
#!/usr/bin/env ruby
require 'optparse'
require 'securerandom'
require 'set'

DEFAULT_LENGTH = 16
DEFAULT_COUNT = 1
AMBIGUOUS_CHARS = '0OIl1|'

def build_charset(upper, lower, digits, special, exclude)
  charset = ''
  charset << 'ABCDEFGHIJKLMNOPQRSTUVWXYZ' if upper
  charset << 'abcdefghijklmnopqrstuvwxyz' if lower
  charset << '0123456789' if digits
  charset << '!"#$%&\'()*+,-./:;<=>?@[\\]^_`{|}~' if special
  if exclude && !exclude.empty?
    exclude.each_char { |c| charset.delete!(c) }
  end
  charset = charset.chars.to_set.to_a.join
  raise "No characters available for password generation." if charset.empty?
  charset
end

def generate_password(charset, length)
  charset.chars.sample(length, random: SecureRandom).join
end

options = {}
OptionParser.new do |opts|
  opts.banner = "Usage: password_generator.rb [options]"
  opts.on("-l LENGTH", "--length LENGTH", Integer, "Password length (default: 16)") { |v| options[:length] = v }
  opts.on("-n COUNT", "--count COUNT", Integer, "Number of passwords (default: 1)") { |v| options[:count] = v }
  opts.on("-u", "--upper", "Include uppercase letters") { options[:upper] = true }
  opts.on("-lo", "--lower", "Include lowercase letters") { options[:lower] = true }
  opts.on("-d", "--digits", "Include digits") { options[:digits] = true }
  opts.on("-s", "--special", "Include special characters") { options[:special] = true }
  opts.on("-e CHARS", "--exclude CHARS", "Characters to exclude") { |v| options[:exclude] = v }
  opts.on("--no-ambiguous", "Exclude ambiguous characters") { options[:no_ambiguous] = true }
  opts.on("-o FILE", "--output FILE", "Output file") { |v| options[:output] = v }
end.parse!

options[:length] ||= DEFAULT_LENGTH
options[:count]  ||= DEFAULT_COUNT
options[:upper] = true unless options.key?(:upper)
options[:lower] = true unless options.key?(:lower)
options[:digits] = true unless options.key?(:digits)
options[:special] = true unless options.key?(:special)

exclude = options[:exclude] || ''
exclude << AMBIGUOUS_CHARS if options[:no_ambiguous]

begin
  charset = build_charset(options[:upper], options[:lower], options[:digits], options[:special], exclude)
rescue => e
  warn "Error: #{e.message}"
  exit 1
end

if options[:length] < 1
  warn "Error: length must be at least 1"
  exit 1
end
if options[:count] < 1
  warn "Error: count must be at least 1"
  exit 1
end

passwords = options[:count].times.map { generate_password(charset, options[:length]) }

if options[:output]
  File.open(options[:output], 'w') { |f| f.puts passwords }
  puts "✅ Saved #{options[:count]} passwords to #{options[:output]}"
else
  puts "\n🔐 Password Generator"
  puts "Generating #{options[:count]} passwords (length: #{options[:length]})"
  passwords.each_with_index { |pwd, i| puts "#{i+1}. #{pwd}" }
end
