```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10253)
Intel Core i9-9980HK CPU 2.40GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.101
  [Host]  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10 : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


 | Method                   |        Mean |      Error |    StdDev |  Allocated
 | :----------------------- | ----------: | ---------: | --------: | ---------:
 | Hyperbee_JsonNode        |    394.5 ns |   13.21 ns |   8.74 ns |      160 B
 | Hyperbee_JsonElement     |    439.7 ns |   24.07 ns |  18.79 ns |      224 B
 | JsonEverything_JsonNode  |    743.3 ns |   93.95 ns |  73.35 ns |      944 B
 | JsonCons_JsonElement     |  3,894.2 ns |  120.39 ns |  79.63 ns |     4296 B
 |                          |             |            |           |           
 | Hyperbee_JsonNode        |    332.8 ns |   23.37 ns |  16.90 ns |      152 B
 | Hyperbee_JsonElement     |    359.9 ns |   12.50 ns |   8.27 ns |      184 B
 | JsonEverything_JsonNode  |    498.3 ns |   33.79 ns |  24.43 ns |      744 B
 | JsonCons_JsonElement     |  3,009.2 ns |   70.74 ns |  46.79 ns |     3592 B
```
