using System.Collections;
using System.Reflection;
using System.Runtime;
using LibreMetaverse;
using LibreMetaverse.Imaging;

namespace Opensim.Metaverse2Mcp;

// LibreMetaverse keeps every stock avatar template image
// (skin shading, clothing masks) decoded in a static cache after baking and never empties it.
// Once the avatar's look is set they are not needed until the next bake, and the library
// reloads them from disk on a cache miss, so empty the cache and hand the memory back.
internal sealed partial class BotSession
{
    private static int _trimScheduled;

    private void OnAppearanceSetTrimMemory(object? sender, AppearanceSetEventArgs e)
    {
        if (Interlocked.Exchange(ref _trimScheduled, 1) == 1) return;
        _ = Task.Run(async () =>
        {
            try
            {
                // let any bake that is still finishing take its copies first
                await Task.Delay(TimeSpan.FromSeconds(20)).ConfigureAwait(false);
                var field = typeof(Baker).GetField("ResourceCache", BindingFlags.NonPublic | BindingFlags.Static);
                int dropped = 0;
                if (field?.GetValue(null) is IDictionary cache)
                {
                    dropped = cache.Count;
                    cache.Clear();
                }
                GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
                GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);
                Console.WriteLine($"[memory-trim] dropped {dropped} avatar template images after appearance set");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[memory-trim] skipped: {ex.Message}");
            }
            finally
            {
                Interlocked.Exchange(ref _trimScheduled, 0);
            }
        });
    }
}
