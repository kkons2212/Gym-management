using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using GymManagement.Desktop.Dialogs;
using GymManagement.Desktop.Services.Api;
using GymManagement.Desktop.ViewModels;
using GymManagement.Server.Core.DTOs.Packages;
using GymManagement.Server.Core.DTOs.Members;

namespace GymManagement.Desktop.Views;

public sealed partial class PosBillingPage : Page
{
    public PosBillingViewModel ViewModel
    {
        get
        {
            return (PosBillingViewModel)DataContext;
        }
    }

    public PosBillingPage()
    {
        DataContext = App.GetService<PosBillingViewModel>();
        InitializeComponent();
        Loaded += async (s, e) =>
        {
            if (ViewModel != null)
            {
                await ViewModel.InitializeAsync();
            }
        };
    }

    private void OnPackageSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ListView lv && lv.SelectedItem is PackagePlanDto plan)
        {
            ViewModel.SelectPackage(plan);
        }
    }

    private void BtnPaymentMethod_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string method)
        {
            ViewModel.SelectedPaymentMethod = method;

            var accentBrush = Application.Current.Resources["AccentPrimaryBrush"] as Brush;
            BtnCash.Background = null;
            BtnVietQr.Background = null;

            if (method == "CASH")
            {
                BtnCash.Background = accentBrush;
            }
            else if (method == "VIETQR")
            {
                BtnVietQr.Background = accentBrush;
            }
        }
    }

    private void OnPurchaseSelected(object sender, RoutedEventArgs e)
    {
        if (ViewModel != null)
        {
            ViewModel.TransactionType = "SUBSCRIPTION_PURCHASE";
        }
    }

    private void OnRenewalSelected(object sender, RoutedEventArgs e)
    {
        if (ViewModel != null)
        {
            ViewModel.TransactionType = "SUBSCRIPTION_RENEWAL";
        }
    }

    private async void OnProcessCheckoutClicked(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedMember == null)
        {
            ViewModel.StatusMessage = "Vui lòng chọn hội viên thanh toán!";
            return;
        }

        if (ViewModel.SelectedPackage == null)
        {
            ViewModel.StatusMessage = "Vui lòng chọn gói tập niêm yết!";
            return;
        }

        if (ViewModel.SelectedPaymentMethod == "VIETQR")
        {
            bool prepared = await ViewModel.PrepareVietQrPayloadAsync();
            if (!prepared)
            {
                return;
            }

            if (ViewModel.VietQrPayload != null)
            {
                var dialog = new VietQrPaymentDialog(
                    ViewModel.VietQrPayload.Amount,
                    ViewModel.VietQrPayload.BankName,
                    ViewModel.VietQrPayload.BankAccount,
                    ViewModel.VietQrPayload.TransferContent,
                    ViewModel.VietQrPayload.QrDataUrl,
                    ViewModel.ApiClient)
                {
                    XamlRoot = this.XamlRoot
                };

                var result = await dialog.ShowAsync();
                if (dialog.IsPaymentConfirmed)
                {
                    await ViewModel.FinalizeInvoiceAsync();
                    await ShowReceiptDialogAsync();
                }
                else if (result == ContentDialogResult.Primary)
                {
                    await ViewModel.FinalizeInvoiceAsync();
                    await ShowReceiptDialogAsync();
                }
            }
        }
        else
        {
            await ViewModel.FinalizeInvoiceAsync();
            await ShowReceiptDialogAsync();
        }
    }

    private async Task ShowReceiptDialogAsync()
    {
        if (ViewModel.IsInvoiceCreated && ViewModel.CreatedInvoice != null)
        {
            var receiptDialog = new Dialogs.ReceiptPreviewDialog(ViewModel.CreatedInvoice)
            {
                XamlRoot = this.XamlRoot
            };
            await receiptDialog.ShowAsync();
        }
    }

    private async void BtnQuickAddMember_Click(object sender, RoutedEventArgs e)
    {
        IApiClient api = App.GetService<IApiClient>();
        var packages = await api.GetPackagePlansAsync();
        string registeredPhone = string.Empty;

        var dialog = new RegisterMemberWizard(packages, async wizard =>
        {
            if (wizard.SelectedPackage == null)
            {
                return false;
            }

            registeredPhone = wizard.Phone;
            var req = new RegisterMemberRequest(
                wizard.FullName,
                wizard.Phone,
                wizard.Email,
                wizard.SelectedPackage.PlanId,
                DateOnly.FromDateTime(DateTime.Today),
                "Admin",
                wizard.MemberCode,
                wizard.Password,
                wizard.GenderValue
            );

            await api.RegisterMemberAsync(req);
            return true;
        });
        dialog.XamlRoot = this.XamlRoot;

        await dialog.ShowAsync();
        if (dialog.IsSubmitted && dialog.SelectedPackage != null)
        {
            await ViewModel.ReloadMembersAsync();

            var newMem = ViewModel.Members.FirstOrDefault(m => m.Phone == registeredPhone);
            if (newMem != null)
            {
                ViewModel.SelectedMember = newMem;
            }
        }
    }
}
