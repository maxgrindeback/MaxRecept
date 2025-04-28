using Blazored.LocalStorage;
using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class RecipeNote : ComponentBase
{
    [Inject] public required INoteService NoteService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required ILocalStorageService LocalStorage { get; set; }

    [Parameter] public required int RecipeId { get; set; }

    private string? Note { get; set; }
    private bool _isSignedIn;
    private bool _initialized = false;

    protected override async Task OnInitializedAsync()
    {
        _isSignedIn = await IdentityService.IsSignedInAsync();
        Note = await NoteService.GetRecipeNoteAsync(RecipeId) ?? "";
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_initialized || Note == null)
            return;

        _initialized = true;

        await SetDataFromLocalStorage();
    }

    private async Task SetDataFromLocalStorage()
    {
        var localNote = await LocalStorage.GetItemAsync<string>($"recipe-note-{RecipeId}");

        if (!string.IsNullOrEmpty(localNote))
        {
            if (!string.IsNullOrEmpty(Note))
            {
                Note += $"\n{localNote}";
            }
            else
            {
                Note = localNote;
            }

            if (_isSignedIn) // TODO ask user first?
            {
                await NoteService.AddNoteToRecipeAsync(RecipeId, Note);
                await LocalStorage.RemoveItemAsync($"recipe-note-{RecipeId}");
            }

        }
        StateHasChanged();
    }

    private async void SaveNote(ChangeEventArgs e)
    {
        var note = e.Value?.ToString() ?? "";

        if (!_isSignedIn)
        {
            ToastService.ShowToast(
                ToastIntent.Warning,
                "Anteckning sparad i webbläsaren. Logga in för att säkerställa att dina anteckningar inte försvinner.",
                7000
            );
            await LocalStorage.SetItemAsync($"recipe-note-{RecipeId}", note);
            return;
        }

        try
        {
            Note = note;
            await NoteService.AddNoteToRecipeAsync(RecipeId, note);
            ToastService.ShowToast(
                ToastIntent.Success,
                "Anteckning sparad!",
                2000
            );
        }
        catch (Exception ex)
        {
            //Logger.LogError(ex, "Failed to save note for recipe {RecipeId} by user {UserId}", Id, userId);
            ToastService.ShowToast(
                ToastIntent.Error,
                "Kunde inte spara anteckningen.",
                4000
            );
        }
    }
}
