# Simplex Solver

A Windows app for maximizing or minimizing a linear objective with nonnegative variables. The Ukrainian interface shows each simplex tableau and highlights the pivot. The solver uses fraction arithmetic and the Big M method for `≥` and `=` constraints.

| Constraints and optimal solution | First simplex pivot |
| --- | --- |
| [![Constraints and maximum of 9 at (1, 3)](docs/screenshots/result.png)](docs/screenshots/result.png) | [![First tableau with pivot 2 highlighted in orange](docs/screenshots/pivot.png)](docs/screenshots/pivot.jpg) |

## Run on Windows

For a packaged build, check [GitHub Releases](https://github.com/DeLinev/SimplexSolver/releases). Extract the entire Windows x64 ZIP and run `SimplexMethodApp.exe`.

To build from source, install the .NET 10 SDK and run these commands from the repository root. Skip the first command if the MAUI Windows workload is already installed.

```powershell
dotnet workload install maui-windows
dotnet run --project SimplexMethodApp.csproj -f net10.0-windows10.0.19041.0
```

## Try an example

Keep the default two variables and two constraints. Select **max** and enter the coefficients below. You can also enter fractions like `3/4` or decimals like `0.75`.

```text
Maximize    3x₁ + 2x₂
Subject to   x₁ +  x₂ ≤ 4
            2x₁ +  x₂ ≤ 5
```

Select **Розв'язати** (Solve). The maximum is **9** at **x₁ = 1, x₂ = 3**.

## Run the tests

The solver tests need only the .NET 10 SDK and run on Windows, macOS, and Linux.

```sh
dotnet test Tests/SimplexSolver.Tests.csproj
```
