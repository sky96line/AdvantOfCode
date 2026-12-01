using System.Runtime.CompilerServices;

namespace AdvantOfCode
{
    /// <summary>
    /// Resolves puzzle files relative to the calling source file, so solutions work
    /// no matter where the repo is cloned or which directory the app is started from.
    /// </summary>
    public static class PuzzleInput
    {
        public static string Path(string fileName = "input.txt", [CallerFilePath] string callerFile = "")
            => System.IO.Path.Combine(System.IO.Path.GetDirectoryName(callerFile)!, fileName);
    }
}
