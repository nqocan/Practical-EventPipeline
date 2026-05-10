using System.Diagnostics;

namespace EventPipeline.Tests;

public class FactDebugOnlyAttribute : FactAttribute
{
    public FactDebugOnlyAttribute()
    {
        if (!Debugger.IsAttached)
            Skip = "Only runs when debugger is attached";
    }
}
