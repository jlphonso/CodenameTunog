using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CodenameTunog.UI.Observables;

public interface IMenuPicker
{
    string GroupName { get; }
    ObservableCollection<IMenuChoice> Choices { get; }
}

public partial class MenuPicker<T> : ObservableObject, IMenuPicker
{
    public required string GroupName { get; init; }
    public required T PickedValue { get; set; }
    public required Func<T, string> Labeler { get; init; }
    public required Action<T> OnPick { get; init; }
    public required Func<IReadOnlyList<T>> OnChoiceRefresh { get; init; }

    public ObservableCollection<IMenuChoice> Choices { get; } = [];

    public void RefreshChoices()
    {
        Choices.Clear();

        foreach (var v in OnChoiceRefresh.Invoke())
        {
            Choices.Add(new MenuChoice<T>
            {
                PickerGroup = this,
                Label = Labeler(v),
                Value = v!,
                IsSelected = EqualityComparer<T>.Default.Equals(v, PickedValue),
                OnPick = HandleOnPickCommand,
            });
        }
    }

    [RelayCommand]
    private void HandleOnPick(IMenuChoice? choice)
    {
        if (choice is not MenuChoice<T> typed) return;

        var value = typed.Value;
        if (EqualityComparer<T>.Default.Equals(value, PickedValue)) return;

        PickedValue = value;

        OnPick(value);
    }
}
