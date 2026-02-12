using System.Diagnostics;

Console.WriteLine("Git Branch Cleaner");
Console.WriteLine("==================\n");

// Get the current directory (you can change this to any git repository path)
string gitRepoPath = Directory.GetCurrentDirectory();

Console.WriteLine($"Working in directory: {gitRepoPath}\n");

// Load all local branches
var branches = GetLocalBranches(gitRepoPath);

if (branches.Count == 0)
{
    Console.WriteLine("No branches found.");
    return;
}

Console.WriteLine($"Found {branches.Count} local branch(es).\n");

// Process each branch
foreach (var branch in branches)
{
    Console.WriteLine($"Branch: {branch}");
    Console.Write("Do you want to delete this branch? (Y/N): ");
    
    var response = Console.ReadLine()?.Trim().ToUpper();
    
    if (response == "Y")
    {
        bool success = DeleteBranch(gitRepoPath, branch);
        if (success)
        {
            Console.WriteLine($"✓ Successfully deleted branch: {branch}\n");
        }
        else
        {
            Console.WriteLine($"✗ Failed to delete branch: {branch}\n");
        }
    }
    else
    {
        Console.WriteLine($"Skipped deleting branch: {branch}\n");
    }
}

Console.WriteLine("There are no more branches to review.");

// Ask if user wants to end the program
while (true)
{
    Console.Write("\nDo you want to end the program? (Y/N): ");
    var endResponse = Console.ReadLine()?.Trim().ToUpper();
    
    if (endResponse == "Y")
    {
        Console.WriteLine("Goodbye!");
        break;
    }
    else if (endResponse == "N")
    {
        Console.WriteLine("Program will continue running. Press any key to exit...");
        Console.ReadKey();
        break;
    }
    else
    {
        Console.WriteLine("Please enter Y or N.");
    }
}

// Function to get all local branches
static List<string> GetLocalBranches(string repoPath)
{
    var branches = new List<string>();
    
    try
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "git",
            Arguments = "branch",
            WorkingDirectory = repoPath,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(startInfo);
        if (process == null)
        {
            Console.WriteLine("Failed to start git process.");
            return branches;
        }

        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode == 0)
        {
            var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                // Remove the leading * and spaces
                string branchName = line.Trim().TrimStart('*').Trim();
                if (!string.IsNullOrWhiteSpace(branchName))
                {
                    branches.Add(branchName);
                }
            }
        }
        else
        {
            string error = process.StandardError.ReadToEnd();
            Console.WriteLine($"Error getting branches: {error}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Exception getting branches: {ex.Message}");
    }

    return branches;
}

// Function to delete a branch
static bool DeleteBranch(string repoPath, string branchName)
{
    try
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "git",
            Arguments = $"branch -D {branchName}",
            WorkingDirectory = repoPath,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(startInfo);
        if (process == null)
        {
            Console.WriteLine("Failed to start git process.");
            return false;
        }

        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode == 0)
        {
            return true;
        }
        else
        {
            Console.WriteLine($"Git error: {error}");
            return false;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Exception deleting branch: {ex.Message}");
        return false;
    }
}
