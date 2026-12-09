using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConstructionManager.Client.ViewModels;

// ============================================================
//  ENUMS
// ============================================================
public enum CustomerType { Individual = 1, Corporate = 2 }
public enum EmployeeStatus { Active = 1, Deactive = 2 }
public enum EquipmentStatus { Available = 1, InUse = 2, UnderMaintenance = 3, OutOfService = 4 }
public enum EquipmentType { Crane = 1, Excavator = 2, Loader = 3, ConcreteMixer = 4, Scaffolding = 5, Generator = 6, Other = 7 }
public enum InvoiceStatus { Pending = 1, Paid = 2, Cancelled = 3 }
public enum PaymentType { Salary = 1, PurchaseMaterial = 2, Equipment = 3, Other = 4 }
public enum ProjectStatus { Planning = 1, InProgress = 2, Completed = 3, OnHold = 4, Cancelled = 5 }
public enum PurchaseInvoiceStatus { Pending = 1, Paid = 2, Cancelled = 3 }

// ============================================================
//  DTOs
// ============================================================
public class LoginDto { public string Username { get; set; } = ""; public string Password { get; set; } = ""; }
public class AuthResponseDto
{
    public string AccessToken { get; set; } = "";
    public string RefreshToken { get; set; } = "";
    public DateTime AccessTokenExpiry { get; set; }
}

public class CustomerDto
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public CustomerType CustomerType { get; set; }
    public string? Phone1 { get; set; }
    public string? Phone2 { get; set; }
    public string? Address { get; set; }
}

public class EmployeeDto
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? NationalCode { get; set; }
    public string? Phone1 { get; set; }
    public string? Phone2 { get; set; }
    public string? Address { get; set; }
    public DateTime BirthDate { get; set; }
    public string? EmployeeCode { get; set; }
    public string? Speciality { get; set; }
    public int? ExperienceYears { get; set; }
    public double BaseSalary { get; set; }
    public EmployeeStatus Status { get; set; }
}

public class EquipmentDto
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public EquipmentType Type { get; set; }
    public string? SerialNumber { get; set; }
    public EquipmentStatus Status { get; set; }
    public DateTime? LastServiceDate { get; set; }
    public string? Description { get; set; }
}

public class InvoiceDto
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public string? TrackingCode { get; set; }
    public int ProjectId { get; set; }
    public int CustomerId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public double TotalAmount { get; set; }
    public InvoiceStatus Status { get; set; }
}

public class MaterialDto
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? Category { get; set; }
    public string? Unit { get; set; }
    public double Quantity { get; set; }
    public DateTime PurchaseDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? Description { get; set; }
}

public class PaymentDto
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public string? TrackingCode { get; set; }
    public int? PurchaseInvoiceId { get; set; }
    public int? EmployeeId { get; set; }
    public int? EquipmentId { get; set; }
    public double Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentType PaymentType { get; set; }
    public string? Description { get; set; }
}

public class ProjectAssignmentDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int EmployeeId { get; set; }
    public string? Role { get; set; }
    public DateTime JoinDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class ProjectDto
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? Category { get; set; }
    public int CustomerId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public double Budget { get; set; }
    public ProjectStatus Status { get; set; }
    public string? Location { get; set; }
    public string? Description { get; set; }
}

public class PurchaseInvoiceDto
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public string? TrackingCode { get; set; }
    public int? InvoiceId { get; set; }
    public int ProjectId { get; set; }
    public int SupplierId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public double TotalAmount { get; set; }
    public PurchaseInvoiceStatus Status { get; set; }
}

public class PurchaseInvoiceDetailDto
{
    public int Id { get; set; }
    public int PurchaseInvoiceId { get; set; }
    public string? MaterialName { get; set; }
    public double Quantity { get; set; }
    public string? Unit { get; set; }
    public double UnitPrice { get; set; }
    public double TotalPrice { get; set; }
}

public class SupplierDto
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? Phone1 { get; set; }
    public string? Phone2 { get; set; }
    public string? Address { get; set; }
    public string? Description { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

// ============================================================
//  API SERVICE (Singleton)
// ============================================================
public static class Api
{
    public static HttpClient Client { get; private set; } = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (m, c, ch, e) => true // ignore self-signed
    });

    public static string BaseUrl = "https://localhost:7000";
    public static string? AccessToken { get; set; }
    public static string? RefreshToken { get; set; }
    public static DateTime Expiry { get; set; }

    public static void SetToken(AuthResponseDto auth)
    {
        AccessToken = auth.AccessToken;
        RefreshToken = auth.RefreshToken;
        Expiry = auth.AccessTokenExpiry;
        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", AccessToken);
    }

    public static async Task<bool> RefreshAsync()
    {
        if (string.IsNullOrEmpty(RefreshToken)) return false;
        try
        {
            var resp = await Client.PostAsJsonAsync($"{BaseUrl}/api/Auth/refresh-token",
                new { refreshToken = RefreshToken });
            if (!resp.IsSuccessStatusCode) return false;
            var auth = await resp.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (auth == null) return false;
            SetToken(auth);
            return true;
        }
        catch { return false; }
    }
}

// ============================================================
//  ENTITY META (برای منوی کناری)
// ============================================================
public class EntityMeta
{
    public string Name { get; set; } = "";
    public string Endpoint { get; set; } = ""; // api/Customer
    public Type DtoType { get; set; } = typeof(object);
    public Type? EnumType { get; set; }
    public string[] FieldNames { get; set; } = Array.Empty<string>();
}

// ============================================================
//  MAIN VIEWMODEL
// ============================================================
public partial class MainWindowViewModel : ObservableObject
{
    // این پراپرتی برای اتصال جدول از XAML استفاده میشه
    [ObservableProperty] private DataGrid? dataGridControl;

    // ---------- لاگین ----------
    [ObservableProperty] private bool isLoggedIn = false;
    [ObservableProperty] private string loginUsername = "admin";
    [ObservableProperty] private string loginPassword = "123";
    [ObservableProperty] private string loginError = "";
    [ObservableProperty] private bool isBusy = false;

    // ---------- منو ----------
    public ObservableCollection<EntityMeta> Entities { get; } = new();
    [ObservableProperty] private EntityMeta? selectedEntity;
    [ObservableProperty] private string selectedEntityName = "";

    // ---------- جدول ----------
    public ObservableCollection<object> Rows { get; } = new();
    [ObservableProperty] private object? selectedRow;
    [ObservableProperty] private string searchText = "";

    // ---------- فرم (داینامیک) ----------
    public ObservableCollection<FormField> FormFields { get; } = new();
    [ObservableProperty] private FormField? editingField;

    // ---------- وضعیت ----------
    [ObservableProperty] private string statusMessage = "";

    // ---------- فیلد فرم ----------
    public partial class FormField : ObservableObject
    {
        public string PropertyName { get; set; } = "";
        public string Label { get; set; } = "";
        public string FieldType { get; set; } = "string"; // string, int, double, datetime, bool, enum
        public Type? EnumType { get; set; }
        [ObservableProperty] private string stringValue = "";
        [ObservableProperty] private bool isEnum;
        public ObservableCollection<KeyValuePair<string, int>> EnumOptions { get; set; } = new();
    }

    // ========================================================
    //  سازنده
    // ========================================================
    public MainWindowViewModel()
    {
        BuildEntities();
        // تایمر رفرش خودکار (هر 1 دقیقه چک می‌کند)
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
        timer.Tick += async (_, _) =>
        {
            if (!IsLoggedIn) return;
            if (DateTime.Now >= Api.Expiry.AddMinutes(-2))
                await Api.RefreshAsync();
        };
        timer.Start();
    }

    private void BuildEntities()
    {
        Entities.Add(new EntityMeta
        {
            Name = "مشتریان",
            Endpoint = "api/Customer",
            DtoType = typeof(CustomerDto),
            EnumType = typeof(CustomerType),
            FieldNames = new[] { "Id", "Code", "Name", "CustomerType", "Phone1", "Phone2", "Address" }
        });

        Entities.Add(new EntityMeta
        {
            Name = "کارمندان",
            Endpoint = "api/Employee",
            DtoType = typeof(EmployeeDto),
            EnumType = typeof(EmployeeStatus),
            FieldNames = new[] { "Id", "FirstName", "LastName", "NationalCode", "Phone1", "Phone2", "Address", "BirthDate", "EmployeeCode", "Speciality", "ExperienceYears", "BaseSalary", "Status" }
        });

        Entities.Add(new EntityMeta
        {
            Name = "تجهیزات",
            Endpoint = "api/Equipment",
            DtoType = typeof(EquipmentDto),
            EnumType = typeof(EquipmentType),
            FieldNames = new[] { "Id", "Code", "Name", "Type", "SerialNumber", "Status", "LastServiceDate", "Description" }
        });

        Entities.Add(new EntityMeta
        {
            Name = "فاکتورها",
            Endpoint = "api/Invoice",
            DtoType = typeof(InvoiceDto),
            EnumType = typeof(InvoiceStatus),
            FieldNames = new[] { "Id", "Code", "TrackingCode", "ProjectId", "CustomerId", "InvoiceDate", "TotalAmount", "Status" }
        });

        Entities.Add(new EntityMeta
        {
            Name = "مصالح",
            Endpoint = "api/Material",
            DtoType = typeof(MaterialDto),
            FieldNames = new[] { "Id", "Code", "Name", "Category", "Unit", "Quantity", "PurchaseDate", "ExpiryDate", "Description" }
        });

        Entities.Add(new EntityMeta
        {
            Name = "پرداخت‌ها",
            Endpoint = "api/Payment",
            DtoType = typeof(PaymentDto),
            EnumType = typeof(PaymentType),
            FieldNames = new[] { "Id", "Code", "TrackingCode", "PurchaseInvoiceId", "EmployeeId", "EquipmentId", "Amount", "PaymentDate", "PaymentType", "Description" }
        });

        Entities.Add(new EntityMeta
        {
            Name = "اختصاص پروژه",
            Endpoint = "api/ProjectAssignment",
            DtoType = typeof(ProjectAssignmentDto),
            FieldNames = new[] { "Id", "ProjectId", "EmployeeId", "Role", "JoinDate", "EndDate" }
        });

        Entities.Add(new EntityMeta
        {
            Name = "پروژه‌ها",
            Endpoint = "api/Project",
            DtoType = typeof(ProjectDto),
            EnumType = typeof(ProjectStatus),
            FieldNames = new[] { "Id", "Code", "Name", "Category", "CustomerId", "StartDate", "EndDate", "Budget", "Status", "Location", "Description" }
        });

        Entities.Add(new EntityMeta
        {
            Name = "فاکتور خرید",
            Endpoint = "api/PurchaseInvoice",
            DtoType = typeof(PurchaseInvoiceDto),
            EnumType = typeof(PurchaseInvoiceStatus),
            FieldNames = new[] { "Id", "Code", "TrackingCode", "InvoiceId", "ProjectId", "SupplierId", "InvoiceDate", "TotalAmount", "Status" }
        });

        Entities.Add(new EntityMeta
        {
            Name = "جزئیات فاکتور خرید",
            Endpoint = "api/PurchaseInvoiceDetail",
            DtoType = typeof(PurchaseInvoiceDetailDto),
            FieldNames = new[] { "Id", "PurchaseInvoiceId", "MaterialName", "Quantity", "Unit", "UnitPrice", "TotalPrice" }
        });

        Entities.Add(new EntityMeta
        {
            Name = "تأمین‌کنندگان",
            Endpoint = "api/Supplier",
            DtoType = typeof(SupplierDto),
            FieldNames = new[] { "Id", "Code", "Name", "Phone1", "Phone2", "Address", "Description" }
        });

        Entities.Add(new EntityMeta
        {
            Name = "کاربران",
            Endpoint = "api/User",
            DtoType = typeof(UserDto),
            FieldNames = new[] { "Id", "Username", "Password", "Role", "IsActive", "CreatedAt", "LastLoginAt" }
        });
    }

    // ========================================================
    //  لاگین
    // ========================================================
    [RelayCommand]
    private async Task LoginAsync()
    {
        LoginError = "";
        IsBusy = true;
        try
        {
            var resp = await Api.Client.PostAsJsonAsync($"{Api.BaseUrl}/api/Auth/login",
                new LoginDto { Username = LoginUsername, Password = LoginPassword });
            if (!resp.IsSuccessStatusCode)
            {
                LoginError = "نام کاربری یا رمز اشتباه است.";
                return;
            }
            var auth = await resp.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (auth == null) { LoginError = "پاسخ نامعتبر."; return; }
            Api.SetToken(auth);
            IsLoggedIn = true;
            if (Entities.Count > 0)
                SelectedEntity = Entities[0];
        }
        catch (Exception ex) { LoginError = ex.Message; }
        finally { IsBusy = false; }
    }

    // ========================================================
    //  تغییر موجودیت
    // ========================================================
    partial void OnSelectedEntityChanged(EntityMeta? value)
    {
        if (value == null) return;
        SelectedEntityName = value.Name;
        _ = LoadAsync();
    }

    // ========================================================
    //  بارگذاری داده‌ها
    // ========================================================
    [RelayCommand]
    private async Task LoadAsync()
    {
        if (SelectedEntity == null) return;
        IsBusy = true;
        StatusMessage = "در حال بارگذاری...";
        try
        {
            var resp = await Api.Client.GetAsync($"{Api.BaseUrl}/{SelectedEntity.Endpoint}");

            if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                IsLoggedIn = false;
                StatusMessage = "نشست منقضی شده است.";
                return;
            }

            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var listType = typeof(List<>).MakeGenericType(SelectedEntity.DtoType);
            var list = (IList?)JsonSerializer.Deserialize(json, listType, options);

            Rows.Clear();
            if (list != null)
            {
                foreach (var item in list) Rows.Add(item);
            }

            BuildFormFields();
            StatusMessage = $"{Rows.Count} رکورد بارگذاری شد.";
        }
        catch (Exception ex) { StatusMessage = "خطا: " + ex.Message; }
        finally { IsBusy = false; }
    }

    // ========================================================
    //  ساخت ستون‌ها (این متد از XAML صدا زده میشه)
    // ========================================================
    public void SetupDataGrid()
    {
        if (DataGridControl == null || SelectedEntity == null) return;

        DataGridControl.Columns.Clear();

        foreach (var field in SelectedEntity.FieldNames)
        {
            var col = new DataGridTextColumn
            {
                Header = field,
                Binding = new Binding(field),
                IsReadOnly = true,
                Width = new DataGridLength(1, DataGridLengthUnitType.Star)
            };
            DataGridControl.Columns.Add(col);
        }

        // ستون عملیات
        var actionCol = new DataGridTemplateColumn
        {
            Header = "عملیات",
            Width = new DataGridLength(100)
        };

        actionCol.CellTemplate = new FuncDataTemplate<object>((row, _) =>
        {
            var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };

            var btnEdit = new Button { Content = "✏️", Background = Brushes.Transparent, Padding = new Avalonia.Thickness(4) };
            btnEdit.Click += async (s, e) => { SelectedRow = row; await UpdateAsync(); };

            var btnDel = new Button { Content = "🗑️", Background = Brushes.Transparent, Padding = new Avalonia.Thickness(4) };
            btnDel.Click += async (s, e) => { SelectedRow = row; await DeleteAsync(); };

            panel.Children.Add(btnEdit);
            panel.Children.Add(btnDel);
            return panel;
        }, true);

        DataGridControl.Columns.Add(actionCol);
    }

    // ========================================================
    //  ساخت فرم داینامیک
    // ========================================================
    private void BuildFormFields()
    {
        FormFields.Clear();
        if (SelectedEntity == null) return;
        var t = SelectedEntity.DtoType;
        foreach (var prop in t.GetProperties())
        {
            if (prop.Name == "Id") continue;
            var field = new FormField
            {
                PropertyName = prop.Name,
                Label = prop.Name,
                FieldType = prop.PropertyType.Name
            };
            if (prop.PropertyType.IsEnum)
            {
                field.IsEnum = true;
                field.EnumType = prop.PropertyType;
                foreach (var v in Enum.GetValues(prop.PropertyType))
                    field.EnumOptions.Add(new KeyValuePair<string, int>(v.ToString()!, (int)v));
            }
            FormFields.Add(field);
        }
    }

    // ========================================================
    //  جستجو (کلاینت‌ساید - ساده)
    // ========================================================
    [RelayCommand]
    private async Task SearchAsync()
    {
        await LoadAsync();
        if (string.IsNullOrWhiteSpace(SearchText)) return;
        var filtered = Rows.Where(r =>
            JsonSerializer.Serialize(r).Contains(SearchText, StringComparison.OrdinalIgnoreCase)
        ).ToList();
        Rows.Clear();
        foreach (var r in filtered) Rows.Add(r);
        StatusMessage = $"{Rows.Count} نتیجه برای «{SearchText}»";
    }

    // ========================================================
    //  انتخاب ردیف → پر کردن فرم
    // ========================================================
    partial void OnSelectedRowChanged(object? value)
    {
        if (value == null || SelectedEntity == null) return;
        var props = value.GetType().GetProperties();
        foreach (var f in FormFields)
        {
            var p = props.FirstOrDefault(x => x.Name == f.PropertyName);
            if (p == null) continue;
            var val = p.GetValue(value);
            f.StringValue = val?.ToString() ?? "";
        }
    }

    // ========================================================
    //  ساخت DTO از فرم
    // ========================================================
    private object BuildDtoFromForm()
    {
        var t = SelectedEntity!.DtoType;
        var dto = Activator.CreateInstance(t)!;
        foreach (var f in FormFields)
        {
            var p = t.GetProperty(f.PropertyName);
            if (p == null) continue;
            try
            {
                object? val;
                if (p.PropertyType == typeof(string)) val = f.StringValue;
                else if (p.PropertyType == typeof(int) || p.PropertyType == typeof(int?))
                    val = string.IsNullOrWhiteSpace(f.StringValue) ? (int?)null : int.Parse(f.StringValue);
                else if (p.PropertyType == typeof(double) || p.PropertyType == typeof(double?))
                    val = string.IsNullOrWhiteSpace(f.StringValue) ? (double?)null : double.Parse(f.StringValue);
                else if (p.PropertyType == typeof(DateTime) || p.PropertyType == typeof(DateTime?))
                    val = string.IsNullOrWhiteSpace(f.StringValue) ? (DateTime?)null : DateTime.Parse(f.StringValue);
                else if (p.PropertyType == typeof(bool) || p.PropertyType == typeof(bool?))
                    val = bool.Parse(f.StringValue);
                else if (p.PropertyType.IsEnum)
                    val = Enum.ToObject(p.PropertyType, int.Parse(f.StringValue));
                else val = f.StringValue;
                p.SetValue(dto, val);
            }
            catch { /* ignore */ }
        }
        return dto;
    }

    // ========================================================
    //  ثبت
    // ========================================================
    [RelayCommand]
    private async Task CreateAsync()
    {
        if (SelectedEntity == null) return;
        IsBusy = true;
        try
        {
            var dto = BuildDtoFromForm();
            var resp = await Api.Client.PostAsJsonAsync($"{Api.BaseUrl}/{SelectedEntity.Endpoint}", dto);
            if (resp.IsSuccessStatusCode) { await LoadAsync(); StatusMessage = "ثبت شد."; }
            else StatusMessage = "خطا: " + resp.StatusCode;
        }
        catch (Exception ex) { StatusMessage = "خطا: " + ex.Message; }
        finally { IsBusy = false; }
    }

    // ========================================================
    //  ویرایش
    // ========================================================
    [RelayCommand]
    private async Task UpdateAsync()
    {
        if (SelectedEntity == null || SelectedRow == null) return;
        IsBusy = true;
        try
        {
            var dto = BuildDtoFromForm();
            var idProp = dto.GetType().GetProperty("Id");
            var idVal = idProp?.GetValue(SelectedRow);
            idProp?.SetValue(dto, idVal);
            var resp = await Api.Client.PutAsJsonAsync($"{Api.BaseUrl}/{SelectedEntity.Endpoint}", dto);
            if (resp.IsSuccessStatusCode) { await LoadAsync(); StatusMessage = "ویرایش شد."; }
            else StatusMessage = "خطا: " + resp.StatusCode;
        }
        catch (Exception ex) { StatusMessage = "خطا: " + ex.Message; }
        finally { IsBusy = false; }
    }

    // ========================================================
    //  حذف
    // ========================================================
    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedEntity == null || SelectedRow == null) return;
        IsBusy = true;
        try
        {
            var idProp = SelectedRow.GetType().GetProperty("Id");
            var id = idProp?.GetValue(SelectedRow);
            var resp = await Api.Client.DeleteAsync($"{Api.BaseUrl}/{SelectedEntity.Endpoint}/{id}");
            if (resp.IsSuccessStatusCode) { await LoadAsync(); StatusMessage = "حذف شد."; }
            else StatusMessage = "خطا: " + resp.StatusCode;
        }
        catch (Exception ex) { StatusMessage = "خطا: " + ex.Message; }
        finally { IsBusy = false; }
    }
}