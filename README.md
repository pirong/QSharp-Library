# Q# Win32 library

Call Windows APIs from Q# code running on the local Windows simulator. The library exposes the bindings through `QSharp.Win32`.

## Quick start

Use Windows, a .NET SDK, and the .NET 6 runtime. The projects target `net6.0` and use the legacy `Microsoft.Quantum.Sdk` version `0.28.302812`. .NET 6 is out of support.

Run the example from the repository root.

```powershell
dotnet run --project example.csproj
```

The example measures a qubit, writes the result to a temporary file, reads it back, and deletes the file. [Example source](example_main.qs)

## Use the library in another Q# project

Add a project reference from a project using the same QDK version. Adjust the path relative to your project file.

```xml
<ItemGroup>
  <ProjectReference Include="Win32/Win32.csproj" />
</ItemGroup>
```

Add `open QSharp.Win32;` inside your Q# namespace.

## Run the tests

The full suite requires Windows 11 24H2 or Windows Server 2025 or later, with a local filesystem that supports hard links.

```powershell
dotnet run --project Tests/Win32.Tests.csproj
```

The coverage map distinguishes operations exercised by Q# tests from native exports verified by the test runner. [Test coverage](Tests/Coverage.md)

## Source and reference

The bindings pair Q# declarations with C# implementations and follow the windows-rs 0.62.2 Win32 module hierarchy. [Library source](Win32) · [windows-rs module reference](https://microsoft.github.io/windows-docs-rs/doc/windows/Win32/index.html)

The file-management inventory tracks bindings against Microsoft's list. Use the Windows API reference for native function behavior and argument details. [File-management inventory](Win32/FileManagementStatus.md) · [Windows API reference](https://learn.microsoft.com/en-us/windows/win32/api/)
