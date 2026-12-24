# Day 3/128: Operators and conditions

Programs start making decisions: arithmetic, comparison and logical operators, `if`/`else`, `switch` (statement and expression), ternary and null-coalescing operators.

## What I learned

- `%` is a remainder, not math modulo: the sign comes from the left operand, so `-7 % 3 == -1`.
- `byte` and `short` are promoted to `int` before arithmetic. `b = b + 1` does not compile, `b += 1` does, because the compiler inserts a cast (and hides overflow: `255 += 1` gives 0).
- `x++` returns the old value, `++x` the new one. As a standalone statement they are the same.
- `&&` and `||` short-circuit: the right side runs only if it can change the result. Order matters: `name != null && name.Length > 0`.
- Precedence: cast before `/`, `&&` before `||`, `not` before `or` in patterns. When in doubt, add parentheses.
- Guard clauses: check bad input first and `return`, so the main logic has no nesting.
- `switch` statement: every `case` must end with `break`/`return` (no fall-through, CS0163).
- `switch` expression returns a value. Arms are checked top to bottom; `_` must be last.
- `??` gives a fallback for `null`. Prefer `Console.ReadLine() ?? ""` over `Console.ReadLine()!`: the first checks, the second only silences the compiler.

## Didn't understand yet

- Exactly when `Console.ReadLine()` returns `null` (end of input stream: Ctrl+Z on Windows, Ctrl+D on Linux).
- Why C# forbids switch fall-through, and why `_` first is a compile error (CS8510).
- How a dense `switch` becomes a jump table in IL. To check in ILSpy on day 4.

## Structure

```
day003/
├── level1/   EvenOdd, MaxOfThree, IncrementQuiz, LeapYear
├── level2/   GradeCalculator, DayName (+ Profile from day 2, BusinessCard from day 1)
└── UtilityBill/
```

## How to run

```bash
dotnet run level1/LeapYear.cs
cd day003/UtilityBill && dotnet run
```

## Tasks

| # | Task | Status |
| --- | --- | --- |
| 1.1 | EvenOdd | done |
| 1.2 | MaxOfThree | done |
| 1.3 | IncrementQuiz | done |
| 1.4 | LeapYear | done |
| 2.1 | GradeCalculator | done |
| 2.2 | DayName | done |
| 2.3 | Profile: BMI category (day 2 TODO) | done |
| 2.4 | BusinessCard: missing argument (day 1 TODO) | done |
| 3 | UtilityBill | done |
| 4.1 | MiniCalculator | optional |
| 4.2 | Permissions (bit flags) | optional |

## Notes

### 1.3 IncrementQuiz

```csharp
int a = 5;
int b = a++ + ++a;   // a = 7, b = 12
```

`a++` returns 5, then `a` becomes 6. `++a` makes `a` 7 and returns 7. So `b = 5 + 7 = 12`. C# guarantees left-to-right evaluation (in C/C++ this is undefined behavior). Still, never write this in real code.

### 1.4 LeapYear

`isLeap = (div4 && !div100) || div400`

| Year | ÷4 | ÷100 | ÷400 | Leap |
| --- | --- | --- | --- | --- |
| 1900 | yes | yes | no | no |
| 2000 | yes | yes | yes | yes |
| 2024 | yes | no | no | yes |
| 2026 | no | no | no | no |

### 2.1 GradeCalculator

`>= 75 => "B"` does not need `and < 90`: arms are checked top to bottom, so scores of 90+ are already taken by the first arm. Order matters: putting `>= 60` first would give 95 a C.

### 2.2 DayName

The switch statement takes about 30 lines, the expression about 11. The expression has no `case`, no `name =` and no `break;` in every arm, because it returns one value and the assignment happens once, on the left. Declaring `string name;` without a value lets the compiler check every path: removing `default` gives CS0165.

### 2.4 BusinessCard

`args[0] ?? "Guest"` does not work: `args[0]` throws `IndexOutOfRangeException` before `??` runs, and `??` only handles `null`, not a missing element. Fix: `args.Length > 0 ? args[0] : "Guest"`.

### Pattern precedence trap

`x is not "y" or "n"` means `(not "y") or "n"`, so `"n"` is rejected. Correct: `x is not ("y" or "n")`, or `x is not "y" and not "n"` (De Morgan).

### UtilityBill

Example tariffs (made up for practice, not real):

| Service | Rate (UZS) |
| --- | --- |
| Electricity 0–200 kWh | 600 |
| Electricity 201–1000 kWh | 1,000 |
| Electricity over 1000 kWh | 1,500 |
| Gas, Nov–Mar | 1,500 per m³ |
| Gas, Apr–Oct | 1,200 per m³ |
| Water | 3,000 per m³ |
| Benefit | −10% of subtotal |

Test results:

| Month | kWh | Gas m³ | Water m³ | Benefit | Total |
| --- | --- | --- | --- | --- | --- |
| 12 | 350 | 120 | 8 | y | 426,600 |
| 12 | 350 | 120 | 8 | n | 474,000 |
| 7 | 1200 | 50 | 10 | n | 1,310,000 |

Enter numbers without thousand separators: a comma is read as a decimal point, so `1,200` becomes `1.2`.

## Review: closing Q&A

Score: 53/100. Main weakness: I say *what* but not *why*. Every answer needs a "because".

| # | Question | Correct answer |
| --- | --- | --- |
| 1 | `-7 % 3` | −1, because division truncates toward zero. `x % 2 == 1` fails for negative odd numbers; use `!= 0` |
| 2 | `b = b + 1` vs `b += 1` | `byte + int` is `int`, no implicit `int → byte` (CS0266). `+=` adds `(byte)(...)` |
| 3 | `x++` vs `++x` | Old vs new value returned. No difference as a standalone statement |
| 4 | `&&` vs `&` | `&` on `bool` is logical without short-circuit. Swapping the order throws `NullReferenceException` |
| 5 | `a \|\| b && c` | `a \|\| (b && c)`. Parentheses make the intent explicit |
| 6 | `if (x = 5)` | C# needs `bool`. In C any non-zero int is true, so it compiles and is always true |
| 7 | Missing `break` | Compile error in C# (CS0163). Fall-through was a classic C bug |
| 8 | `_` first | Compile error (CS8510): later arms can never match |
| 9 | `!` vs `?? ""` | `??` really checks for `null`; `!` only silences the warning |
| 10 | Dense `switch` in IL | One `switch` instruction (jump table): direct jump by index, instead of checking each `else if` |
