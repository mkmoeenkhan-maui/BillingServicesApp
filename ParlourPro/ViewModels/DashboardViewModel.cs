using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ParlourPro.Services;
using ParlourPro.Views;
using ParlourPro.Models;
using System.Runtime.Versioning;


namespace ParlourPro.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty] string businessName = "Service & Academy Pro";
        [ObservableProperty] string todayEarning = "₹0.00";
        [ObservableProperty] string monthlyEarning = "₹0.00";

        // In properties ko class ke top par add karein
        [ObservableProperty]
        string todayCash;

        [ObservableProperty]
        string todayOnline;


        public DashboardViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            _ = LoadEarnings();
        }
        // Navigation Commands
        [RelayCommand]
        [SupportedOSPlatform("windows10.0.17763.0")]
        async Task GoToBilling()
        {
            // Ye aapke existing ServiceBillingPage par le jayega
            await Shell.Current.GoToAsync(nameof(ServiceBillingPage));
        }

        [RelayCommand]
        [SupportedOSPlatform("windows10.0.17763.0")]
        async Task GoToHistory()
        {
            // Ye aapke existing ServiceMasterPage par le jayega
            await Shell.Current.GoToAsync(nameof(HistoryPage));
        }

        [RelayCommand]
        [SupportedOSPlatform("windows10.0.17763.0")]
        async Task ManageServices()
        {
            // Ye aapke existing ServiceMasterPage par le jayega
            await Shell.Current.GoToAsync(nameof(ServiceMasterPage));
        }

        [RelayCommand]
        [SupportedOSPlatform("windows10.0.17763.0")]
        async Task AddStudent()
        {
            // Future Academy Page ke liye
            await Shell.Current.DisplayAlert("Coming Soon", "Academy Management feature is being added.", "OK");
        }

        public async Task LoadEarnings()
        {
            //////var today = await _databaseService.GetCollectionAsync(DateTime.Today, DateTime.Now);
            //////TodayEarning = $"₹{today:N2}";

            ////var today = await _databaseService.GetCollectionAsync(DateTime.Today, DateTime.Now);
            ////var firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ////var monthly = await _databaseService.GetCollectionAsync(firstDayOfMonth, DateTime.Now);

            var allBills = await _databaseService.GetBillHistoryAsync();
            CalculateDashboardStats(allBills);
            //// Filter: Sirf Active bills aur isi mahine ke
            //var currentMonth = DateTime.Now.Month;
            //var currentYear = DateTime.Now.Year;

            //var monthly = allBills
            //    .Where(x => x.Status == "Active" &&
            //                x.EntryDate.Month == currentMonth &&
            //                x.EntryDate.Year == currentYear)
            //    .Sum(x => x.GrandTotal);

            //var today = allBills
            //    .Where(x => x.Status == "Active" &&
            //                x.EntryDate.Date == DateTime.Today)
            //    .Sum(x => x.GrandTotal);

            //TodayEarning = $"₹{today:F2}";
            //MonthlyEarning = $"₹{monthly:F2}";
        }

        public void CalculateDashboardStats(IEnumerable<ServiceEntry> allBills)
        {
            if (allBills == null) return;

            var today = DateTime.Today;
            var thisMonth = new DateTime(today.Year, today.Month, 1);

            // 1. Filter Today's Active Bills
            var todayBills = allBills.Where(b => b.EntryDate.Date == today && b.Status != "Cancelled").ToList();

            // 2. Calculate Today's Split (Image 9 style)
            var cashTotal = todayBills.Where(b => b.PaymentMode == "Cash").Sum(b => b.GrandTotal);
            var onlineTotal = todayBills.Where(b => b.PaymentMode == "Online").Sum(b => b.GrandTotal);

            TodayCash = $"₹{cashTotal:N0}";
            TodayOnline = $"₹{onlineTotal:N0}";
            TodayEarning = (cashTotal + onlineTotal).ToString("N0");

            // 3. Calculate Monthly Collection
            double monthlyTotal = allBills
                .Where(b => b.EntryDate >= thisMonth && b.Status != "Cancelled")
                .Sum(b => b.GrandTotal);

            MonthlyEarning = monthlyTotal.ToString("N0");
        }

    }
}
