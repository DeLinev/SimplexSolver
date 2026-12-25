namespace SimplexMethodApp.Models
{
    public class LinearProgrammingProblem
    {
        public required Fraction[] ObjectiveCoefficients { get; init; }
        public required Fraction[,] ConstraintCoefficients { get; init; }
        public required Fraction[] RightHandSideValues { get; init; }
        public OptimizationType OptimizationType { get; init; }
        public required ConstraintSign[] ConstraintSigns { get; init; }

        public int VariableCount => ObjectiveCoefficients.Length;
        public int ConstraintCount => RightHandSideValues.Length;
    }
}
