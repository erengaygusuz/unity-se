# Pattern lesson scope

Each planned lesson below teaches one observable behavior. Use the first column to identify the episode and the second to prepare its demonstration. Discuss a follow-up with the owner if a separate learning objective is necessary.

| Episode | Keep the first lesson focused on | If a second objective is authorized |
| --- | --- | --- |
| P06-E01 Strategy | Switch the same tower between nearest-target and lowest-health algorithms on the same candidate list. Read the two selected IDs, then show that the caller is identical. This directly addresses the roadmap criterion. | Reserve P06-E02 for a separate exercise in extending the set of strategies. Add a third strategy through the established interface and verify, with the same caller, a case where it selects a different target. Plan this if teaching how to add a strategy would displace demonstrating and testing the switch between the first two strategies. |
| P08-E01 Simple Factory | Send two known IDs and one unknown ID to one creation point. The rejection path must leave no partially spawned enemy. Include the rejection in E01 because it is the roadmap criterion. | Keep one lesson. A second tour of the same switch or the same error would repeat the same objective. |
| P15-E01 Type Object | Add a new RPG enemy archetype as a data record. Spawn one enemy from it and inspect the configured values without writing a subclass. | Keep one lesson. ED04-E02 is planned to demonstrate damage to one enemy without mutating the shared type asset. Point viewers to it as a later extension. |
| P19-E01 Protection Proxy | Show the count of real vault calls for a denied and a permitted request. Zero and one calls demonstrate the boundary in one test scenario. | Keep one lesson. Splitting allowed and denied cases would remove half of the evidence for the same access rule. |
| P35-E01 Dirty Flag | Show two clean reads, one write, then two reads. The first read after the write recomputes and the second reuses the result. Compare output and counter. | Reserve P35-E02 if the demo introduces several independent network edits before one read. Compare the final value with full recomputation and require exactly one extra computation. This is a separate exercise about coalescing invalidations. |

Only add either proposed E02 to the learning plan after owner approval. Neither is a prerequisite for the five planned E01 lessons. The proposed test outcomes above are expectations.
