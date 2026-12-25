// SchedLang - Phase 2: Syntax analysis
// Recursive-descent parser that builds a syntax tree. After a syntax error it
// skips to the next ';' or '}' and carries on, so several errors are reported at once.
//
// Grammar (BNF):
//   program      -> declaration* EOF
//   declaration  -> teacherDecl | roomDecl | sectionDecl | courseDecl | scheduleBlock
//   teacherDecl  -> "teacher" ID [ STRING ] [ "max" NUMBER ] ";"
//   roomDecl     -> "room" ID "capacity" NUMBER ";"
//   sectionDecl  -> "section" ID "size" NUMBER ";"
//   courseDecl   -> "course" ID [ STRING ] "credit" NUMBER "teacher" ID ";"
//   scheduleBlock-> "schedule" ID "{" entry* "}"
//   entry        -> DAY TIME "-" TIME ":" ID "in" ID ";"
using System;
using System.Collections.Generic;
using System.Text;

namespace SchedLang
{
    // ---------------- Syntax tree ----------------
    public abstract class Decl { public int Line; }

    public class TeacherDecl : Decl { public string Name; public string FullName; public int MaxHours; }   // MaxHours 0 = no limit
    public class RoomDecl : Decl { public string Name; public int Capacity; }
    public class SectionDecl : Decl { public string Name; public int Size; }
    public class CourseDecl : Decl { public string Name; public string Title; public int Credit; public string Teacher; }
    public class ScheduleBlock : Decl { public string Section; public List<Entry> Entries = new List<Entry>(); }

    public class Entry
    {
        public int Line;
        public string Day;
        public string StartText, EndText;
        public string Course, Room;
    }

    public class ProgramNode { public List<Decl> Declarations = new List<Decl>(); }

    class ParseException : Exception { }

    public class Parser
    {
        private readonly List<Token> tokens;
        private int current = 0;
        public List<CompileMessage> Errors = new List<CompileMessage>();

        public Parser(List<Token> tokens) { this.tokens = tokens; }

        public ProgramNode ParseProgram()
        {
            var program = new ProgramNode();
            while (!Check(TokenType.EOF))
            {
                try
                {
                    program.Declarations.Add(Declaration());
                }
                catch (ParseException)
                {
                    Synchronize();
                }
            }
            return program;
        }

        private Decl Declaration()
        {
            Token t = Peek();
            switch (t.Type)
            {
                case TokenType.Teacher: return TeacherDeclaration();
                case TokenType.Room: return RoomDeclaration();
                case TokenType.Section: return SectionDeclaration();
                case TokenType.Course: return CourseDeclaration();
                case TokenType.Schedule: return Schedule();
                default:
                    Advance();
                    throw Error(t, "expected teacher, room, section, course or schedule but found '" + Describe(t) + "'");
            }
        }

        private Decl TeacherDeclaration()
        {
            Token kw = Advance();
            var d = new TeacherDecl { Line = kw.Line };
            d.Name = Expect(TokenType.Identifier, "a teacher name").Lexeme;
            d.FullName = Check(TokenType.String) ? Advance().Lexeme : d.Name;
            if (Match(TokenType.Max)) d.MaxHours = Int(Expect(TokenType.Number, "a number of hours after 'max'"));
            Expect(TokenType.Semicolon, "';'");
            return d;
        }

        private Decl RoomDeclaration()
        {
            Token kw = Advance();
            var d = new RoomDecl { Line = kw.Line };
            d.Name = Expect(TokenType.Identifier, "a room name").Lexeme;
            Expect(TokenType.Capacity, "'capacity'");
            d.Capacity = Int(Expect(TokenType.Number, "a number after 'capacity'"));
            Expect(TokenType.Semicolon, "';'");
            return d;
        }

        private Decl SectionDeclaration()
        {
            Token kw = Advance();
            var d = new SectionDecl { Line = kw.Line };
            d.Name = Expect(TokenType.Identifier, "a section name").Lexeme;
            Expect(TokenType.Size, "'size'");
            d.Size = Int(Expect(TokenType.Number, "a number after 'size'"));
            Expect(TokenType.Semicolon, "';'");
            return d;
        }

        private Decl CourseDeclaration()
        {
            Token kw = Advance();
            var d = new CourseDecl { Line = kw.Line };
            d.Name = Expect(TokenType.Identifier, "a course code").Lexeme;
            d.Title = Check(TokenType.String) ? Advance().Lexeme : d.Name;
            Expect(TokenType.Credit, "'credit'");
            d.Credit = Int(Expect(TokenType.Number, "a number after 'credit'"));
            Expect(TokenType.Teacher, "'teacher'");
            d.Teacher = Expect(TokenType.Identifier, "a teacher name").Lexeme;
            Expect(TokenType.Semicolon, "';'");
            return d;
        }

        private Decl Schedule()
        {
            Token kw = Advance();
            var block = new ScheduleBlock { Line = kw.Line };
            block.Section = Expect(TokenType.Identifier, "a section name after 'schedule'").Lexeme;
            Expect(TokenType.LBrace, "'{'");
            while (!Check(TokenType.RBrace) && !Check(TokenType.EOF))
            {
                try { block.Entries.Add(EntryRule()); }
                catch (ParseException) { Synchronize(); }
            }
            if (Check(TokenType.EOF))
                Errors.Add(new CompileMessage("Syntax", false, kw.Line, kw.Column, "schedule block for '" + block.Section + "' is missing its closing '}'"));
            else
                Advance();
            return block;
        }

        // mon 09:00 - 10:30 : CC in R1 ;
        private Entry EntryRule()
        {
            Token day = Expect(TokenType.Day, "a day (mon, tue, wed, thu, fri, sat)");
            var e = new Entry { Line = day.Line, Day = day.Lexeme };
            e.StartText = Expect(TokenType.Time, "a start time like 09:00").Lexeme;
            Expect(TokenType.Minus, "'-' between the two times");
            e.EndText = Expect(TokenType.Time, "an end time like 10:30").Lexeme;
            Expect(TokenType.Colon, "':' before the course");
            e.Course = Expect(TokenType.Identifier, "a course code").Lexeme;
            Expect(TokenType.In, "'in' before the room");
            e.Room = Expect(TokenType.Identifier, "a room name").Lexeme;
            Expect(TokenType.Semicolon, "';'");
            return e;
        }

        // ---------- error recovery ----------
        private void Synchronize()
        {
            while (!Check(TokenType.EOF))
            {
                TokenType t = Peek().Type;
                if (t == TokenType.Semicolon) { Advance(); return; }
                if (t == TokenType.RBrace || t == TokenType.Day || t == TokenType.Teacher || t == TokenType.Room ||
                    t == TokenType.Section || t == TokenType.Course || t == TokenType.Schedule) return;
                Advance();
            }
        }

        // ---------- helpers ----------
        private Token Expect(TokenType type, string what)
        {
            if (Check(type)) return Advance();
            Token at = (type == TokenType.Semicolon && current > 0) ? tokens[current - 1] : Peek();
            throw Error(at, "expected " + what + " but found '" + Describe(Peek()) + "'");
        }

        private ParseException Error(Token t, string message)
        {
            Errors.Add(new CompileMessage("Syntax", false, t.Line, t.Column, message));
            return new ParseException();
        }

        private static int Int(Token t) { int v; int.TryParse(t.Lexeme, out v); return v; }
        private static string Describe(Token t) { return t.Type == TokenType.EOF ? "end of file" : t.Lexeme; }
        private bool Match(TokenType type) { if (Check(type)) { Advance(); return true; } return false; }
        private bool Check(TokenType type) { return Peek().Type == type; }
        private Token Peek() { return tokens[current]; }
        private Token Advance() { Token t = tokens[current]; if (t.Type != TokenType.EOF) current++; return t; }
    }

    // ---------------- Tree printer ----------------
    public static class TreePrinter
    {
        public static string Print(ProgramNode p)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Program");
            foreach (var d in p.Declarations)
            {
                if (d is TeacherDecl) { var t = (TeacherDecl)d; sb.AppendLine("├─ Teacher " + t.Name + " \"" + t.FullName + "\"" + (t.MaxHours > 0 ? " max " + t.MaxHours + "h" : "")); }
                else if (d is RoomDecl) { var r = (RoomDecl)d; sb.AppendLine("├─ Room " + r.Name + " capacity " + r.Capacity); }
                else if (d is SectionDecl) { var s = (SectionDecl)d; sb.AppendLine("├─ Section " + s.Name + " size " + s.Size); }
                else if (d is CourseDecl) { var c = (CourseDecl)d; sb.AppendLine("├─ Course " + c.Name + " \"" + c.Title + "\" credit " + c.Credit + " teacher " + c.Teacher); }
                else if (d is ScheduleBlock)
                {
                    var b = (ScheduleBlock)d;
                    sb.AppendLine("├─ Schedule " + b.Section);
                    for (int i = 0; i < b.Entries.Count; i++)
                    {
                        var e = b.Entries[i];
                        sb.AppendLine("│   " + (i == b.Entries.Count - 1 ? "└─ " : "├─ ") +
                                      e.Day + " " + e.StartText + "-" + e.EndText + "  " + e.Course + " in " + e.Room);
                    }
                }
            }
            return sb.ToString();
        }
    }
}
