# SchedLang — A Domain-Specific Language and Compiler for University Timetables

SchedLang is a small declarative language for writing a university class timetable. A coordinator declares teachers, rooms, sections and courses, then lists each section's weekly classes. The SchedLang compiler, written from scratch in C#, checks the program, reports clashes and other mistakes, draws the timetable, and generates a printable HTML timetable as its target code.

Built as my Compiler Construction semester project at COMSATS University Islamabad (2026).

![SchedLang compiler IDE](docs/compiler.jpg)

## ✨ Features
- **Hand-written lexer**: no lexer or parser generator tools.
- **Recursive-descent parser** that follows a BNF grammar, builds a syntax tree and recovers after a syntax error (it skips to the next `;` or `}`), so several errors are reported in one run.
- **Semantic analysis with a symbol table**:
  - undeclared or duplicate names, and names of the wrong kind
  - invalid times, and an end time before the start time
  - a room too small for the section
  - **room, teacher and section clashes**
  - warnings for a teacher over the weekly limit, weekly hours that don't match credit hours, and courses that are never scheduled
- **Code generation**: a printable HTML timetable, plus the timetable drawn on screen.
- **Windows Forms IDE** with tabs for tokens, syntax tree, symbol table, teacher load and the drawn timetable, and an error list where double-clicking a message jumps to its line.
- **27 automated tests** covering all four phases, all passing.

## 🏗️ Compiler phases
```
Source code (.sl)
      │
      ▼
1. Lexical analysis   Lexer.cs      →  tokens
      │
      ▼
2. Syntax analysis    Parser.cs     →  syntax tree
      │
      ▼
3. Semantic analysis  Checker.cs    →  symbol table + clash detection
      │
      ▼
4. Code generation    Generator.cs  →  HTML timetable
```

## 📐 Grammar (BNF)
```
program      -> declaration* EOF
declaration  -> teacherDecl | roomDecl | sectionDecl | courseDecl | scheduleBlock
teacherDecl  -> "teacher" ID [ STRING ] [ "max" NUMBER ] ";"
roomDecl     -> "room" ID "capacity" NUMBER ";"
sectionDecl  -> "section" ID "size" NUMBER ";"
courseDecl   -> "course" ID [ STRING ] "credit" NUMBER "teacher" ID ";"
scheduleBlock-> "schedule" ID "{" entry* "}"
entry        -> DAY TIME "-" TIME ":" ID "in" ID ";"
```

## 📝 Example
A shortened version of [`sample.sl`](sample.sl):
```
teacher Ali  "Dr. Ali Khan"   max 9;
room R1 capacity 50;
section BCS5A size 45;
course CC "Compiler Construction" credit 3 teacher Ali;

schedule BCS5A {
    mon 08:30 - 10:00 : CC in R1;
    wed 08:30 - 10:00 : CC in R1;
}
```

**Error detection:** a program with mistakes on purpose. The compiler finds duplicate declarations, undeclared names, rooms that are too small, and clashes:

![Error demo](docs/error-demo.jpg)

**Generated HTML timetable (target code):**

![HTML output](docs/html-output.jpg)

**Automated tests:**

![Test results](docs/tests.jpg)

## 📂 Source files
| File | Phase | What it does |
|---|---|---|
| [`src/Lexer.cs`](src/Lexer.cs) | 1. Lexical analysis | Scans the source text into tokens; reports lexical errors with line and column |
| [`src/Parser.cs`](src/Parser.cs) | 2. Syntax analysis | Recursive-descent parser that builds the syntax tree and recovers after errors |
| [`src/Checker.cs`](src/Checker.cs) | 3. Semantic analysis | Symbol table, name resolution, time and capacity checks, clash detection, teacher load |
| [`src/Generator.cs`](src/Generator.cs) | 4. Code generation | Generates the HTML timetable and draws the grid on screen |
| [`src/TestSuite.cs`](src/TestSuite.cs) | Testing | 27 automated test cases |
| [`src/Form1.cs`](src/Form1.cs) | User interface | The compiler IDE logic |
| [`src/Program.cs`](src/Program.cs) | Entry point | Starts the application |

| [`src/Form1.Designer.cs`](src/Form1.Designer.cs) | User interface | Windows Forms layout of the IDE |
| [`src/Samples/`](src/Samples) | Examples | `fall2026.sl` (a correct timetable) and `errors.sl` (mistakes on purpose) |

## 🚀 How to run
**Requirements:** Windows, [Visual Studio 2026](https://visualstudio.microsoft.com/) (or the .NET 10 SDK)

1. Download or clone this repository:
   ```bash
   git clone https://github.com/Aishamunirweb-art/Academic-Portfolio.git
   ```
2. Open `projects/SchedLang/SchedLang.slnx` in Visual Studio.
3. Press **Ctrl+F5** (Start Without Debugging). The IDE opens with the sample timetable.
4. Click **Compile** to run all four phases, **Error demo** to see error detection, or **Tests → Run all tests** to run the 27 automated tests.

Or from the command line:
```bash
cd Academic-Portfolio/projects/SchedLang
dotnet run --project src/SchedLang.csproj
```

## 🛠️ Tech stack
C# · .NET 10 · Windows Forms · Visual Studio 2026

## 👩‍💻 Author
**Ayesha Muneer**, BS Computer Science, COMSATS University Islamabad
[GitHub](https://github.com/Aishamunirweb-art) · [Portfolio](https://ayeshamuneer-portfolio.vercel.app/)
