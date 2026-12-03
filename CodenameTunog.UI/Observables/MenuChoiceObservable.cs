using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CodenameTunog.UI.Observables;

public interface IMenuChoice
{
    IMenuPicker PickerGroup { get; }
    string Label { get; }
    bool IsSelected { get; }
    ICommand OnPick { get; }
}

public partial class MenuChoice<T> : ObservableObject, IMenuChoice
{
    public required MenuPicker<T> PickerGroup { get; init; }
    public required string Label { get; init; }
    public required T Value { get; init; }

    public required bool IsSelected { get; init; } = false;
    public required ICommand OnPick { get; init; }

    IMenuPicker IMenuChoice.PickerGroup => PickerGroup;
};
