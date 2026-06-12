# FolderFlattener

A simple and efficient command-line tool written in C# designed to clean up nested directory structures. It automatically moves all files from subfolders into a single parent (root) folder and removes the empty subdirectories.

## Features
* **Deep Extraction:** Finds and moves files from any level of subfolder nesting.
* **Data Protection:** Automatically renames files (adds a numeric suffix) if a file with the same name already exists in the root folder to prevent overwriting.
* **Easy to Use:** Just paste or type the folder path directly into the console.
* **Safe Cleanup:** Only deletes subfolders after successfully processing the files.

## How to Use
1. Download the latest `FolderFlattener.exe` from the **Releases** section.
2. Run the application.
3. Paste or type the full path to your target root folder and press **Enter**.
