using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using GymManagement.Server.Core.DTOs.Packages;
using GymManagement.Server.Core.DTOs.Members;

namespace GymManagement.Desktop.Dialogs;

public sealed partial class RegisterMemberWizard : ContentDialog
{
    private readonly IReadOnlyList<PackagePlanDto> _packagePlans = [];
    private readonly Func<RegisterMemberWizard, Task<bool>>? _onSubmitAsync;

    public bool IsSubmitted { get; private set; }

    public string? MemberCode
    {
        get
        {
            if (string.IsNullOrWhiteSpace(TxtMemberCode.Text))
            {
                return null;
            }

            return TxtMemberCode.Text.Trim();
        }
    }

    public string FullName
    {
        get
        {
            return TxtFullName.Text.Trim();
        }
    }

    public string Phone
    {
        get
        {
            return TxtPhone.Text.Trim();
        }
    }

    public string Email
    {
        get
        {
            return TxtEmail.Text.Trim();
        }
    }

    public string Password
    {
        get
        {
            if (PbPassword != null)
            {
                return PbPassword.Password;
            }
            return string.Empty;
        }
    }

    public string Gender
    {
        get
        {
            ComboBoxItem? item;
            item = CboGender.SelectedItem as ComboBoxItem;
            if (item != null && item.Content != null)
            {
                return item.Content.ToString()!;
            }
            return "Nam";
        }
    }

    public byte GenderValue
    {
        get
        {
            ComboBoxItem? item;
            item = CboGender.SelectedItem as ComboBoxItem;
            if (item != null && item.Content != null)
            {
                string text = item.Content.ToString()!;
                if (string.Equals(text, "Nữ", StringComparison.OrdinalIgnoreCase))
                {
                    return 0;
                }
                if (string.Equals(text, "Khác", StringComparison.OrdinalIgnoreCase))
                {
                    return 2;
                }
            }
            return 1;
        }
    }

    public PackagePlanDto? SelectedPackage
    {
        get
        {
            return CboPackages.SelectedItem as PackagePlanDto;
        }
    }

    public string PaymentMethod
    {
        get
        {
            ComboBoxItem? item;
            item = CboPaymentMethod.SelectedItem as ComboBoxItem;
            if (item != null && item.Tag != null)
            {
                return item.Tag.ToString()!;
            }
            return "CASH";
        }
    }

    public RegisterMemberWizard(
        IReadOnlyList<PackagePlanDto> packagePlans,
        Func<RegisterMemberWizard, Task<bool>>? onSubmitAsync = null)
    {
        InitializeComponent();
        _packagePlans = packagePlans ?? Array.Empty<PackagePlanDto>();
        _onSubmitAsync = onSubmitAsync;
        CboPackages.ItemsSource = _packagePlans;

        if (_packagePlans != null && _packagePlans.Count > 0)
        {
            CboPackages.SelectedIndex = 0;
            UpdatePriceDisplay();
        }

        PrimaryButtonClick += RegisterMemberWizard_PrimaryButtonClick;
    }

    public void ShowError(string message)
    {
        TxtValidationError.Text = message;
        TxtValidationError.Visibility = Visibility.Visible;
    }

    private async void RegisterMemberWizard_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        string name = FullName;
        string phone = Phone;
        IsSubmitted = false;

        if (!string.IsNullOrWhiteSpace(MemberCode))
        {
            if (MemberCode.Length > 10)
            {
                ShowError("Mã hội viên không được vượt quá 10 ký tự!");
                args.Cancel = true;
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(MemberCode, @"^[A-Za-z0-9_-]+$"))
            {
                ShowError("Mã hội viên chỉ được chứa chữ cái, chữ số, gạch ngang (-) hoặc gạch dưới (_)!");
                args.Cancel = true;
                return;
            }
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            ShowError("Họ và tên hội viên không được để trống!");
            args.Cancel = true;
            return;
        }

        if (string.IsNullOrWhiteSpace(phone) || !System.Text.RegularExpressions.Regex.IsMatch(phone, @"^0\d{9}$"))
        {
            ShowError("Số điện thoại không hợp lệ. Vui lòng nhập đúng 10 chữ số (bắt đầu bằng 0)!");
            args.Cancel = true;
            return;
        }

        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 6)
        {
            ShowError("Mật khẩu đăng nhập phải có ít nhất 6 ký tự!");
            args.Cancel = true;
            return;
        }

        if (SelectedPackage == null)
        {
            ShowError("Vui lòng chọn một gói dịch vụ để kích hoạt!");
            args.Cancel = true;
            return;
        }

        TxtValidationError.Visibility = Visibility.Collapsed;

        if (_onSubmitAsync == null)
        {
            IsSubmitted = true;
            return;
        }

        args.Cancel = true;
        IsPrimaryButtonEnabled = false;

        try
        {
            bool succeeded = await _onSubmitAsync(this);
            if (succeeded)
            {
                IsSubmitted = true;
                Hide();
            }
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            IsPrimaryButtonEnabled = true;
        }
    }

    private void CboPackages_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdatePriceDisplay();
    }

    private void UpdatePriceDisplay()
    {
        PackagePlanDto? pkg;
        pkg = SelectedPackage;
        if (pkg != null && TxtTotalAmount != null)
        {
            TxtTotalAmount.Text = $"{pkg.Price:N0} đ";
        }
    }
}
