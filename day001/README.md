# Day 1: How C# Code Runs

Day 1 of my 128-day .NET backend challenge. Topic: how C# source code becomes machine code (Roslyn, IL, CLR, JIT), plus console output basics.

## What I learned

- Roslyn compiles C# into IL (Intermediate Language) and stores it in an assembly (`.dll`) together with metadata.
- At run time the CLR loads the assembly and the JIT compiles each method to machine code the first time it is called.
- Managed code gets memory management, type safety and bounds checks from the CLR.
- A namespace is a logical group of types; an assembly is a physical file. One namespace can span several assemblies.
- Errors found at compile time are cheap; errors found at run time are expensive.

## Structure

```
day001/
├── level1/          # small single-file programs (task 1.x)
│   ├── task1_1.cs
│   ├── task1_2.cs
│   └── task1_3.cs
└── BusinessCard/    # console project (tasks 2.x and 3.x)
```

## How to run

```bash
# Level 1: file-based programs (.NET 10+)
dotnet run day001/level1/task1_1.cs

# Business card
dotnet run --project day001/BusinessCard -- Izzatjon
```

## Tasks

- [x] 1.1 Three ways to print text
- [x] 1.2 `Write` vs `WriteLine`
- [x] 1.3 Escape sequences and verbatim strings
- [x] 2.1 Business card in a frame
- [x] 2.2 Colors
- [x] 2.3 Centered ASCII logo with a raw string literal
- [x] 3.1 Classic `Main(string[] args)`
- [x] 3.2 Reading IL with ILSpy
- [x] 3.3 Build output files
- [ ] 4.x Self-contained publish and Native AOT (postponed to day 73)

## Notes

### Three ways to build a string (task 1.1)

| Syntax        | Compiles to                                                          | When errors show up |
| ------------- | -------------------------------------------------------------------- | ------------------- |
| `a + " " + b` | `string.Concat`                                                      | compile time        |
| `$"{a} {b}"`  | `string.Concat` (strings only) or `DefaultInterpolatedStringHandler` | compile time        |
| `"{0} {1}"`   | `string.Format`, parsed at run time                                  | run time            |

Experiment: `Console.WriteLine("{0} {2}", a, b)` compiles but throws `FormatException` at run time, because the format string is just text to the compiler. A typo inside `$"..."` gives `CS0103` at compile time instead.

### Write vs WriteLine (task 1.2)

`WriteLine` adds a line break **after** the text, not before. An empty `Console.WriteLine()` writes `Environment.NewLine`: `\r\n` on Windows, `\n` on Linux and macOS.

### String literals (task 1.3)

| Literal           | Quote | Backslash | Escapes like `\t` |
| ----------------- | ----- | --------- | ----------------- |
| Regular `"..."`   | `\"`  | `\\`      | yes               |
| Verbatim `@"..."` | `""`  | `\`       | no                |
| Raw `"""..."""`   | `"`   | `\`       | no                |

In a raw string, the column of the closing `"""` decides how much indentation is removed from every line.

### Alignment (task 2.1)

`{value,-37}` pads the value to 37 characters, left-aligned; `{value,37}` right-aligns it. A longer value is not cut, so the width must fit the longest value.

### Missing argument (task 3.1)

`dotnet run` without a name throws `IndexOutOfRangeException`: `args` is empty and the CLR checks array bounds on every access. In C++ the same code could silently read random memory. Fix planned for day 3 (conditions).

### Implicit usings

`Console` works without `using System;` because `<ImplicitUsings>enable</ImplicitUsings>` makes the SDK generate `obj/.../BusinessCard.GlobalUsings.g.cs` with `global using` lines. Turning it off gives `CS0103` for every `Console`. `using` exists only for the compiler: IL always contains full names.

### IL findings (task 3.2)

- `.entrypoint` marks `Main` as the method the CLR starts from.
- IL is stack-based: `ldstr` pushes a string onto the stack, `call` pops the arguments and calls a method.
- Methods are written with full names: `[System.Console]System.Console::WriteLine(string)`, that is `[assembly]Namespace.Type::Method`.
- `args[0]` becomes `ldarg.0`, `ldc.i4.0`, `ldelem.ref`; the bounds check happens in `ldelem.ref`.
- Local variables have no names in IL, only indexes. Names live in the `.pdb` file.
- `ConsoleColor.Cyan` is just `11`: enums are numbers.
- `Console.ForegroundColor = ...` is a call to `set_ForegroundColor`: properties are methods.
- The raw string logo became one ordinary string with `\r\n` line breaks.
- `Console` lives in the `System` namespace but in the `System.Console` assembly.

### Debug vs Release

|                     | Debug                | Release                          |
| ------------------- | -------------------- | -------------------------------- |
| Code size of `Main` | 586 bytes            | 537 bytes                        |
| `nop` instructions  | yes, for breakpoints | none                             |
| Local variables     | 14                   | 13 (the logo stays on the stack) |

Roslyn optimizes very little even in Release; most optimization (inlining, registers) is done later by the JIT.

### Build output (task 3.3)

| File                              | Purpose                                                                       |
| --------------------------------- | ----------------------------------------------------------------------------- |
| `BusinessCard.dll`                | the assembly: IL and metadata                                                 |
| `BusinessCard.exe`                | apphost: a small native launcher that starts the runtime and loads the `.dll` |
| `BusinessCard.pdb`                | debug symbols: maps IL to source lines and keeps local variable names         |
| `BusinessCard.deps.json`          | the list of dependencies the runtime must resolve                             |
| `BusinessCard.runtimeconfig.json` | which .NET runtime and version to run on                                      |

`bin/` and `obj/` are build output and are listed in `.gitignore`: they are regenerated on every build. `obj/` also holds incremental-build caches, which is why a second build with no changes takes under a second.

## Review: closing Q&A

Points I got wrong or missed at first, and the correct answers:

- **When the JIT runs.** It compiles each method the first time that method is called, not the whole program at start-up. Methods that are never called are never compiled.
- **Tiered compilation.** Tier 0 compiles a method quickly without optimization, so the app starts fast. If the method is called often (about 30 times), it is recompiled with full optimization (Tier 1).
- **The cost of JIT** is paid at start-up, not at compile time.
- **`int` is always 32 bits** in C#. It is an alias for `System.Int32`: the same type with a shorter name. Size depending on the platform is a C/C++ thing (in C#, only `nint` does that).
- **Namespace vs assembly** works both ways: one assembly can hold many namespaces, and one namespace (`System`) can be split across many assemblies.
- **Top-level statements.** The compiler generates a hidden `Program` class with an entry method named `<Main>$`. Only one file per project can use them.
- **SDK vs runtime.** A server needs only the runtime (the ASP.NET Core Runtime for web apps), or nothing at all for self-contained and Native AOT builds.
- **Native AOT** fits CLI tools, serverless functions and small containers. It does not fit code that relies on reflection, or long-running servers where the JIT's run-time optimizations pay off.
