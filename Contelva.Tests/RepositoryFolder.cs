namespace Contelva.Tests;

public static class RepositoryFolder
{
    /// <summary>Path of a folder of the repository, or of its root.</summary>
    public static string Find(string relativePath = "")
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Contelva.slnx")))
        {
            folder = folder.Parent;
        }

        return folder is null
            ? throw new InvalidOperationException("Repository root not found.")
            : Path.Combine(folder.FullName, relativePath);
    }
}
