# 🐛 Verify Library Enum Bug - Minimal Reproduction

**A self-contained .NET 10 project demonstrating that Verify v27.0.0 silently omits enum properties with value 0 from snapshots.**


## ⚡ TL;DR

Verify skips properties with "default" values to keep snapshots clean. **The bug**: it treats enum value `0` as default even when it's semantically meaningful.

```
Test with Status.Pending (=0):   { Name, Count }                    ❌ StatusEnum MISSING
Test with Status.Active (=1):    { Name, Count, StatusEnum: Active } ✅ StatusEnum present
Test with Status.Inactive (=2):  { Name, Count, StatusEnum: Inactive } ✅ StatusEnum present
```

---


### Run the Reproduction

```bash
# Navigate to project
cd EnumsIgnoredBehaviour

# Build (optional, run does this automatically)
dotnet build

# Execute tests - shows the bug immediately
./bin/Debug/net10.0/EnumsIgnoredBehaviour

# Or via dotnet
dotnet run
```

### Expected Output

You'll see 3 xunit v3 tests run. Check these files to see the bug:

```
EnumBehaviourTests.Verify_includes_all_properties_including_enum_status=Pending.verified.txt
  → { Name: TestName, Count: 42 }  ← StatusEnum MISSING!

EnumBehaviourTests.Verify_includes_all_properties_including_enum_status=Active.verified.txt
  → { Name: TestName, Count: 42, StatusEnum: Active }  ← Present

EnumBehaviourTests.Verify_includes_all_properties_including_enum_status=Inactive.verified.txt
  → { Name: TestName, Count: 42, StatusEnum: Inactive }  ← Present
```

