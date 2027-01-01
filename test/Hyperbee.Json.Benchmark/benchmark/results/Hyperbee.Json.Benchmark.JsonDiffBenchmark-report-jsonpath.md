```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10253)
Intel Core i9-9980HK CPU 2.40GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.101
  [Host]  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10 : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


 | Method                   |        Mean |      Error |     StdDev |  Allocated
 | :----------------------- | ----------: | ---------: | ---------: | ---------:
 | Hyperbee_JsonElement     |    448.1 ns |   52.32 ns |   34.61 ns |      224 B
 | Hyperbee_JsonNode        |    451.3 ns |   34.38 ns |   24.86 ns |      160 B
 | JsonEverything_JsonNode  |    947.6 ns |   99.09 ns |   71.65 ns |      944 B
 | JsonCons_JsonElement     |  4,009.1 ns |  168.08 ns |  131.23 ns |     4296 B
 |                          |             |            |            |           
 | Hyperbee_JsonNode        |    531.3 ns |   54.48 ns |   42.54 ns |      152 B
 | Hyperbee_JsonElement     |    595.6 ns |   96.63 ns |   75.44 ns |      184 B
 | JsonEverything_JsonNode  |    613.4 ns |   72.10 ns |   56.29 ns |      744 B
 | JsonCons_JsonElement     |  4,162.8 ns |  453.76 ns |  354.27 ns |     3592 B
```
