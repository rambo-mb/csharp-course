# Day 2: Variables, Data Types and User Input

Day 2 of my 128-day .NET backend challenge. Topics: variables, built-in types and their sizes, literals, integer division, overflow, `double` vs `decimal`, type conversions, rounding, reading user input and culture-aware parsing.

## What I learned

- Every C# keyword type is an alias for a .NET type with a fixed size: `int` is always `System.Int32` (4 bytes), `float` is `System.Single`, `short` is `System.Int16`.
- `7 / 2` is `3`: integer division drops the fraction. The cast must happen before the division: `(double)7 / 2` is `3.5`, `(double)(7 / 2)` is `3`.
- Integer overflow wraps around silently by default; `checked` turns it into `OverflowException`.
- `double` stores numbers in binary, so `0.1 + 0.2` is `0.30000000000000004`. `decimal` stores them in base 10, so money uses `decimal`.
- `double.Parse` depends on the computer's culture. Input is parsed with `CultureInfo.InvariantCulture`.

## Didn't understand yet

- Culture-aware parsing: I solved it in task 2.3 but could not explain it in the closing Q&A.
- What the `?` in `string?` means and when `Console.ReadLine()` returns `null`.
- How `Convert` differs from `Parse` and a cast.

## Structure

```
day002/
├── level1/            # single-file programs (tasks 1.x and 3.x)
├── Profile/           # profile form and BMI calculator (tasks 2.x)
└── CurrencyConverter/ # UZS converter (task 4.1)
```

## How to run

```bash
dotnet run day002/level1/task1_1.cs
dotnet run --project day002/Profile
dotnet run --project day002/CurrencyConverter
```

## Tasks

- [x] 1.1 Table of numeric type ranges and sizes
- [x] 1.2 .NET type names and literal suffixes
- [x] 1.3 Integer division, remainder and casts
- [x] 2.1 Profile form with user input
- [x] 2.2 BMI calculator
- [x] 2.3 Culture-independent decimal parsing
- [x] 3.1 `0.1 + 0.2` with `double`, `float` and `decimal`
- [x] 3.2 Integer overflow and `checked`
- [x] 3.3 Casting vs rounding
- [x] 4.1 UZS currency converter with culture formats
- [ ] 4.2 `Length` of a string with emoji (optional)

## Notes

### Built-in types

| C#        | .NET             | Bytes | Range or precision    |
| --------- | ---------------- | ----- | --------------------- |
| `byte`    | `System.Byte`    | 1     | 0 to 255              |
| `short`   | `System.Int16`   | 2     | −32,768 to 32,767     |
| `int`     | `System.Int32`   | 4     | about ±2.1 billion    |
| `long`    | `System.Int64`   | 8     | about ±9.2 × 10¹⁸     |
| `float`   | `System.Single`  | 4     | ~7 digits             |
| `double`  | `System.Double`  | 8     | ~15–17 digits         |
| `decimal` | `System.Decimal` | 16    | 28–29 digits, base 10 |
| `char`    | `System.Char`    | 2     | one UTF-16 code unit  |
| `bool`    | `System.Boolean` | 1     | `true` / `false`      |

### Literals and suffixes (task 1.2)

- An integer literal is `int`, a fractional literal is `double`.
- `float f = 1.5;` and `decimal d = 1.5;` fail with `CS0664`: use `1.5f` and `1.5m`.
- `long c = int.MaxValue + 1;` fails with `CS0220`: the addition happens in `int` before the assignment. `int.MaxValue + 1L` works.
- There is no suffix for `byte` or `short`: an `int` constant that fits is converted automatically.

### Overflow (task 3.2)

`int.MaxValue + 1` gives `-2147483648`: the sign bit becomes `1` (two's complement). C# does not check at run time by default because checks cost time; constant expressions are always checked at compile time. Inside `checked { }` the IL uses `add.ovf` instead of `add` and throws `OverflowException`. Whole project: `<CheckForOverflowUnderflow>true</CheckForOverflowUnderflow>`.

### Why `0.1 + 0.2 != 0.3` (task 3.1)

A fraction is exact in binary only if its denominator is a power of 2. `0.1 = 1/10` repeats forever in binary, like `1/3 = 0.333...` in decimal, so it is rounded to fit 52 bits. The small errors of `0.1` and `0.2` add up. `float` printed `0.3` only because its nearest value happens to print that way: its error is larger (`1.1f + 2.2f` prints `3.3000002`). `decimal` stores `0.1` as `1 × 10⁻¹`, exactly. Never compare `double` values with `==`; use `Math.Abs(a - b) < 1e-9`.

### Conversions

| Way           | Example                      | Notes                                                                |
| ------------- | ---------------------------- | -------------------------------------------------------------------- |
| Implicit      | `long l = 42;`               | no loss of magnitude, but `long` → `float` can lose precision        |
| Explicit cast | `(int)3.9` → `3`             | truncates toward zero; `(int)3_000_000_000L` keeps the low 32 bits   |
| `Parse`       | `int.Parse("42")`            | throws `FormatException` on bad input                                |
| `TryParse`    | `int.TryParse(s, out int n)` | returns `false`; `n` becomes `0`, so check the `bool`, not the value |
| `Convert`     | `Convert.ToInt32(2.5)` → `2` | many source types, `null` → `0`, rounds with banker's rounding       |

### Rounding (task 3.3)

| Expression             | Result |
| ---------------------- | ------ |
| `(int)2.5`             | 2      |
| `(int)-2.5`            | -2     |
| `Convert.ToInt32(2.5)` | 2      |
| `Convert.ToInt32(3.5)` | 4      |
| `Math.Round(2.5)`      | 2      |

.NET rounds midpoints to the nearest even number (banker's rounding) so that errors cancel out in sums. School rounding needs `MidpointRounding.AwayFromZero`. With money, always state the rounding mode.

### Culture and parsing (task 2.3)

`double.Parse` uses the computer's culture. With `uz-Latn-UZ` or `ru-RU`, `"1.75"` throws. With `en-US`, `"1,75"` silently becomes `175`, because the comma is a thousands separator. Fix:

```csharp
double.Parse(input.Replace(',', '.'), CultureInfo.InvariantCulture);
```

### Reading input

`Console.ReadLine()` always returns text, and its type is `string?`: it returns `null` when the input stream ends. The `!` in `Console.ReadLine()!` tells the compiler I take responsibility that it is not `null`.

### Currency converter (task 4.1)

`decimal` amounts, `const` rates, results formatted per culture with `ToString("C2", culture)`: `$118.58`, `113,64 €`, `9 375,00 ₽`. Input is parsed with `InvariantCulture`, and spaces are removed first so `1 500 000` works.

## Extra Q&A

### Where does a value live?

It depends on the variable's lifetime, not on its type. A local `int` lives in the method's stack frame; an `int` field lives inside its object on the heap. A local moves to the heap when a lambda captures it or when it crosses an `await`.

### The stack and the GC

A method's stack frame is freed when the method returns, without the GC. The GC still reads the stack: references in stack slots and in static fields are GC roots. An object is alive while a path from a root reaches it. Setting a reference to `null` does not delete the object; it is collected at the next GC once no path is left. A static field keeps its object alive until the field is cleared or the process ends, which is the classic managed memory leak.

### Boxing

`object box = 42;` allocates a heap object (24 bytes on 64-bit) and copies the value into it. Changing the original later does not change the box. Unboxing must use the exact type: `(long)box` throws `InvalidCastException`; `long l = (int)box;` works. `GetType()` on a value type also boxes.

### `int?` vs `string?`

`int?` is `Nullable<int>`, a struct with `hasValue` and `value` fields (8 bytes). Its `null` means "no value inside", so `x.HasValue` is always safe. `x.Value` throws `InvalidOperationException` when empty; `x ?? -1` and `GetValueOrDefault()` do not. `string?` is only a compiler annotation. A `null` string is a zero address, so `s.Length` throws `NullReferenceException`: C# calls instance methods with `callvirt`, which checks for `null`.

### Struct or class

A type defined by its value (`Weight`, `Point`, `DateTime`) is a `readonly record struct`: small, copied, compared by value, never `null`. A type with an identity that changes over time (`User`, `Order`) is a `class`: shared by reference, compared by identity.

### `const` vs `static readonly`

A `const` value is copied into every assembly that uses it at compile time (`ldc.i4.s 100`). Changing it in a library does nothing until the callers are recompiled. `static readonly` is read at run time (`ldsfld`). Use `const` only for values that never change.

### Smaller facts

- `@class` is a verbatim identifier: it lets a keyword be used as a name (HTML attributes, other .NET languages, generated code).
- Sibling blocks may reuse a local name; a nested block may not (`CS0136`), so a name has one meaning per block.
- `sizeof(int)` is the constant `4`; `sizeof(string)` is `CS0208` because a string has no fixed size.
- `dynamic` moves type checking to run time; it compiles to `object` and is rarely the right choice in backend code.

### What happens on the first call of a method

The first call goes through a stub to the JIT, which compiles the method (Tier 0) and patches the entry point. Later calls jump straight to native code. After about 30 calls the method is recompiled with full optimization (Tier 1) in the background. That is why the first request to a server is slow. ReadyToRun pre-compiles code but keeps IL, so the JIT can still run; Native AOT removes IL and the JIT completely.
