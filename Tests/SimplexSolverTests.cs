using SimplexMethodApp.Models;
using SimplexMethodApp.Models.Simplex;
using SimplexMethodApp.Models.Simplex.Enums;
using SimplexMethodApp.Services;
using static SimplexMethodApp.Models.ConstraintSign;

namespace SimplexSolver.Tests;

public class SimplexSolverTests
{
    private readonly SimplexSolverService _solver = new();

    private static LinearProgrammingProblem Example() => new()
    {
        OptimizationType = OptimizationType.Maximize,
        ObjectiveCoefficients = [3, 2],
        ConstraintCoefficients = new Fraction[,] { { 1, 1 }, { 2, 1 } },
        ConstraintSigns = [LessThanOrEqual, LessThanOrEqual],
        RightHandSideValues = [4, 5]
    };

    [Fact]
    public void Maximize_FindsIntersectionAndReturnsOnlyOriginalVariables()
    {
        var result = _solver.Solve(Example());

        Assert.Equal(SolutionStatus.Optimal, result.Status);
        Assert.Equal(new Fraction(9), result.OptimalValue);
        Assert.Equal(2, result.VariableValues.Count);
        Assert.Equal(Fraction.One, result.VariableValues["x₁"]);
        Assert.Equal(new Fraction(3), result.VariableValues["x₂"]);
    }

    [Fact]
    public void Solve_RecordsPivotRatiosAndClearsThemInTheFinalTable()
    {
        var steps = _solver.Solve(Example()).Steps;

        Assert.Equal(
            [StepType.StandardFormConversion, StepType.Iteration, StepType.Iteration, StepType.Finish],
            steps.Select(step => step.Type));
        Assert.Contains("x₁ + x₂ + s₁ = 4", steps[0].Equations);

        var first = Assert.IsType<SimplexTable>(steps[1].Table);
        Assert.Equal(0, first.EnteringColumnIndex);
        Assert.Equal(1, first.LeavingRowIndex);
        Assert.Equal(new Fraction?[] { 4, new Fraction(5, 2) }, first.QValues);
        Assert.Equal(new Fraction(2), first.Matrix[1, 0]);

        var next = Assert.IsType<SimplexTable>(steps[2].Table);
        Assert.Equal("x₁", next.BasicVariables[1].Name);
        Assert.Equal(Fraction.One, next.Matrix[1, 0]);
        Assert.Equal(Fraction.Zero, next.Matrix[0, 0]);

        var final = Assert.IsType<SimplexTable>(steps[^1].Table);
        Assert.Null(final.EnteringColumnIndex);
        Assert.Null(final.LeavingRowIndex);
        Assert.All(final.QValues, ratio => Assert.Null(ratio));
    }

    [Fact]
    public void Minimize_UsesBigMForEqualityAndLowerBound()
    {
        var result = _solver.Solve(new LinearProgrammingProblem
        {
            OptimizationType = OptimizationType.Minimize,
            ObjectiveCoefficients = [1, 2],
            ConstraintCoefficients = new Fraction[,] { { 1, 1 }, { 1, -1 } },
            ConstraintSigns = [GreaterThanOrEqual, Equal],
            RightHandSideValues = [4, 2]
        });

        Assert.Equal(SolutionStatus.Optimal, result.Status);
        Assert.Equal(new Fraction(5), result.OptimalValue);
        Assert.Equal(new Fraction(3), result.VariableValues["x₁"]);
        Assert.Equal(Fraction.One, result.VariableValues["x₂"]);
        var final = Assert.IsType<SimplexTable>(result.Steps[^1].Table);
        Assert.DoesNotContain(final.BasicVariables, v => v.Type == VariableType.Artificial);
    }

    [Fact]
    public void Solve_PreservesExactFractionsThroughPivots()
    {
        var result = _solver.Solve(new LinearProgrammingProblem
        {
            OptimizationType = OptimizationType.Maximize,
            ObjectiveCoefficients = [2, 1],
            ConstraintCoefficients = new Fraction[,] { { 3, 1 }, { 0, 1 } },
            ConstraintSigns = [LessThanOrEqual, LessThanOrEqual],
            RightHandSideValues = [2, 1]
        });

        Assert.Equal(SolutionStatus.Optimal, result.Status);
        Assert.Equal(new Fraction(5, 3), result.OptimalValue);
        Assert.Equal(new Fraction(1, 3), result.VariableValues["x₁"]);
        Assert.Equal(Fraction.One, result.VariableValues["x₂"]);
    }

    [Fact]
    public void Solve_FlipsNegativeBoundsWithoutChangingTheInput()
    {
        var problem = new LinearProgrammingProblem
        {
            OptimizationType = OptimizationType.Maximize,
            ObjectiveCoefficients = [1, -1],
            ConstraintCoefficients = new Fraction[,] { { -1, 0 }, { 0, -1 } },
            ConstraintSigns = [GreaterThanOrEqual, LessThanOrEqual],
            RightHandSideValues = [-5, -2]
        };

        var result = _solver.Solve(problem);

        Assert.Equal(SolutionStatus.Optimal, result.Status);
        Assert.Equal(new Fraction(3), result.OptimalValue);
        Assert.Equal(StepType.OriginalProblem, result.Steps[0].Type);
        Assert.Contains("x₁ ≤ 5", result.Steps[0].Equations);
        Assert.Contains("x₂ ≥ 2", result.Steps[0].Equations);
        Assert.Equal(-Fraction.One, problem.ConstraintCoefficients[0, 0]);
        Assert.Equal(GreaterThanOrEqual, problem.ConstraintSigns[0]);
        Assert.Equal(new Fraction(-5), problem.RightHandSideValues[0]);
    }

    [Fact]
    public void Solve_ReportsAlternateOptimaAlongAnEdge()
    {
        var result = _solver.Solve(new LinearProgrammingProblem
        {
            OptimizationType = OptimizationType.Maximize,
            ObjectiveCoefficients = [1, 1],
            ConstraintCoefficients = new Fraction[,] { { 1, 1 } },
            ConstraintSigns = [LessThanOrEqual],
            RightHandSideValues = [4]
        });

        Assert.Equal(SolutionStatus.AlternateOptimum, result.Status);
        Assert.Equal(new Fraction(4), result.OptimalValue);
        Assert.Equal(new Fraction(4), result.VariableValues["x₁"] + result.VariableValues["x₂"]);
    }

    [Fact]
    public void Solve_ReportsInfeasibleForContradictoryBounds()
    {
        var result = _solver.Solve(new LinearProgrammingProblem
        {
            OptimizationType = OptimizationType.Maximize,
            ObjectiveCoefficients = [1, 0],
            ConstraintCoefficients = new Fraction[,] { { 1, 1 }, { 1, 1 } },
            ConstraintSigns = [LessThanOrEqual, GreaterThanOrEqual],
            RightHandSideValues = [1, 2]
        });

        Assert.Equal(SolutionStatus.Infeasible, result.Status);
        Assert.Null(result.OptimalValue);
        Assert.Empty(result.VariableValues);
        Assert.Equal(StepType.Finish, result.Steps[^1].Type);
    }

    [Fact]
    public void Solve_ReportsUnboundedWhenNoRowLimitsTheEnteringVariable()
    {
        var result = _solver.Solve(new LinearProgrammingProblem
        {
            OptimizationType = OptimizationType.Maximize,
            ObjectiveCoefficients = [1, 0],
            ConstraintCoefficients = new Fraction[,] { { -1, 1 } },
            ConstraintSigns = [LessThanOrEqual],
            RightHandSideValues = [1]
        });

        Assert.Equal(SolutionStatus.Unbounded, result.Status);
        Assert.Null(result.OptimalValue);
        Assert.Empty(result.VariableValues);
        var final = Assert.IsType<SimplexTable>(result.Steps[^1].Table);
        Assert.Equal(0, final.EnteringColumnIndex);
        Assert.Null(final.LeavingRowIndex);
    }

    [Fact]
    public void Solve_ReusingTheServicePreservesPreviousSteps()
    {
        var first = _solver.Solve(Example());
        var originalSteps = first.Steps.ToArray();

        var second = _solver.Solve(Example());

        Assert.NotSame(first.Steps, second.Steps);
        Assert.Equal(originalSteps, first.Steps);
    }

    [Fact]
    public void Solve_HonorsCancellation()
    {
        var token = new CancellationToken(canceled: true);
        Assert.Throws<OperationCanceledException>(() => _solver.Solve(Example(), token));
    }
}
