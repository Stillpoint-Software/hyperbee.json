# JSON Canonicalization test data

From [cyberphone/json-canonicalization](https://github.com/cyberphone/json-canonicalization), the repository of the
author of RFC 8785, at commit `32a48195b9b20fe67b1795e39e4509f14d860b45`. Copyright 2018 Anders Rundgren and
2006-2021 WebPKI.org. Licensed under the Apache License 2.0; see [LICENSE](LICENSE).

- `input` and `outhex` are unchanged copies of `testdata/input` and `testdata/outhex`.
- `numbers.txt` holds the fixed values at the start of the number sequence in `testdata/numgen.js`, one per line. The
  format was changed from JavaScript to plain hexadecimal. `JsonCanonicalizerNumberTests` generates the rest of the
  sequence and compares the hash of the results with the one in `testdata/README.md`.
