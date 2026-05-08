//using Android.App.Job;
//using Android.Locations;
//using Bumptech.Glide.Load.Engine;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ParlourPro.Models;
using ParlourPro.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParlourPro.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly DatabaseService _dbService;

        // Properties for Data Binding
        [ObservableProperty]
        string businessName;

        [ObservableProperty]
        string businessAddress;

        [ObservableProperty]
        string phone;

        [ObservableProperty]
        string logoPath;

        public SettingsViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            // Load existing profile when settings opens
            _ = LoadProfile();
        }

        private async Task LoadProfile()
        {
            var profile = await _dbService.GetBusinessProfileAsync();
            if (profile != null)
            {
                BusinessName = profile.BusinessName;
                BusinessAddress = profile.Address;
                Phone = profile.Phone;
                LogoPath = profile.LogoPath;
            }
        }

        [RelayCommand]
        public async Task UploadLogo()
        {
            try
            {
                // Native MAUI FilePicker (No need for Android/Bumptech namespaces)
                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Select Business Logo",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    LogoPath = result.FullPath;
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        public async Task SaveProfile()
        {
            var profile = new BusinessProfile
            {
                BusinessName = this.BusinessName,
                Address = this.BusinessAddress,
                Phone = this.Phone,
                LogoPath = this.LogoPath
            };            

            // Database Save Sync
            await _dbService.SaveBusinessProfileAsync(profile);
            await Shell.Current.DisplayAlert("Success", "Business Profile Updated", "OK");
            // Global Invoke to refresh business details across all ViewModels
            App.RefreshBusinessDetailsAction?.Invoke();
        }
    }
}
