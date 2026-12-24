Console.WriteLine($"{"Type",-10}{"Min",30}{"Max",30}{"Bytes",6}");

Console.WriteLine($"{"byte",-10}{byte.MinValue,30}{byte.MaxValue,30}{sizeof(byte),6}");
Console.WriteLine($"{"short",-10}{short.MinValue,30}{short.MaxValue,30}{sizeof(short),6}");
Console.WriteLine($"{"int",-10}{int.MinValue,30}{int.MaxValue,30}{sizeof(int),6}");
Console.WriteLine($"{"long",-10}{long.MinValue,30}{long.MaxValue,30}{sizeof(long),6}");
Console.WriteLine($"{"float",-10}{float.MinValue,30}{float.MaxValue,30}{sizeof(float),6}");
Console.WriteLine($"{"double",-10}{double.MinValue,30}{double.MaxValue,30}{sizeof(double),6}");
Console.WriteLine($"{"decimal",-10}{decimal.MinValue,30}{decimal.MaxValue,30}{sizeof(decimal),6}");
