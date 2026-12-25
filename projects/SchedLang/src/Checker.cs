// SchedLang - Phase 3: Semantic analysis
// Builds the symbol table and checks meaning:
//   errors  : undeclared or duplicate names, wrong kind of name, invalid times,
//             end before start, room too small, and CLASHES (same room, same
//             teacher or same section at overlapping times on the same day)
//   warnings: teacher over their weekly limit, weekly hours not matching credit hours
using System;
using System.Collections.Generic;
using System.Linq;

namespace SchedLang
{
    public class Symbol
    {
        public string Name;
        public string Kind;      // teacher, room, section, course
        public string Details;
        public int Line;
        public Decl Node;
    }

    public class SymbolTable
    {
        public List<Symbol> Entries = new List<Symbol>();
        private readonly Dictionary<string, Symbol> byName = new Dictionary<string, Symbol>();

        public bool Declare(Symbol s)
        {
            if (byName.ContainsKey(s.Name)) return false;
            byName[s.Name] = s;
            Entries.Add(s);
            return true;
        }

        public Symbol Lookup(string name)
        {
            Symbol s;
            return byName.TryGetValue(name, out s) ? s : null;
        }
    }

    // One class meeting after checking, with every name resolved.
    public class ClassSlot
    {
        public string Section, Course, CourseTitle, Teacher, TeacherName, Room, Day;
        public int Start, End;          // minutes from midnight
        public string StartText, EndText;
        public int Line;
        public bool HasClash;
        public double Hours { get { return (End - Start) / 60.0; } }
    }

    public class TeacherLoad
    {
        public string Teacher, FullName;
        public int Classes;
        public double Hours;
        public int MaxHours;
    }

    public class Checker
    {
        public static readonly string[] Days = { "mon", "tue", "wed", "thu", "fri", "sat" };

        public SymbolTable Symbols = new SymbolTable();
        public List<CompileMessage> Errors = new List<CompileMessage>();
        public List<CompileMessage> Warnings = new List<CompileMessage>();
        public List<ClassSlot> Classes = new List<ClassSlot>();
        public List<TeacherLoad> Loads = new List<TeacherLoad>();

        public void Check(ProgramNode program)
        {
            // Pass 1: declarations -> symbol table
            foreach (var d in program.Declarations)
            {
                if (d is TeacherDecl) { var t = (TeacherDecl)d; Declare(t.Name, "teacher", t.FullName + (t.MaxHours > 0 ? ", max " + t.MaxHours + " h/week" : ""), d); }
                else if (d is RoomDecl) { var r = (RoomDecl)d; Declare(r.Name, "room", "capacity " + r.Capacity, d); }
                else if (d is SectionDecl) { var s = (SectionDecl)d; Declare(s.Name, "section", s.Size + " students", d); }
                else if (d is CourseDecl) { var c = (CourseDecl)d; Declare(c.Name, "course", c.Title + ", " + c.Credit + " credit, " + c.Teacher, d); }
            }

            // Courses must point at a declared teacher
            foreach (var c in program.Declarations.OfType<CourseDecl>())
                Expect(c.Teacher, "teacher", c.Line);

            // Pass 2: schedule entries
            var scheduled = new HashSet<string>();
            foreach (var b in program.Declarations.OfType<ScheduleBlock>())
            {
                var section = Expect(b.Section, "section", b.Line);
                if (section != null && !scheduled.Add(b.Section))
                    Error(b.Line, "section '" + b.Section + "' has more than one schedule block");

                foreach (var e in b.Entries) CheckEntry(e, b.Section, section);
            }

            FindClashes();
            CheckLoadsAndCredits(program);
        }

        private void CheckEntry(Entry e, string sectionName, Symbol section)
        {
            var course = Expect(e.Course, "course", e.Line);
            var room = Expect(e.Room, "room", e.Line);

            int start = ToMinutes(e.StartText, e.Line), end = ToMinutes(e.EndText, e.Line);
            if (start < 0 || end < 0) return;
            if (end <= start) { Error(e.Line, "class ends (" + e.EndText + ") before it starts (" + e.StartText + ")"); return; }
            if (start < 7 * 60 || end > 20 * 60) Warning(e.Line, "class at " + e.StartText + "-" + e.EndText + " is outside 07:00-20:00");

            if (section != null && room != null)
            {
                int size = ((SectionDecl)section.Node).Size, cap = ((RoomDecl)room.Node).Capacity;
                if (cap < size) Error(e.Line, "room " + e.Room + " (capacity " + cap + ") is too small for " + sectionName + " (" + size + " students)");
            }

            if (course == null || room == null || section == null) return;

            var cd = (CourseDecl)course.Node;
            var teacher = Symbols.Lookup(cd.Teacher);
            Classes.Add(new ClassSlot
            {
                Section = sectionName, Course = cd.Name, CourseTitle = cd.Title,
                Teacher = cd.Teacher,
                TeacherName = (teacher != null && teacher.Node is TeacherDecl) ? ((TeacherDecl)teacher.Node).FullName : cd.Teacher,
                Room = e.Room, Day = e.Day, Start = start, End = end,
                StartText = e.StartText, EndText = e.EndText, Line = e.Line
            });
        }

        private void FindClashes()
        {
            for (int i = 0; i < Classes.Count; i++)
                for (int j = i + 1; j < Classes.Count; j++)
                {
                    var a = Classes[i]; var b = Classes[j];
                    if (a.Day != b.Day || a.Start >= b.End || b.Start >= a.End) continue;   // no overlap

                    string when = b.Day + " " + b.StartText + "-" + b.EndText;
                    if (a.Room == b.Room)
                        Clash(a, b, "room clash: " + b.Room + " is already booked for " + a.Course + " (" + a.Section + ", line " + a.Line + ") on " + when);
                    if (a.Teacher == b.Teacher)
                        Clash(a, b, "teacher clash: " + b.TeacherName + " already teaches " + a.Course + " (" + a.Section + ", line " + a.Line + ") on " + when);
                    if (a.Section == b.Section)
                        Clash(a, b, "section clash: " + b.Section + " already has " + a.Course + " (line " + a.Line + ") on " + when);
                }
        }

        private void Clash(ClassSlot a, ClassSlot b, string msg)
        {
            a.HasClash = b.HasClash = true;
            Error(b.Line, msg);
        }

        private void CheckLoadsAndCredits(ProgramNode program)
        {
            foreach (var t in program.Declarations.OfType<TeacherDecl>())
            {
                var mine = Classes.Where(c => c.Teacher == t.Name).ToList();
                var load = new TeacherLoad { Teacher = t.Name, FullName = t.FullName, Classes = mine.Count, Hours = mine.Sum(c => c.Hours), MaxHours = t.MaxHours };
                Loads.Add(load);
                if (t.MaxHours > 0 && load.Hours > t.MaxHours)
                    Warning(t.Line, t.FullName + " teaches " + load.Hours + " h/week, more than the limit of " + t.MaxHours);
            }

            foreach (var group in Classes.GroupBy(c => c.Section + "|" + c.Course))
            {
                var first = group.First();
                var cs = Symbols.Lookup(first.Course);
                if (cs == null) continue;
                int credit = ((CourseDecl)cs.Node).Credit;
                double hours = group.Sum(c => c.Hours);
                if (Math.Abs(hours - credit) > 0.01)
                    Warning(first.Line, first.Course + " for " + first.Section + " has " + hours + " h/week but is " + credit + " credit hours");
            }

            foreach (var c in program.Declarations.OfType<CourseDecl>())
                if (!Classes.Any(x => x.Course == c.Name))
                    Warning(c.Line, "course " + c.Name + " is declared but never scheduled");
        }

        // ---------- helpers ----------
        private void Declare(string name, string kind, string details, Decl node)
        {
            var existing = Symbols.Lookup(name);
            if (existing != null)
            {
                Error(node.Line, "'" + name + "' is already declared as a " + existing.Kind + " on line " + existing.Line);
                return;
            }
            Symbols.Declare(new Symbol { Name = name, Kind = kind, Details = details, Line = node.Line, Node = node });
        }

        // Looks a name up and checks it is the right kind. Returns null (and reports) if not.
        private Symbol Expect(string name, string kind, int line)
        {
            var s = Symbols.Lookup(name);
            if (s == null) { Error(line, kind + " '" + name + "' is not declared"); return null; }
            if (s.Kind != kind) { Error(line, "'" + name + "' is a " + s.Kind + ", not a " + kind); return null; }
            return s;
        }

        private int ToMinutes(string text, int line)
        {
            var parts = text.Split(':');
            int h = int.Parse(parts[0]), m = int.Parse(parts[1]);
            if (h > 23 || m > 59) { Error(line, "'" + text + "' is not a real time"); return -1; }
            return h * 60 + m;
        }

        private void Error(int line, string msg) { Errors.Add(new CompileMessage("Semantic", false, line, 0, msg)); }
        private void Warning(int line, string msg) { Warnings.Add(new CompileMessage("Semantic", true, line, 0, msg)); }
    }
}
