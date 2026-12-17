namespace VsInsertions;

/// <summary>
/// Per-repo cache for flow PRs and UI state.
/// </summary>
public sealed class RepoPrCache
{
    public List<FlowPr>? FlowPrs { get; set; }
    public List<FlowPr>? OutgoingFlowPrs { get; set; }
    public List<FlowPr>? ClosedFlowPrs { get; set; }
    public List<FlowPr>? ClosedOutgoingFlowPrs { get; set; }
    public List<FlowPr>? LocPrs { get; set; }
    public List<FlowPr>? ClosedLocPrs { get; set; }
    public List<FlowPr>? MergePrs { get; set; }
    public List<FlowPr>? ClosedMergePrs { get; set; }
    public List<FlowPr>? FbaPrs { get; set; }
    public List<FlowPr>? ClosedFbaPrs { get; set; }
    public List<FlowPr>? DependabotPrs { get; set; }
    public List<FlowPr>? ClosedDependabotPrs { get; set; }
    public HashSet<string> ExpandedRows { get; set; } = [];
}

/// <summary>
/// Scoped (per-circuit) state for the Flows page, preserved across navigations.
/// </summary>
public sealed class FlowsState
{
    public MaestroConfig? Config { get; set; }
    public List<string> Repos { get; set; } = [];
    public string? CurrentRepo { get; set; }
    public Dictionary<string, RepoPrCache> RepoPrCaches { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Cached source manifest entries from dotnet/dotnet, keyed by branch.</summary>
    public Dictionary<string, List<SourceManifestEntry>> SourceManifests { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Cached manifest check results, keyed by "sourceRepoShort|sourceBranch".</summary>
    public Dictionary<string, SourceManifestCheckResult> ManifestCheckResults { get; } = new(StringComparer.OrdinalIgnoreCase);

    public RepoPrCache GetOrCreatePrCache(string repo)
    {
        if (!RepoPrCaches.TryGetValue(repo, out var cache))
        {
            cache = new RepoPrCache();
            RepoPrCaches[repo] = cache;
        }
        return cache;
    }
}
