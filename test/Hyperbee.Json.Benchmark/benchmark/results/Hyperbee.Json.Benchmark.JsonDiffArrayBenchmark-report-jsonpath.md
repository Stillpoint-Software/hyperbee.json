```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10253)
Intel Core i9-9980HK CPU 2.40GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.101
  [Host]  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10 : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


 | Method                   |         Mean |       Error |      StdDev |  Allocated
 | :----------------------- | -----------: | ----------: | ----------: | ---------:
 | Hyperbee_JsonElement     |    362.04 μs |   13.957 μs |   10.897 μs |    33720 B
 | JsonEverything_JsonNode  |    368.70 μs |   11.810 μs |    9.220 μs |   453648 B
 | Hyperbee_JsonNode        |    370.03 μs |   15.676 μs |   11.335 μs |    24088 B
 | JsonCons_JsonElement     |  3,095.80 μs |  168.824 μs |  131.807 μs |  2768535 B
 |                          |              |             |             |           
 | Hyperbee_JsonElement     |     34.53 μs |    1.121 μs |    0.811 μs |     1112 B
 | Hyperbee_JsonNode        |     84.11 μs |    4.334 μs |    3.384 μs |      792 B
 | JsonEverything_JsonNode  |    284.45 μs |    7.162 μs |    5.179 μs |   226376 B
 | JsonCons_JsonElement     |    802.17 μs |   24.327 μs |   17.590 μs |   676480 B
 |                          |              |             |             |           
 | Hyperbee_JsonElement     |     14.26 μs |    0.486 μs |    0.352 μs |      120 B
 | Hyperbee_JsonNode        |     68.69 μs |    3.418 μs |    2.261 μs |       88 B
 | JsonEverything_JsonNode  |    370.12 μs |   37.641 μs |   29.388 μs |   412984 B
 | JsonCons_JsonElement     |  2,602.98 μs |  106.894 μs |   77.292 μs |  2459816 B
 |                          |              |             |             |           
 | Hyperbee_JsonNode        |     46.14 μs |    2.413 μs |    1.884 μs |    18584 B
 | Hyperbee_JsonElement     |     49.98 μs |    1.815 μs |    1.417 μs |    27512 B
 | JsonEverything_JsonNode  |     50.72 μs |    1.909 μs |    1.490 μs |    70544 B
 | JsonCons_JsonElement     |    359.00 μs |   14.596 μs |   11.395 μs |   349744 B
 |                          |              |             |             |           
 | Hyperbee_JsonElement     |    276.48 μs |   16.893 μs |   12.215 μs |    29336 B
 | Hyperbee_JsonNode        |    280.13 μs |    9.710 μs |    7.021 μs |    20440 B
 | JsonEverything_JsonNode  |    360.33 μs |   16.120 μs |   12.585 μs |   411376 B
 | JsonCons_JsonElement     |  2,619.66 μs |   91.734 μs |   60.677 μs |  2442080 B
 |                          |              |             |             |           
 | Hyperbee_JsonNode        |    332.04 μs |   22.021 μs |   15.923 μs |    19224 B
 | Hyperbee_JsonElement     |    340.45 μs |   12.227 μs |    9.546 μs |    28824 B
 | JsonEverything_JsonNode  |    354.54 μs |   11.555 μs |    9.022 μs |   413688 B
 | JsonCons_JsonElement     |  2,689.20 μs |  195.807 μs |  141.582 μs |  2463627 B
```
