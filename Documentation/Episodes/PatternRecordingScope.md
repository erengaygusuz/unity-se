# Pattern episode scope review

The current five briefs all support a single, observable 10–20 minute explanation. The time range is a plan. No Unity rehearsal or timed recording took place. Keep the five planned slots and their IDs. The following are decision rules for the episode author.

| Episode | Keep the first recording focused on | If a second objective is authorized |
| --- | --- | --- |
| P06-E01 Strategy | Switch the same tower between nearest-target and lowest-health algorithms on the same candidate list. Read the two selected IDs, then show that the caller is identical. This directly addresses the roadmap criterion. | Reserve P06-E02 for a separate exercise in extending the set of strategies. Add a third strategy through the established interface and verify, with the same caller, a case where it selects a different target. Plan this if teaching how to add a strategy would displace demonstrating and testing the original switch. |
| P08-E01 Simple Factory | Send two known IDs and one unknown ID to one creation point. The rejection path must leave no partially spawned enemy. Include the rejection in E01 because it is the roadmap criterion. | Keep one recording. A second tour of the same switch or the same error would repeat the existing objective. |
| P15-E01 Type Object | Add a new RPG enemy archetype as a data record. Spawn one enemy from it and inspect the configured values without writing a subclass. | Keep one recording. The existing ED04-E02 separately demonstrates damage to one enemy without mutating the shared type asset. Point viewers to it as a later extension. |
| P19-E01 Protection Proxy | Show the count of real vault calls for a denied and a permitted request. Zero and one calls demonstrate the boundary in one test scenario. | Keep one recording. Splitting allowed and denied cases would remove half of the evidence for the same access rule. |
| P35-E01 Dirty Flag | Show two clean reads, one write, then two reads. The first read after the write recomputes and the second reuses the result. Compare output and counter. | Reserve P35-E02 if the demo introduces several independent network edits before one read. Compare the final value with full recomputation and require exactly one extra computation. This is a separate exercise about coalescing invalidations. |

Only add either proposed E02 to the recording plan after a timed rehearsal and owner approval. Neither is a prerequisite for the five existing E01 videos. They carry no global release numbers. The proposed test outcomes above are expectations.
