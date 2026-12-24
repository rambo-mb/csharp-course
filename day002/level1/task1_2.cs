byte byteVariable = 1;
short shortVariable = 1;
int intVariable = 100;
long longVariable = 1_000_000L;
float floatVariable = 1.2f;
decimal decimalVariable = 1.5m;
double doubleVariable = 1.3;

System.Console.WriteLine(byteVariable.GetType());
System.Console.WriteLine(shortVariable.GetType());
System.Console.WriteLine(intVariable.GetType());
System.Console.WriteLine(longVariable.GetType());
System.Console.WriteLine(floatVariable.GetType());
System.Console.WriteLine(decimalVariable.GetType());
System.Console.WriteLine(doubleVariable.GetType());