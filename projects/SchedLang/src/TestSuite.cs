// SchedLang - Automated test suite
// Each test feeds a small SchedLang program through the compiler and checks the result:
//   - token tests check the exact token types the lexer produces
//   - compile tests check the number of errors and that the expected message appears
//   - generator tests check the HTML target code
// Run from the "Tests" tab in the app.
using System;
using System.Collections.Generic;
using System.Linq;

namespace SchedLang
{
    public class TestResult
    {
        public int Number;
        public string Phase, Name, Expected, Actual;
        public bool Passed;
    }

    public static class TestSuite
    {
        // A small valid program that the other tests build on
        private const string Decls =
            "teacher Ali \"Dr. Ali Khan\" max 9;\n" +
            "teacher Sara \"Ms. Sara Ahmed\" max 3;\n" +
            "room R1 capacity 50;\n" +
            "room R2 capacity 30;\n" +
            "section A size 45;\n" +
            "section B size 25;\n" +
            "course CC \"Compiler Construction\" credit 3 teacher Ali;\n" +
            "course DB \"Database Systems\" credit 3 teacher Sara;\n";

        private class Outcome
        {
            public List<Token> Tokens;
            public List<CompileMessage> Errors, Warnings;
            public Checker Checker;
        }

        private static Outcome Compile(string src)
        {
            var lexer = new Lexer(src);
            var tokens = lexer.Tokenize();
            var parser = new Parser(tokens);
            var tree = parser.ParseProgram();
            var checker = new Checker();
            checker.Check(tree);
            return new Outcome
            {
                Tokens = tokens,
                Errors = lexer.Errors.Concat(parser.Errors).Concat(checker.Errors).ToList(),
                Warnings = checker.Warnings,
                Checker = checker
            };
        }

        public static List<TestResult> RunAll()
        {
            var results = new List<TestResult>();

            // ---------------- Phase 1: lexical analysis ----------------
            TokenTest(results, "Schedule entry is split into the right tokens",
                "mon 09:30 - 10:00 : CC in R1;",
                "Day Time Minus Time Colon Identifier In Identifier Semicolon EOF");
            TokenTest(results, "Comments are skipped",
                "// line comment\n/* block\ncomment */ room R1 capacity 50;",
                "Room Identifier Capacity Number Semicolon EOF");
            TokenTest(results, "Text in quotes is one String token",
                "teacher Ali \"Dr. Ali Khan\";",
                "Teacher Identifier String Semicolon EOF");
            ErrorTest(results, "Lexical", "Badly written time is rejected", "room R1 capacity 50; mon 9:5", "invalid time '9:5'");
            ErrorTest(results, "Lexical", "Unknown character is rejected", "room R1 capacity 50 @;", "invalid character '@'");
            ErrorTest(results, "Lexical", "Unclosed text is reported", "teacher Ali \"Dr. Ali;", "text is not closed");
            ErrorTest(results, "Lexical", "Unclosed comment is reported", "room R1 capacity 50; /* oops", "comment is not closed");

            // ---------------- Phase 2: syntax analysis ----------------
            ErrorTest(results, "Syntax", "Missing ';' is reported on its own line", "room R1 capacity 50\nroom R2 capacity 30;", "line 1", "expected ';'");
            ErrorTest(results, "Syntax", "Missing '-' between times", Decls + "schedule A { mon 09:00 10:00 : CC in R1; }", "expected '-' between the two times");
            ErrorTest(results, "Syntax", "Missing '}' at end of schedule", Decls + "schedule A { mon 09:00 - 10:00 : CC in R1;", "missing its closing '}'");
            ErrorTest(results, "Syntax", "Statement with an unknown start", "hello world;", "expected teacher, room, section, course or schedule");
            CountTest(results, "Syntax", "Error recovery: two mistakes, two errors in one run",
                "room R1 capacity;\nroom R2 50;\nroom R3 capacity 40;", 2, 0);

            // ---------------- Phase 3: semantic analysis ----------------
            CountTest(results, "Semantic", "Correct program compiles with 0 errors",
                Decls + "schedule A {\n mon 08:30 - 10:00 : CC in R1;\n wed 08:30 - 10:00 : CC in R1;\n}\n" +
                "schedule B {\n tue 09:00 - 10:30 : DB in R2;\n thu 09:00 - 10:30 : DB in R2;\n}", 0, 4);
            ErrorTest(results, "Semantic", "Name declared twice", "room R1 capacity 50;\nroom R1 capacity 60;", "already declared as a room");
            ErrorTest(results, "Semantic", "Course that was never declared", Decls + "schedule A { mon 09:00 - 10:00 : OS in R1; }", "course 'OS' is not declared");
            ErrorTest(results, "Semantic", "Wrong kind of name (teacher used as room)", Decls + "schedule A { mon 09:00 - 10:00 : CC in Ali; }", "'Ali' is a teacher, not a room");
            ErrorTest(results, "Semantic", "Class ends before it starts", Decls + "schedule A { mon 11:00 - 10:00 : CC in R1; }", "ends (10:00) before it starts (11:00)");
            ErrorTest(results, "Semantic", "Time that does not exist", Decls + "schedule A { mon 25:00 - 26:00 : CC in R1; }", "'25:00' is not a real time");
            ErrorTest(results, "Semantic", "Room too small for the section", Decls + "schedule A { mon 09:00 - 10:00 : CC in R2; }", "too small for A");
            ErrorTest(results, "Semantic", "Room clash (two sections, same room, same time)",
                Decls + "schedule A { mon 09:00 - 10:30 : CC in R1; }\nschedule B { mon 10:00 - 11:00 : DB in R1; }", "room clash");
            ErrorTest(results, "Semantic", "Teacher clash (same teacher in two rooms)",
                Decls + "schedule A { mon 09:00 - 10:30 : CC in R1; }\nschedule B { mon 09:30 - 10:30 : CC in R2; }", "teacher clash");
            ErrorTest(results, "Semantic", "Section clash (one section, two classes at once)",
                Decls + "schedule B { mon 09:00 - 10:30 : CC in R1; mon 10:00 - 11:00 : DB in R2; }", "section clash");
            CountTest(results, "Semantic", "Back-to-back classes (10:00 end, 10:00 start) do not clash",
                Decls + "schedule A { mon 08:30 - 10:00 : CC in R1; mon 10:00 - 11:30 : CC in R1; }", 0, 2);
            WarningTest(results, "Teacher over weekly limit gives a warning",
                Decls + "schedule B { mon 09:00 - 11:00 : DB in R2; tue 09:00 - 11:00 : DB in R2; }", "more than the limit of 3");
            WarningTest(results, "Hours not matching credit hours gives a warning",
                Decls + "schedule A { mon 09:00 - 10:00 : CC in R1; }", "has 1 h/week but is 3 credit hours");

            // ---------------- Phase 4: code generation ----------------
            {
                var o = Compile(Decls + "schedule A { mon 08:30 - 10:00 : CC in R1; }");
                string html = HtmlGenerator.Generate(o.Checker.Classes, o.Checker.Loads, "Test");
                bool ok = html.Contains("Section A") && html.Contains("08:30–10:00") && html.Contains("Dr. Ali Khan") && html.Contains("Room R1");
                Add(results, "Code gen", "HTML timetable contains the class", "Section A, 08:30–10:00, Dr. Ali Khan, Room R1",
                    ok ? "all found in HTML" : "missing in HTML", ok);
            }
            {
                var o = Compile(Decls.Replace("\"Compiler Construction\"", "\"<b>CC</b>\"") + "schedule A { mon 08:30 - 10:00 : CC in R1; }");
                string html = HtmlGenerator.Generate(o.Checker.Classes, o.Checker.Loads, "Test");
                bool ok = html.Contains("&lt;b&gt;CC&lt;/b&gt;") && !html.Contains("<b>CC</b>");
                Add(results, "Code gen", "Special characters are escaped in HTML", "<b> written as &lt;b&gt;",
                    ok ? "escaped" : "not escaped", ok);
            }

            return results;
        }

        // ---------------- helpers ----------------
        private static void TokenTest(List<TestResult> r, string name, string src, string expectedTypes)
        {
            var o = Compile(src);
            string actual = string.Join(" ", o.Tokens.Select(t => t.Type.ToString()));
            Add(r, "Lexical", name, expectedTypes, actual, actual == expectedTypes);
        }

        private static void ErrorTest(List<TestResult> r, string phase, string name, string src, params string[] mustContain)
        {
            var o = Compile(src);
            var hit = o.Errors.FirstOrDefault(e => e.Phase == phase && mustContain.All(s => e.ToString().Contains(s)));
            Add(r, phase, name, phase + " error: " + string.Join(" … ", mustContain),
                hit != null ? hit.ToString() : (o.Errors.Count == 0 ? "no errors" : o.Errors[0].ToString()), hit != null);
        }

        private static void WarningTest(List<TestResult> r, string name, string src, string mustContain)
        {
            var o = Compile(src);
            var hit = o.Warnings.FirstOrDefault(w => w.Message.Contains(mustContain));
            Add(r, "Semantic", name, "warning: " + mustContain,
                hit != null ? hit.ToString() : "no such warning", hit != null && o.Errors.Count == 0);
        }

        private static void CountTest(List<TestResult> r, string phase, string name, string src, int errors, int classes)
        {
            var o = Compile(src);
            string expected = errors + " error(s)" + (classes > 0 ? ", " + classes + " classes" : "");
            string actual = o.Errors.Count + " error(s)" + (classes > 0 ? ", " + o.Checker.Classes.Count + " classes" : "");
            Add(r, phase, name, expected, actual, o.Errors.Count == errors && (classes == 0 || o.Checker.Classes.Count == classes));
        }

        private static void Add(List<TestResult> r, string phase, string name, string expected, string actual, bool passed)
        {
            r.Add(new TestResult { Number = r.Count + 1, Phase = phase, Name = name, Expected = expected, Actual = actual, Passed = passed });
        }
    }
}
