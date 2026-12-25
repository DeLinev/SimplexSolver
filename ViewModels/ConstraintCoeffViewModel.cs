using CommunityToolkit.Mvvm.ComponentModel;

namespace SimplexMethodApp.ViewModels
{
    public partial class ConstraintCoeffViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial string Value { get; set; } = "0";
        public required string VariableLabel { get; init; }
        public required string Separator { get; init; }
        public string DisplayLabel => $"{VariableLabel} {Separator} ";
    }
}
