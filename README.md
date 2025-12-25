# FileSort

A high-performance .NET application for sorting very large text files using external merge sort algorithm. Designed to handle files that exceed available memory by processing data in chunks.

## Features

- **External Merge Sort**: Efficiently sorts files larger than available RAM
- **Automatic Chunk Sizing**: Dynamically adjusts chunk size based on file size (128MB - 1GB)
- **Memory Efficient**: Processes files in manageable chunks, then merges sorted chunks
- **Large File Support**: Tested with files up to 10GB+
- **Interactive UI**: Simple console interface for file selection
- **Testing**: Includes unit tests with automated validation

## File Format

The application expects files with lines in the following format:
```
{number}. {text}
```

**Sorting Rules:**
1. Primary: Text part (ordinal comparison)
2. Secondary: Number part (numeric comparison)

## Prerequisites

- .NET 10.0 SDK or Runtime
- Windows, macOS, or Linux

## Quick Start

### 1. Build the Solution

```bash
dotnet build FileSort.sln
```

### 2. Generate a Test File (Optional)

```bash
cd TestFileGenerator
dotnet run
# Enter desired file size in MB (e.g., 128, 1024)
```

The generated file will be placed in the `Input/` directory.

### 3. Run the Sorter

```bash
cd FileSorter
dotnet run
```

The application will:
1. List all files in the `Input/` directory
2. Prompt you to select a file
3. Automatically determine optimal chunk size
4. Sort the file and write to `Output/` directory
5. Display processing time

### 4. Run Tests

```bash
dotnet test
```

## Chunk Size Selection

The application automatically selects chunk size based on file size:

| File Size | Chunk Size |
|-----------|------------|
| < 1 GB    | 128 MB     |
| < 5 GB    | 256 MB     |
| < 20 GB   | 512 MB     |
| ≥ 20 GB   | 1024 MB    |

## Testing

The test suite includes:
- **128MB File Test**: Generates a 128MB test file, sorts it, and validates the output line-by-line
- **Sorting Validation**: Ensures each line is correctly ordered according to the comparison rules

Run tests:
```bash
dotnet test FileSorter.Tests/FileSorter.Tests.csproj
```