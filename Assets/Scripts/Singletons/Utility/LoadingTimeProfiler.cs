/*
 * Context: this is most likely a class which was used in debug builds + stripped out in production builds.
 * This is NOT A PLACEHOLDER; this is the real content of this class.
 */
using System.Collections.Generic;

public class LoadingTimeProfiler : SingletonT<LoadingTimeProfiler>
{
    private Dictionary<string, float> KPCGCJFOFBF;
    private List<string> MGFCLNFLDEH;

    public void Init()
    {
        return;
    }

    public void ProfilingLoad(string BGJPPJGAGKJ)
    {
        // note that this doesn't exist in the original build
        // but i'm adding it to help with debugging.
        LogClass.DebugLog($"ProfilingLoad {BGJPPJGAGKJ}", LogClass.EDEBUG_CATEGORY.DEBUG_PROFILER, 0, null);
        return;
    }

    public void PrintLoadingTime()
    {
        return;
    }

    public List<string> GetLoadingLog()
    {
        return this.MGFCLNFLDEH;
    }
}