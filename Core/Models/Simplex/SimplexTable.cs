namespace SimplexMethodApp.Models.Simplex
{
    public class SimplexTable
    {
        public required List<SimplexVariable> Variables { get; init; }
        public required List<SimplexVariable> BasicVariables { get; set; }
        public required MValue[] Cb { get; set; }
        public required Fraction[] Plan { get; set; }
        public required Fraction[,] Matrix { get; set; }
        public MValue ObjectiveFunctionValue { get; set; }
        public required MValue[] ReducedCosts { get; set; }
        public required Fraction?[] QValues { get; set; }
        public int? EnteringColumnIndex { get; set; }
        public int? LeavingRowIndex { get; set; }
    }
}
