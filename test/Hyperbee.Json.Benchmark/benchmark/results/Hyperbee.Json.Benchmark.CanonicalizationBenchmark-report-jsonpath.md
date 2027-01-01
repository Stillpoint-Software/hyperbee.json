```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10253)
Intel Core i9-9980HK CPU 2.40GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.101
  [Host] : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


 | Method                           |           Mean |          Error |         StdDev |   Allocated
 | :------------------------------- | -------------: | -------------: | -------------: | ----------:
 | Hyperbee.JsonNode                |   1,413.647 μs |    270.8886 μs |    240.1357 μs |     99500 B
 | Hyperbee.JsonElement             |   1,422.231 μs |    275.3359 μs |    244.0781 μs |     99479 B
 | 'Hyperbee.JsonElement (Reused)'  |   1,452.176 μs |    201.7938 μs |    188.7581 μs |           -
 | Hyperbee.Text                    |   1,462.993 μs |    213.5137 μs |    189.2743 μs |     99506 B
 | MackySoft.JsonElement            |   3,205.748 μs |    444.7457 μs |    416.0154 μs |   2741734 B
 | MackySoft.Text                   |   5,054.393 μs |    412.1775 μs |    385.5511 μs |   2911283 B
 | MackySoft.JsonNode               |   5,261.069 μs |    848.8637 μs |    794.0276 μs |   2940760 B
 | JcsNet.Text                      |  18,869.373 μs |  2,894.3537 μs |  2,565.7691 μs |  14321552 B
 | JcsNet.JsonNode                  |  18,962.280 μs |  1,985.1105 μs |  1,759.7488 μs |  14520240 B
 | JcsNet.JsonElement               |  19,826.250 μs |  2,815.2035 μs |  2,495.6045 μs |  14321480 B
 |                                  |                |                |                |            
 | Hyperbee.JsonElement             |       2.668 μs |      0.3355 μs |      0.3138 μs |       344 B
 | 'Hyperbee.JsonElement (Reused)'  |       2.738 μs |      0.4634 μs |      0.4335 μs |           -
 | Hyperbee.JsonNode                |       3.428 μs |      0.7141 μs |      0.6679 μs |       344 B
 | Hyperbee.Text                    |       3.442 μs |      0.4097 μs |      0.3632 μs |       344 B
 | JcsNet.JsonElement               |       9.287 μs |      0.8278 μs |      0.7743 μs |      7857 B
 | MackySoft.JsonElement            |      10.194 μs |      2.7740 μs |      2.5948 μs |      8273 B
 | JcsNet.Text                      |      11.941 μs |      1.5564 μs |      1.4558 μs |      7929 B
 | MackySoft.JsonNode               |      15.273 μs |      1.0533 μs |      0.9852 μs |      9050 B
 | JcsNet.JsonNode                  |      16.242 μs |      3.5354 μs |      3.3070 μs |      8611 B
 | MackySoft.Text                   |      16.649 μs |      1.8988 μs |      1.7761 μs |      8874 B
 |                                  |                |                |                |            
 | 'Hyperbee.JsonElement (Reused)'  |   1,345.855 μs |    112.7288 μs |     99.9312 μs |       219 B
 | Hyperbee.JsonElement             |   1,442.369 μs |    165.7015 μs |    138.3683 μs |    163281 B
 | Hyperbee.Text                    |   1,449.200 μs |    262.0597 μs |    245.1308 μs |    163322 B
 | Hyperbee.JsonNode                |   1,561.399 μs |    217.7728 μs |    193.0499 μs |    163322 B
 | MackySoft.JsonElement            |   3,659.058 μs |    825.6473 μs |    772.3110 μs |   3592038 B
 | JcsNet.JsonElement               |   4,161.068 μs |    453.1431 μs |    423.8704 μs |   3952100 B
 | MackySoft.JsonNode               |   5,958.801 μs |  1,559.9863 μs |  1,459.2122 μs |   3933411 B
 | JcsNet.Text                      |   6,054.836 μs |    464.7266 μs |    411.9680 μs |   3952424 B
 | JcsNet.JsonNode                  |   6,158.001 μs |  1,121.0413 μs |  1,048.6227 μs |   4293548 B
 | MackySoft.Text                   |   8,451.055 μs |  1,796.1469 μs |  1,680.1169 μs |   3880349 B
```
