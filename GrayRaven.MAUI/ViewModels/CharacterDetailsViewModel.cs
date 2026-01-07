using CommunityToolkit.Mvvm.ComponentModel;
using GrayRaven.MAUI.Models;

namespace GrayRaven.MAUI.ViewModels
{
    [QueryProperty(nameof(Character), "Character")]
    public partial class CharacterDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        Character _character;

        public CharacterDetailsViewModel()
        {
            _character = new Character();
        }
    }
}
