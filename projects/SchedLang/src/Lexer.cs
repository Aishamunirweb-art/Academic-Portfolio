// SchedLang - Phase 1: Lexical analysis
// Turns source text into tokens. Recognises keywords, days, identifiers,
// numbers, strings, times (09:30) and symbols. Skips spaces and comments.
using System;
using System.Collections.Generic;
using System.Text;

namespace SchedLang
{
    public enum TokenType
    {
        // keywords
        Teacher, Room, Section, Course, Schedule, Max, Capacity, Size, Credit, In, Day,
        // names and values
        Identifier, Number, String, Time,
        // symbols
        Minus, Colon, Semicolon, LBrace, RBrace,
        EOF
    }

    public class Token
    {
        public TokenType Type;
        public string Lexeme;
        public int Line;
        public int Column;

        public Token(TokenType type, string lexeme, int line, int column)
        {
            Type = type; Lexeme = lexeme; Line = line; Column = column;
        }

        public string Category
        {
            get
            {
                if (Type <= TokenType.In) return "Keyword";
                if (Type == TokenType.Day) return "Day";
                if (Type == TokenType.Identifier) return "Identifier";
                if (Type == TokenType.Number) return "Number";
                if (Type == TokenType.String) return "String";
                if (Type == TokenType.Time) return "Time";
                if (Type == TokenType.EOF) return "EOF";
                return "Symbol";
            }
        }
    }

    public class CompileMessage
    {
        public string Phase;     // Lexical, Syntax, Semantic
        public bool IsWarning;
        public int Line;
        public int Column;       // 0 when not known
        public string Message;

        public CompileMessage(string phase, bool isWarning, int line, int column, string message)
        {
            Phase = phase; IsWarning = isWarning; Line = line; Column = column; Message = message;
        }

        public override string ToString()
        {
            string where = Column > 0 ? string.Format("line {0}, col {1}", Line, Column) : "line " + Line;
            return string.Format("{0} {1} at {2}: {3}", Phase, IsWarning ? "warning" : "error", where, Message);
        }
    }

    public class Lexer
    {
        private static readonly Dictionary<string, TokenType> Keywords = new Dictionary<string, TokenType>
        {
            { "teacher", TokenType.Teacher }, { "room", TokenType.Room },
            { "section", TokenType.Section }, { "course", TokenType.Course },
            { "schedule", TokenType.Schedule }, { "max", TokenType.Max },
            { "capacity", TokenType.Capacity }, { "size", TokenType.Size },
            { "credit", TokenType.Credit }, { "in", TokenType.In },
            { "mon", TokenType.Day }, { "tue", TokenType.Day }, { "wed", TokenType.Day },
            { "thu", TokenType.Day }, { "fri", TokenType.Day }, { "sat", TokenType.Day }
        };

        private readonly string src;
        private int pos = 0, line = 1, column = 1;

        public List<Token> Tokens = new List<Token>();
        public List<CompileMessage> Errors = new List<CompileMessage>();

        public Lexer(string source) { src = source ?? ""; }

        public List<Token> Tokenize()
        {
            while (!AtEnd())
            {
                char c = Peek();
                if (c == ' ' || c == '\t' || c == '\r' || c == '\n') { Advance(); continue; }

                if (c == '/' && PeekNext() == '/') { while (!AtEnd() && Peek() != '\n') Advance(); continue; }
                if (c == '/' && PeekNext() == '*') { BlockComment(); continue; }

                int sl = line, sc = column;
                if (char.IsLetter(c) || c == '_') { ReadWord(sl, sc); continue; }
                if (char.IsDigit(c)) { ReadNumberOrTime(sl, sc); continue; }
                if (c == '"') { ReadString(sl, sc); continue; }

                Advance();
                switch (c)
                {
                    case '-': Add(TokenType.Minus, "-", sl, sc); break;
                    case ':': Add(TokenType.Colon, ":", sl, sc); break;
                    case ';': Add(TokenType.Semicolon, ";", sl, sc); break;
                    case '{': Add(TokenType.LBrace, "{", sl, sc); break;
                    case '}': Add(TokenType.RBrace, "}", sl, sc); break;
                    default: Error(sl, sc, "invalid character '" + c + "'"); break;
                }
            }
            Add(TokenType.EOF, "", line, column);
            return Tokens;
        }

        private void BlockComment()
        {
            int sl = line, sc = column;
            Advance(); Advance();
            while (!AtEnd() && !(Peek() == '*' && PeekNext() == '/')) Advance();
            if (AtEnd()) { Error(sl, sc, "comment is not closed (missing */)"); return; }
            Advance(); Advance();
        }

        private void ReadWord(int sl, int sc)
        {
            var sb = new StringBuilder();
            while (!AtEnd() && (char.IsLetterOrDigit(Peek()) || Peek() == '_')) sb.Append(Advance());
            string word = sb.ToString();
            TokenType type;
            if (Keywords.TryGetValue(word.ToLower(), out type) && word == word.ToLower()) Add(type, word, sl, sc);
            else Add(TokenType.Identifier, word, sl, sc);
        }

        // 45  or  9:00 / 09:30
        private void ReadNumberOrTime(int sl, int sc)
        {
            var sb = new StringBuilder();
            while (!AtEnd() && char.IsDigit(Peek())) sb.Append(Advance());

            if (!AtEnd() && Peek() == ':' && char.IsDigit(PeekNext()))
            {
                sb.Append(Advance()); // :
                int minuteDigits = 0;
                while (!AtEnd() && char.IsDigit(Peek())) { sb.Append(Advance()); minuteDigits++; }
                if (minuteDigits != 2 || sb.ToString().IndexOf(':') > 2)
                {
                    Error(sl, sc, "invalid time '" + sb + "' (use hh:mm, like 09:30)");
                    return;
                }
                Add(TokenType.Time, sb.ToString(), sl, sc);
                return;
            }

            if (!AtEnd() && (char.IsLetter(Peek()) || Peek() == '_'))
            {
                while (!AtEnd() && (char.IsLetterOrDigit(Peek()) || Peek() == '_')) sb.Append(Advance());
                Error(sl, sc, "invalid number '" + sb + "'");
                return;
            }
            Add(TokenType.Number, sb.ToString(), sl, sc);
        }

        private void ReadString(int sl, int sc)
        {
            Advance();
            var sb = new StringBuilder();
            while (!AtEnd() && Peek() != '"' && Peek() != '\n') sb.Append(Advance());
            if (AtEnd() || Peek() == '\n') { Error(sl, sc, "text is not closed (missing \")"); return; }
            Advance();
            Add(TokenType.String, sb.ToString(), sl, sc);
        }

        private void Add(TokenType t, string lexeme, int l, int c) { Tokens.Add(new Token(t, lexeme, l, c)); }
        private void Error(int l, int c, string msg) { Errors.Add(new CompileMessage("Lexical", false, l, c, msg)); }
        private bool AtEnd() { return pos >= src.Length; }
        private char Peek() { return pos < src.Length ? src[pos] : '\0'; }
        private char PeekNext() { return pos + 1 < src.Length ? src[pos + 1] : '\0'; }
        private char Advance()
        {
            char c = src[pos++];
            if (c == '\n') { line++; column = 1; } else column++;
            return c;
        }
    }
}
