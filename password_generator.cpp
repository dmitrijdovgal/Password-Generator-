// password_generator.cpp
#include <iostream>
#include <fstream>
#include <string>
#include <vector>
#include <set>
#include <random>
#include <algorithm>
#include <getopt.h>

using namespace std;

const int DEFAULT_LENGTH = 16;
const int DEFAULT_COUNT = 1;
const string AMBIGUOUS_CHARS = "0OIl1|";

string buildCharset(bool upper, bool lower, bool digits, bool special, const string& exclude) {
    string charset;
    if (upper) charset += "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    if (lower) charset += "abcdefghijklmnopqrstuvwxyz";
    if (digits) charset += "0123456789";
    if (special) charset += "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";
    if (!exclude.empty()) {
        for (char c : exclude) {
            size_t pos;
            while ((pos = charset.find(c)) != string::npos)
                charset.erase(pos, 1);
        }
    }
    // Remove duplicates
    set<char> s(charset.begin(), charset.end());
    charset.assign(s.begin(), s.end());
    if (charset.empty())
        throw runtime_error("No characters available for password generation.");
    return charset;
}

string generatePassword(const string& charset, int length) {
    random_device rd;
    mt19937 gen(rd());
    uniform_int_distribution<> dis(0, charset.size() - 1);
    string pwd;
    pwd.reserve(length);
    for (int i=0; i<length; i++)
        pwd.push_back(charset[dis(gen)]);
    return pwd;
}

int main(int argc, char* argv[]) {
    int length = DEFAULT_LENGTH;
    int count = DEFAULT_COUNT;
    bool upper = true, lower = true, digits = true, special = true;
    string exclude;
    bool noAmbiguous = false;
    string output;

    static struct option long_options[] = {
        {"length", required_argument, 0, 'l'},
        {"count", required_argument, 0, 'n'},
        {"upper", no_argument, 0, 'u'},
        {"lower", no_argument, 0, 'o'},
        {"digits", no_argument, 0, 'd'},
        {"special", no_argument, 0, 's'},
        {"exclude", required_argument, 0, 'e'},
        {"no-ambiguous", no_argument, 0, 1},
        {"output", required_argument, 0, 'o'},
        {0,0,0,0}
    };
    int opt;
    int option_index = 0;
    while ((opt = getopt_long(argc, argv, "l:n:uods:e:", long_options, &option_index)) != -1) {
        switch (opt) {
            case 'l': length = stoi(optarg); break;
            case 'n': count = stoi(optarg); break;
            case 'u': upper = true; break;
            case 'o': lower = true; break;
            case 'd': digits = true; break;
            case 's': special = true; break;
            case 'e': exclude = optarg; break;
            case 1: noAmbiguous = true; break;
            case 'o': output = optarg; break;
            default:
                cerr << "Usage: password_generator [options]\n";
                return 1;
        }
    }

    if (!upper && !lower && !digits && !special)
        upper = lower = digits = special = true;

    if (noAmbiguous)
        exclude += AMBIGUOUS_CHARS;

    string charset;
    try {
        charset = buildCharset(upper, lower, digits, special, exclude);
    } catch (const exception& e) {
        cerr << "Error: " << e.what() << "\n";
        return 1;
    }

    if (length < 1 || count < 1) {
        cerr << "Error: length and count must be at least 1.\n";
        return 1;
    }

    vector<string> passwords;
    for (int i=0; i<count; i++)
        passwords.push_back(generatePassword(charset, length));

    if (!output.empty()) {
        ofstream f(output);
        for (const auto& p : passwords) f << p << "\n";
        f.close();
        cout << "✅ Saved " << count << " passwords to " << output << "\n";
    } else {
        cout << "\n🔐 Password Generator\n";
        cout << "Generating " << count << " passwords (length: " << length << ")\n";
        for (size_t i=0; i<passwords.size(); i++)
            cout << (i+1) << ". " << passwords[i] << "\n";
    }
    return 0;
}
