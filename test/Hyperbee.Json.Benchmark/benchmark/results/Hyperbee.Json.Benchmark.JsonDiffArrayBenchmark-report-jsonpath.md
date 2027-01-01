```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10253)
Intel Core i9-9980HK CPU 2.40GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.101
  [Host]  : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  .NET 10 : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


 | Method                   |         Mean |       Error |      StdDev |  Allocated
 | :----------------------- | -----------: | ----------: | ----------: | ---------:
 | Hyperbee_JsonElement     |    498.42 μs |   61.862 μs |   48.298 μs |    33720 B
 | Hyperbee_JsonNode        |    545.45 μs |   96.134 μs |   69.511 μs |    24088 B
 | JsonEverything_JsonNode  |    548.69 μs |   54.110 μs |   42.245 μs |   453648 B
 | JsonCons_JsonElement     |  7,049.27 μs |  699.846 μs |  546.394 μs |  2768528 B
 |                          |              |             |             |           
 | Hyperbee_JsonElement     |     65.33 μs |    7.656 μs |    5.536 μs |     1112 B
 | Hyperbee_JsonNode        |    192.99 μs |   32.533 μs |   25.399 μs |      792 B
 | JsonEverything_JsonNode  |    439.45 μs |  115.744 μs |   90.365 μs |   226376 B
 | JsonCons_JsonElement     |  1,181.32 μs |  109.486 μs |   85.480 μs |   676480 B
 |                          |              |             |             |           
 | Hyperbee_JsonElement     |     28.93 μs |    6.684 μs |    5.218 μs |      120 B
 | Hyperbee_JsonNode        |    108.15 μs |   10.426 μs |    8.140 μs |       88 B
 | JsonEverything_JsonNode  |    458.60 μs |   29.039 μs |   20.997 μs |   412984 B
 | JsonCons_JsonElement     |  3,978.84 μs |  412.207 μs |  298.053 μs |  2459816 B
 |                          |              |             |             |           
 | JsonEverything_JsonNode  |     51.95 μs |    4.880 μs |    3.529 μs |    70544 B
 | Hyperbee_JsonElement     |     61.85 μs |    4.660 μs |    3.369 μs |    27512 B
 | Hyperbee_JsonNode        |     92.55 μs |   19.817 μs |   15.472 μs |    32984 B
 | JsonCons_JsonElement     |    462.21 μs |   71.906 μs |   56.140 μs |   349744 B
 |                          |              |             |             |           
 | JsonEverything_JsonNode  |    378.67 μs |   18.393 μs |   13.299 μs |   411376 B
 | Hyperbee_JsonNode        |    391.06 μs |   52.680 μs |   41.129 μs |    20440 B
 | Hyperbee_JsonElement     |    394.26 μs |   56.334 μs |   43.982 μs |    29336 B
 | JsonCons_JsonElement     |  3,242.25 μs |  198.819 μs |  143.759 μs |  2442080 B
 |                          |              |             |             |           
 | JsonEverything_JsonNode  |    375.77 μs |   30.816 μs |   24.059 μs |   413688 B
 | Hyperbee_JsonElement     |    414.14 μs |   37.090 μs |   26.819 μs |    28824 B
 | Hyperbee_JsonNode        |    477.65 μs |   60.986 μs |   47.614 μs |    19224 B
 | JsonCons_JsonElement     |  2,852.67 μs |  190.894 μs |  149.038 μs |  2463627 B
```
