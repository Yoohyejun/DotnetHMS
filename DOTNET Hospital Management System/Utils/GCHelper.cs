using System;

namespace HospitalManagementSystem.Utils
{
    public static class GCHelpers
    {
        public static (long before, long after) ForceCollect()
        {
            var before = GC.GetTotalMemory(false);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            var after = GC.GetTotalMemory(true);
            return (before, after);
        }

        public static string ForceCollectAndFormat()
        {
            var (before, after) = ForceCollect();
            return $"[GC forced]{Environment.NewLine}Before: {before:N0} bytes{Environment.NewLine}After : {after:N0} bytes";
        }
    }
}
