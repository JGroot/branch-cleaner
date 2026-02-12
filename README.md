# Git Branch Cleaner

A simple console application to interactively delete local git branches.

## Features

- Lists all local git branches in the current directory
- Prompts for confirmation before deleting each branch
- Uses `git branch -D` to force delete branches
- Provides success/failure feedback for each operation

## Usage

1. **Build the application:**
   ```bash
   dotnet build
   ```

2. **Run the application:**
   ```bash
   dotnet run
   ```

   Or navigate to the bin folder and run the executable directly.

3. **Interactive Process:**
   - The app will display each branch name
   - Enter `Y` to delete the branch or `N` to skip
   - After all branches are reviewed, you'll be asked if you want to end the program
   - Enter `Y` to exit or `N` to keep the console open

## Notes

- The application runs in the current working directory by default
- Make sure you're in a git repository when running the app
- The app uses `git branch -D` which force deletes branches (use with caution)
- The current branch (if any) will also be listed but cannot be deleted while checked out

## Requirements

- .NET 8.0 SDK
- Git installed and available in your PATH
