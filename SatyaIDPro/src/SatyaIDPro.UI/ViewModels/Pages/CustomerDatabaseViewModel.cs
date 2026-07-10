using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Infrastructure.Repositories;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class CustomerDatabaseViewModel : BaseViewModel
{
    private readonly CustomerRepository _customers;
    private readonly IReportingService _reporting;

    [ObservableProperty] private ObservableCollection<Customer> _customerList = new();
    [ObservableProperty] private Customer? _selectedCustomer;
    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private int _totalCount;

    public CustomerDatabaseViewModel(CustomerRepository customers, IReportingService reporting)
    {
        _customers = customers;
        _reporting = reporting;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        SetBusy(true, "Loading customers…");
        var list = await _customers.GetAllAsync();
        CustomerList = new ObservableCollection<Customer>(list.OrderByDescending(c => c.UpdatedAt));
        TotalCount = CustomerList.Count;
        SetBusy(false);
    }

    [RelayCommand]
    public async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery)) { await LoadAsync(); return; }
        SetBusy(true, "Searching…");
        var results = await _customers.SearchAsync(SearchQuery);
        CustomerList = new ObservableCollection<Customer>(results);
        TotalCount = CustomerList.Count;
        SetBusy(false);
    }

    [RelayCommand]
    public async Task DeleteSelectedAsync()
    {
        if (SelectedCustomer is null) return;
        await _customers.DeleteAsync(SelectedCustomer.Id);
        CustomerList.Remove(SelectedCustomer);
        TotalCount = CustomerList.Count;
        SelectedCustomer = null;
    }

    [RelayCommand]
    public async Task ExportCsvAsync()
    {
        var data = await _reporting.ExportCustomersCsvAsync();
        var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"Customers_{DateTime.Today:yyyyMMdd}.csv" };
        if (dlg.ShowDialog() != true) return;
        await File.WriteAllBytesAsync(dlg.FileName, data);
        StatusMessage = $"Exported to {dlg.FileName}";
    }
}
