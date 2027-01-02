using Syncfusion.Maui.Spreadsheet;
namespace ExpenseTracker
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            LoadExpenseWorkbook();
        }

        private async void LoadExpenseWorkbook()
        {
            try
            {
                using Stream stream = await FileSystem.OpenAppPackageFileAsync("ExpenseData.xlsx");

                SpreadsheetOperationResult result = await Spreadsheet.OpenAsync(stream, "ExpenseData.xlsx", CancellationToken.None);

                if (!result.Succeeded)
                {
                    await DisplayAlert("Workbook Error", $"{result.Code}: {result.Message}", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }
}
