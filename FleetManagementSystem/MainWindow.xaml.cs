using System.Windows;
using System.Windows.Controls;
using FleetManagementSystem.Data;
using FleetManagementSystem.Models;
using FleetManagementSystem.ViewModels;
using FleetManagementSystem.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

namespace FleetManagementSystem;

public partial class MainWindow : Window
{
    private Vehicle? _selectedVehicle;
    private Driver? _selectedDriver;
    private FuelRecord? _selectedFuelRecord;
    private ServiceRecord? _selectedServiceRecord;

    public MainWindow()
    {
        InitializeComponent();

        LoadVehicles();
        LoadDrivers();

        LoadVehiclesForDriverComboBox();

        LoadFuelRecords();
        LoadVehiclesForFuelComboBox();
        LoadDriversForFuelComboBox();

        LoadServiceRecords();
        LoadVehiclesForServiceComboBox();

        AnalyticsServiceStatusComboBox.SelectedIndex = 0;
        LoadAnalytics();

        FuelDatePicker.SelectedDate = DateTime.Now;
        ServiceDatePicker.SelectedDate = DateTime.Now;
    }

    // =====================================================
    // АВТОМОБІЛІ
    // =====================================================

    private void LoadVehicles()
    {
        using var db = new AppDbContext();

        var vehicles = db.Vehicles
            .AsNoTracking()
            .ToList();

        var searchText = VehicleSearchTextBox?.Text.Trim().ToLower();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            vehicles = vehicles
                .Where(v =>
                    v.Brand.ToLower().Contains(searchText) ||
                    v.Model.ToLower().Contains(searchText) ||
                    v.LicensePlate.ToLower().Contains(searchText) ||
                    v.Vin.ToLower().Contains(searchText) ||
                    v.Status.ToLower().Contains(searchText))
                .ToList();
        }

        VehiclesDataGrid.ItemsSource = vehicles;
    }

    private void AddVehicleButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryReadVehicleForm(out var vehicle))
            return;

        using var db = new AppDbContext();

        db.Vehicles.Add(vehicle);
        db.SaveChanges();

        ClearVehicleForm();

        LoadVehicles();
        LoadDrivers();
        LoadVehiclesForDriverComboBox();
        LoadVehiclesForFuelComboBox();
        LoadVehiclesForServiceComboBox();
        LoadAnalytics();

        MessageBox.Show("Автомобіль додано успішно.");
    }

    private void UpdateVehicleButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedVehicle == null)
        {
            MessageBox.Show("Спочатку виберіть автомобіль.");
            return;
        }

        if (!TryReadVehicleForm(out var updatedVehicle))
            return;

        using var db = new AppDbContext();

        var vehicle = db.Vehicles.FirstOrDefault(v => v.Id == _selectedVehicle.Id);

        if (vehicle == null)
        {
            MessageBox.Show("Автомобіль не знайдено.");
            return;
        }

        vehicle.Brand = updatedVehicle.Brand;
        vehicle.Model = updatedVehicle.Model;
        vehicle.LicensePlate = updatedVehicle.LicensePlate;
        vehicle.Vin = updatedVehicle.Vin;
        vehicle.FuelType = updatedVehicle.FuelType;
        vehicle.CurrentMileage = updatedVehicle.CurrentMileage;
        vehicle.Status = updatedVehicle.Status;
        vehicle.LastServiceMileage = updatedVehicle.LastServiceMileage;
        vehicle.ServiceIntervalKm = updatedVehicle.ServiceIntervalKm;

        db.SaveChanges();

        var updatedVehicleId = vehicle.Id;

        ClearVehicleForm();

        LoadVehicles();
        LoadDrivers();
        LoadFuelRecords();
        LoadServiceRecords();

        LoadVehiclesForDriverComboBox();
        LoadVehiclesForFuelComboBox();
        LoadVehiclesForServiceComboBox();

        LoadAnalytics();
        LoadVehicleDetailsAnalytics(updatedVehicleId);

        MessageBox.Show("Дані автомобіля оновлено.");
    }

    private void DeleteVehicleButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedVehicle == null)
        {
            MessageBox.Show("Спочатку виберіть автомобіль.");
            return;
        }

        var result = MessageBox.Show(
            "Ви справді хочете видалити автомобіль?",
            "Підтвердження",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        using var db = new AppDbContext();

        var vehicle = db.Vehicles.FirstOrDefault(v => v.Id == _selectedVehicle.Id);

        if (vehicle == null)
        {
            MessageBox.Show("Автомобіль не знайдено.");
            return;
        }

        db.Vehicles.Remove(vehicle);
        db.SaveChanges();

        ClearVehicleForm();

        LoadVehicles();
        LoadDrivers();
        LoadFuelRecords();
        LoadServiceRecords();

        LoadVehiclesForDriverComboBox();
        LoadVehiclesForFuelComboBox();
        LoadVehiclesForServiceComboBox();

        LoadAnalytics();

        VehicleDetailsAnalyticsDataGrid.ItemsSource = null;

        MessageBox.Show("Автомобіль видалено.");
    }

    private void VehiclesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedVehicle = VehiclesDataGrid.SelectedItem as Vehicle;

        if (_selectedVehicle == null)
            return;

        BrandTextBox.Text = _selectedVehicle.Brand;
        ModelTextBox.Text = _selectedVehicle.Model;
        LicensePlateTextBox.Text = _selectedVehicle.LicensePlate;
        VinTextBox.Text = _selectedVehicle.Vin;

        CurrentMileageTextBox.Text = _selectedVehicle.CurrentMileage.ToString();
        LastServiceMileageTextBox.Text = _selectedVehicle.LastServiceMileage.ToString();
        ServiceIntervalKmTextBox.Text = _selectedVehicle.ServiceIntervalKm.ToString();

        SetComboBoxValue(FuelTypeComboBox, _selectedVehicle.FuelType);
        SetComboBoxValue(StatusComboBox, _selectedVehicle.Status);
    }

    private bool TryReadVehicleForm(out Vehicle vehicle)
    {
        vehicle = new Vehicle();

        if (string.IsNullOrWhiteSpace(BrandTextBox.Text))
        {
            MessageBox.Show("Введіть марку автомобіля.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(ModelTextBox.Text))
        {
            MessageBox.Show("Введіть модель автомобіля.");
            return false;
        }

        if (!int.TryParse(CurrentMileageTextBox.Text, out var mileage))
        {
            MessageBox.Show("Пробіг має бути числом.");
            return false;
        }

        if (!int.TryParse(LastServiceMileageTextBox.Text, out var lastServiceMileage))
        {
            MessageBox.Show("Пробіг останнього ТО має бути числом.");
            return false;
        }

        if (!int.TryParse(ServiceIntervalKmTextBox.Text, out var serviceIntervalKm))
        {
            MessageBox.Show("Інтервал ТО має бути числом.");
            return false;
        }

        vehicle.Brand = BrandTextBox.Text.Trim();
        vehicle.Model = ModelTextBox.Text.Trim();
        vehicle.LicensePlate = LicensePlateTextBox.Text.Trim();
        vehicle.Vin = VinTextBox.Text.Trim();

        vehicle.FuelType = GetComboBoxValue(FuelTypeComboBox);
        vehicle.Status = GetComboBoxValue(StatusComboBox);

        vehicle.CurrentMileage = mileage;
        vehicle.LastServiceMileage = lastServiceMileage;
        vehicle.ServiceIntervalKm = serviceIntervalKm;

        return true;
    }

    private void ClearVehicleForm()
    {
        _selectedVehicle = null;

        BrandTextBox.Clear();
        ModelTextBox.Clear();
        LicensePlateTextBox.Clear();
        VinTextBox.Clear();

        CurrentMileageTextBox.Clear();
        LastServiceMileageTextBox.Clear();
        ServiceIntervalKmTextBox.Clear();

        FuelTypeComboBox.SelectedIndex = -1;
        StatusComboBox.SelectedIndex = -1;

        VehiclesDataGrid.SelectedItem = null;
    }

    // =====================================================
    // ВОДІЇ
    // =====================================================

    private void LoadDrivers()
    {
        using var db = new AppDbContext();

        DriversDataGrid.ItemsSource = db.Drivers
            .Include(d => d.Vehicle)
            .AsNoTracking()
            .ToList();
    }

    private void LoadVehiclesForDriverComboBox()
    {
        using var db = new AppDbContext();

        DriverVehicleComboBox.ItemsSource = db.Vehicles
            .AsNoTracking()
            .ToList();
    }

    private void AddDriverButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryReadDriverForm(out var driver))
            return;

        using var db = new AppDbContext();

        db.Drivers.Add(driver);
        db.SaveChanges();

        ClearDriverForm();

        LoadDrivers();
        LoadDriversForFuelComboBox();

        MessageBox.Show("Водія додано.");
    }

    private void UpdateDriverButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedDriver == null)
        {
            MessageBox.Show("Спочатку виберіть водія.");
            return;
        }

        if (!TryReadDriverForm(out var updatedDriver))
            return;

        using var db = new AppDbContext();

        var driver = db.Drivers.FirstOrDefault(d => d.Id == _selectedDriver.Id);

        if (driver == null)
        {
            MessageBox.Show("Водія не знайдено.");
            return;
        }

        driver.FullName = updatedDriver.FullName;
        driver.Phone = updatedDriver.Phone;
        driver.LicenseCategory = updatedDriver.LicenseCategory;
        driver.VehicleId = updatedDriver.VehicleId;

        db.SaveChanges();

        ClearDriverForm();

        LoadDrivers();
        LoadFuelRecords();
        LoadDriversForFuelComboBox();

        MessageBox.Show("Дані водія оновлено.");
    }

    private void DeleteDriverButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedDriver == null)
        {
            MessageBox.Show("Спочатку виберіть водія.");
            return;
        }

        var result = MessageBox.Show(
            "Ви справді хочете видалити водія?",
            "Підтвердження",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        using var db = new AppDbContext();

        var driver = db.Drivers.FirstOrDefault(d => d.Id == _selectedDriver.Id);

        if (driver == null)
        {
            MessageBox.Show("Водія не знайдено.");
            return;
        }

        db.Drivers.Remove(driver);
        db.SaveChanges();

        ClearDriverForm();

        LoadDrivers();
        LoadFuelRecords();
        LoadDriversForFuelComboBox();

        MessageBox.Show("Водія видалено.");
    }

    private void DriversDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedDriver = DriversDataGrid.SelectedItem as Driver;

        if (_selectedDriver == null)
            return;

        DriverFullNameTextBox.Text = _selectedDriver.FullName;
        DriverPhoneTextBox.Text = _selectedDriver.Phone;
        DriverLicenseCategoryTextBox.Text = _selectedDriver.LicenseCategory;

        DriverVehicleComboBox.SelectedValue = _selectedDriver.VehicleId;
    }

    private bool TryReadDriverForm(out Driver driver)
    {
        driver = new Driver();

        if (string.IsNullOrWhiteSpace(DriverFullNameTextBox.Text))
        {
            MessageBox.Show("Введіть ПІБ водія.");
            return false;
        }

        driver.FullName = DriverFullNameTextBox.Text.Trim();
        driver.Phone = DriverPhoneTextBox.Text.Trim();
        driver.LicenseCategory = DriverLicenseCategoryTextBox.Text.Trim();

        if (DriverVehicleComboBox.SelectedValue is int vehicleId)
        {
            driver.VehicleId = vehicleId;
        }

        return true;
    }

    private void ClearDriverForm()
    {
        _selectedDriver = null;

        DriverFullNameTextBox.Clear();
        DriverPhoneTextBox.Clear();
        DriverLicenseCategoryTextBox.Clear();

        DriverVehicleComboBox.SelectedIndex = -1;

        DriversDataGrid.SelectedItem = null;
    }

    // =====================================================
    // ЗАПРАВКИ
    // =====================================================

    private void LoadFuelRecords()
    {
        using var db = new AppDbContext();

        FuelRecordsDataGrid.ItemsSource = db.FuelRecords
            .Include(f => f.Vehicle)
            .Include(f => f.Driver)
            .AsNoTracking()
            .OrderByDescending(f => f.Date)
            .ToList();
    }

    private void LoadVehiclesForFuelComboBox()
    {
        using var db = new AppDbContext();

        FuelVehicleComboBox.ItemsSource = db.Vehicles
            .AsNoTracking()
            .ToList();
    }

    private void LoadDriversForFuelComboBox()
    {
        using var db = new AppDbContext();

        FuelDriverComboBox.ItemsSource = db.Drivers
            .AsNoTracking()
            .ToList();
    }

    private void FuelCalculation_TextChanged(object sender, TextChangedEventArgs e)
    {
        CalculateFuelTotalCost();
    }

    private void CalculateFuelTotalCost()
    {
        if (double.TryParse(FuelLitersTextBox.Text, out var liters) &&
            decimal.TryParse(FuelPricePerLiterTextBox.Text, out var price))
        {
            var total = (decimal)liters * price;
            FuelTotalCostTextBox.Text = total.ToString("0.00");
        }
        else
        {
            FuelTotalCostTextBox.Text = string.Empty;
        }
    }

    private void AddFuelRecordButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryReadFuelRecordForm(out var fuelRecord))
            return;

        using var db = new AppDbContext();

        db.FuelRecords.Add(fuelRecord);

        var vehicle = db.Vehicles.FirstOrDefault(v => v.Id == fuelRecord.VehicleId);

        if (vehicle != null && fuelRecord.Mileage > vehicle.CurrentMileage)
        {
            vehicle.CurrentMileage = fuelRecord.Mileage;
        }

        db.SaveChanges();

        ClearFuelRecordForm();

        LoadFuelRecords();
        LoadVehicles();
        LoadAnalytics();

        RefreshSelectedVehicleDetailsAnalytics();

        MessageBox.Show("Запис про заправку додано.");
    }

    private void DeleteFuelRecordButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedFuelRecord == null)
        {
            MessageBox.Show("Спочатку виберіть запис.");
            return;
        }

        var result = MessageBox.Show(
            "Ви справді хочете видалити запис?",
            "Підтвердження",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        using var db = new AppDbContext();

        var fuelRecord = db.FuelRecords
            .FirstOrDefault(f => f.Id == _selectedFuelRecord.Id);

        if (fuelRecord == null)
        {
            MessageBox.Show("Запис не знайдено.");
            return;
        }

        db.FuelRecords.Remove(fuelRecord);
        db.SaveChanges();

        ClearFuelRecordForm();

        LoadFuelRecords();
        LoadAnalytics();

        RefreshSelectedVehicleDetailsAnalytics();

        MessageBox.Show("Запис видалено.");
    }

    private void FuelRecordsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedFuelRecord = FuelRecordsDataGrid.SelectedItem as FuelRecord;

        if (_selectedFuelRecord == null)
            return;

        FuelVehicleComboBox.SelectedValue = _selectedFuelRecord.VehicleId;
        FuelDriverComboBox.SelectedValue = _selectedFuelRecord.DriverId;

        FuelDatePicker.SelectedDate = _selectedFuelRecord.Date;

        FuelMileageTextBox.Text = _selectedFuelRecord.Mileage.ToString();
        FuelLitersTextBox.Text = _selectedFuelRecord.Liters.ToString();
        FuelPricePerLiterTextBox.Text = _selectedFuelRecord.PricePerLiter.ToString();

        FuelTotalCostTextBox.Text = _selectedFuelRecord.TotalCost.ToString("0.00");
    }

    private bool TryReadFuelRecordForm(out FuelRecord fuelRecord)
    {
        fuelRecord = new FuelRecord();

        if (FuelVehicleComboBox.SelectedValue is not int vehicleId)
        {
            MessageBox.Show("Виберіть автомобіль.");
            return false;
        }

        if (FuelDriverComboBox.SelectedValue is not int driverId)
        {
            MessageBox.Show("Виберіть водія.");
            return false;
        }

        if (FuelDatePicker.SelectedDate == null)
        {
            MessageBox.Show("Виберіть дату.");
            return false;
        }

        if (!int.TryParse(FuelMileageTextBox.Text, out var mileage))
        {
            MessageBox.Show("Пробіг має бути числом.");
            return false;
        }

        if (!double.TryParse(FuelLitersTextBox.Text, out var liters))
        {
            MessageBox.Show("Кількість літрів має бути числом.");
            return false;
        }

        if (!decimal.TryParse(FuelPricePerLiterTextBox.Text, out var price))
        {
            MessageBox.Show("Ціна має бути числом.");
            return false;
        }

        fuelRecord.VehicleId = vehicleId;
        fuelRecord.DriverId = driverId;
        fuelRecord.Date = FuelDatePicker.SelectedDate.Value;

        fuelRecord.Mileage = mileage;
        fuelRecord.Liters = liters;
        fuelRecord.PricePerLiter = price;

        fuelRecord.TotalCost = (decimal)liters * price;

        return true;
    }

    private void ClearFuelRecordForm()
    {
        _selectedFuelRecord = null;

        FuelVehicleComboBox.SelectedIndex = -1;
        FuelDriverComboBox.SelectedIndex = -1;

        FuelDatePicker.SelectedDate = DateTime.Now;

        FuelMileageTextBox.Clear();
        FuelLitersTextBox.Clear();
        FuelPricePerLiterTextBox.Clear();
        FuelTotalCostTextBox.Clear();

        FuelRecordsDataGrid.SelectedItem = null;
    }

    // =====================================================
    // СЕРВІСНІ РОБОТИ
    // =====================================================

    private void LoadServiceRecords()
    {
        using var db = new AppDbContext();

        ServiceRecordsDataGrid.ItemsSource = db.ServiceRecords
            .Include(s => s.Vehicle)
            .AsNoTracking()
            .OrderByDescending(s => s.Date)
            .ToList();
    }

    private void LoadVehiclesForServiceComboBox()
    {
        using var db = new AppDbContext();

        ServiceVehicleComboBox.ItemsSource = db.Vehicles
            .AsNoTracking()
            .ToList();
    }

    private void AddServiceRecordButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryReadServiceRecordForm(out var serviceRecord))
            return;

        using var db = new AppDbContext();

        db.ServiceRecords.Add(serviceRecord);

        var vehicle = db.Vehicles.FirstOrDefault(v => v.Id == serviceRecord.VehicleId);

        if (vehicle != null && serviceRecord.Mileage > vehicle.CurrentMileage)
        {
            vehicle.CurrentMileage = serviceRecord.Mileage;
        }

        if (vehicle != null && serviceRecord.WorkType == "Технічне обслуговування")
        {
            vehicle.LastServiceMileage = serviceRecord.Mileage;
        }

        db.SaveChanges();

        ClearServiceRecordForm();

        LoadServiceRecords();
        LoadVehicles();
        LoadAnalytics();

        RefreshSelectedVehicleDetailsAnalytics();

        MessageBox.Show("Запис про сервісну роботу додано.");
    }

    private void DeleteServiceRecordButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedServiceRecord == null)
        {
            MessageBox.Show("Спочатку виберіть запис.");
            return;
        }

        var result = MessageBox.Show(
            "Ви справді хочете видалити запис?",
            "Підтвердження",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        using var db = new AppDbContext();

        var serviceRecord = db.ServiceRecords
            .FirstOrDefault(s => s.Id == _selectedServiceRecord.Id);

        if (serviceRecord == null)
        {
            MessageBox.Show("Запис не знайдено.");
            return;
        }

        db.ServiceRecords.Remove(serviceRecord);
        db.SaveChanges();

        ClearServiceRecordForm();

        LoadServiceRecords();
        LoadAnalytics();

        RefreshSelectedVehicleDetailsAnalytics();

        MessageBox.Show("Запис видалено.");
    }

    private void ServiceRecordsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedServiceRecord = ServiceRecordsDataGrid.SelectedItem as ServiceRecord;

        if (_selectedServiceRecord == null)
            return;

        ServiceVehicleComboBox.SelectedValue = _selectedServiceRecord.VehicleId;
        ServiceDatePicker.SelectedDate = _selectedServiceRecord.Date;
        ServiceMileageTextBox.Text = _selectedServiceRecord.Mileage.ToString();

        SetComboBoxValue(ServiceWorkTypeComboBox, _selectedServiceRecord.WorkType);

        ServiceDescriptionTextBox.Text = _selectedServiceRecord.Description;
        ServiceCostTextBox.Text = _selectedServiceRecord.Cost.ToString();
    }

    private bool TryReadServiceRecordForm(out ServiceRecord serviceRecord)
    {
        serviceRecord = new ServiceRecord();

        if (ServiceVehicleComboBox.SelectedValue is not int vehicleId)
        {
            MessageBox.Show("Виберіть автомобіль.");
            return false;
        }

        if (ServiceDatePicker.SelectedDate == null)
        {
            MessageBox.Show("Виберіть дату.");
            return false;
        }

        if (!int.TryParse(ServiceMileageTextBox.Text, out var mileage))
        {
            MessageBox.Show("Пробіг має бути числом.");
            return false;
        }

        var workType = GetComboBoxValue(ServiceWorkTypeComboBox);

        if (string.IsNullOrWhiteSpace(workType))
        {
            MessageBox.Show("Виберіть тип роботи.");
            return false;
        }

        if (!decimal.TryParse(ServiceCostTextBox.Text, out var cost))
        {
            MessageBox.Show("Вартість має бути числом.");
            return false;
        }

        serviceRecord.VehicleId = vehicleId;
        serviceRecord.Date = ServiceDatePicker.SelectedDate.Value;
        serviceRecord.Mileage = mileage;
        serviceRecord.WorkType = workType;
        serviceRecord.Description = ServiceDescriptionTextBox.Text.Trim();
        serviceRecord.Cost = cost;

        return true;
    }

    private void ClearServiceRecordForm()
    {
        _selectedServiceRecord = null;

        ServiceVehicleComboBox.SelectedIndex = -1;
        ServiceDatePicker.SelectedDate = DateTime.Now;

        ServiceMileageTextBox.Clear();

        ServiceWorkTypeComboBox.SelectedIndex = -1;

        ServiceDescriptionTextBox.Clear();
        ServiceCostTextBox.Clear();

        ServiceRecordsDataGrid.SelectedItem = null;
    }

    // =====================================================
    // АНАЛІТИКА
    // =====================================================

    private void LoadAnalytics()
    {
        var selectedVehicleId = (AnalyticsDataGrid?.SelectedItem as VehicleAnalyticsViewModel)?.VehicleId;

        if (!TryGetAnalyticsDateRange(out var startDate, out var endDate))
        {
            AnalyticsDataGrid.ItemsSource = null;
            VehicleDetailsAnalyticsDataGrid.ItemsSource = null;
            UpdateAnalyticsDashboard(new List<VehicleAnalyticsViewModel>());
            return;
        }

        var analytics = BuildVehicleAnalyticsList(startDate, endDate);
        analytics = ApplyAnalyticsServiceStatusFilter(analytics);

        AnalyticsDataGrid.ItemsSource = analytics;
        UpdateAnalyticsDashboard(analytics);

        if (selectedVehicleId.HasValue)
        {
            var selectedItem = analytics.FirstOrDefault(a => a.VehicleId == selectedVehicleId.Value);

            if (selectedItem != null)
            {
                AnalyticsDataGrid.SelectedItem = selectedItem;
                LoadVehicleDetailsAnalytics(selectedItem.VehicleId);
                return;
            }
        }

        VehicleDetailsAnalyticsDataGrid.ItemsSource = null;
    }

    private List<VehicleAnalyticsViewModel> BuildVehicleAnalyticsList(
        DateTime? startDate,
        DateTime? endDate)
    {
        using var db = new AppDbContext();

        var vehicles = db.Vehicles.AsNoTracking().ToList();
        var fuelRecords = GetFilteredFuelRecords(db, startDate, endDate);
        var serviceRecords = GetFilteredServiceRecords(db, startDate, endDate);

        return vehicles.Select(vehicle =>
        {
            var fuelCost = fuelRecords
                .Where(f => f.VehicleId == vehicle.Id)
                .Sum(f => f.TotalCost);

            var serviceCost = serviceRecords
                .Where(s => s.VehicleId == vehicle.Id)
                .Sum(s => s.Cost);

            var kmUntilService =
                vehicle.LastServiceMileage +
                vehicle.ServiceIntervalKm -
                vehicle.CurrentMileage;

            return new VehicleAnalyticsViewModel
            {
                VehicleId = vehicle.Id,
                VehicleName = $"{vehicle.Brand} {vehicle.Model}",
                LicensePlate = vehicle.LicensePlate,
                CurrentMileage = vehicle.CurrentMileage,
                LastServiceMileage = vehicle.LastServiceMileage,
                ServiceIntervalKm = vehicle.ServiceIntervalKm,
                KmUntilService = kmUntilService,
                ServiceStatus = GetServiceStatus(kmUntilService),
                FuelCost = fuelCost,
                ServiceCost = serviceCost,
                TotalCost = fuelCost + serviceCost
            };
        }).ToList();
    }

    private List<VehicleAnalyticsViewModel> ApplyAnalyticsServiceStatusFilter(
        List<VehicleAnalyticsViewModel> analytics)
    {
        var selectedStatus = GetSelectedAnalyticsServiceStatus();

        if (string.IsNullOrWhiteSpace(selectedStatus))
            return analytics;

        return analytics
            .Where(a => a.ServiceStatus == selectedStatus)
            .ToList();
    }

    private string? GetSelectedAnalyticsServiceStatus()
    {
        if (AnalyticsServiceStatusComboBox?.SelectedItem is not ComboBoxItem selectedItem)
            return null;

        var status = selectedItem.Content?.ToString();

        return status == "Усі статуси" ? null : status;
    }

    private string GetSelectedAnalyticsServiceStatusText()
    {
        return GetSelectedAnalyticsServiceStatus() ?? "Усі статуси";
    }

    private void UpdateAnalyticsDashboard(List<VehicleAnalyticsViewModel> analytics)
    {
        var totalFuelCost = analytics.Sum(a => a.FuelCost);
        var totalServiceCost = analytics.Sum(a => a.ServiceCost);
        var totalCost = totalFuelCost + totalServiceCost;

        AnalyticsTotalCostTextBlock.Text = FormatCurrency(totalCost);
        AnalyticsFuelCostTextBlock.Text = FormatCurrency(totalFuelCost);
        AnalyticsServiceCostTextBlock.Text = FormatCurrency(totalServiceCost);
    }

    private static string FormatCurrency(decimal value)
    {
        return $"{value:N0} грн";
    }

    private void AnalyticsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (AnalyticsDataGrid.SelectedItem is not VehicleAnalyticsViewModel selectedVehicle)
        {
            VehicleDetailsAnalyticsDataGrid.ItemsSource = null;
            return;
        }

        LoadVehicleDetailsAnalytics(selectedVehicle.VehicleId);
    }

    private void LoadVehicleDetailsAnalytics(int vehicleId)
    {
        if (!TryGetAnalyticsDateRange(out var startDate, out var endDate))
        {
            VehicleDetailsAnalyticsDataGrid.ItemsSource = null;
            return;
        }

        using var db = new AppDbContext();

        var vehicle = db.Vehicles
            .AsNoTracking()
            .FirstOrDefault(v => v.Id == vehicleId);

        if (vehicle == null)
        {
            VehicleDetailsAnalyticsDataGrid.ItemsSource = null;
            return;
        }

        var fuelRecords = GetFilteredFuelRecords(db, startDate, endDate)
            .Where(f => f.VehicleId == vehicleId)
            .ToList();

        var serviceRecords = GetFilteredServiceRecords(db, startDate, endDate)
            .Where(s => s.VehicleId == vehicleId)
            .ToList();

        var fuelCost = fuelRecords.Sum(f => f.TotalCost);
        var serviceCost = serviceRecords.Sum(s => s.Cost);
        var totalCost = fuelCost + serviceCost;

        var fuelCount = fuelRecords.Count;
        var serviceCount = serviceRecords.Count;

        var averageFuelCost = fuelCount > 0 ? fuelCost / fuelCount : 0;
        var averageServiceCost = serviceCount > 0 ? serviceCost / serviceCount : 0;

        var totalLiters = fuelRecords.Sum(f => f.Liters);

        var minFuelMileage = fuelRecords.Count > 1 ? fuelRecords.Min(f => f.Mileage) : 0;
        var maxFuelMileage = fuelRecords.Count > 1 ? fuelRecords.Max(f => f.Mileage) : 0;
        var distance = maxFuelMileage - minFuelMileage;

        var averageFuelConsumption = distance > 0
            ? totalLiters / distance * 100
            : 0;

        var kmUntilService =
            vehicle.LastServiceMileage +
            vehicle.ServiceIntervalKm -
            vehicle.CurrentMileage;

        var serviceStatus = GetServiceStatus(kmUntilService);
        var periodText = GetAnalyticsPeriodText(startDate, endDate);

        var details = new List<VehicleDetailsAnalyticsViewModel>
        {
            new() { Metric = "Період", Value = periodText },
            new() { Metric = "Автомобіль", Value = $"{vehicle.Brand} {vehicle.Model}" },
            new() { Metric = "Державний номер", Value = vehicle.LicensePlate },
            new() { Metric = "VIN-код", Value = vehicle.Vin },
            new() { Metric = "Тип пального", Value = vehicle.FuelType },
            new() { Metric = "Поточний пробіг", Value = $"{vehicle.CurrentMileage:N0} км" },
            new() { Metric = "Витрати на пальне", Value = $"{fuelCost:N2} грн" },
            new() { Metric = "Витрати на сервіс", Value = $"{serviceCost:N2} грн" },
            new() { Metric = "Загальні витрати", Value = $"{totalCost:N2} грн" },
            new() { Metric = "Кількість заправок", Value = fuelCount.ToString() },
            new() { Metric = "Кількість сервісних робіт", Value = serviceCount.ToString() },
            new() { Metric = "Середня вартість заправки", Value = $"{averageFuelCost:N2} грн" },
            new() { Metric = "Середня вартість сервісної роботи", Value = $"{averageServiceCost:N2} грн" },
            new() { Metric = "Середня витрата пального", Value = $"{averageFuelConsumption:N2} л / 100 км" },
            new() { Metric = "Залишилось до ТО", Value = $"{kmUntilService:N0} км" },
            new() { Metric = "Статус ТО", Value = serviceStatus }
        };

        VehicleDetailsAnalyticsDataGrid.ItemsSource = details;
    }

    private void AnalyticsDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
    {
        LoadAnalytics();
    }

    private void ClearAnalyticsDateFilterButton_Click(object sender, RoutedEventArgs e)
    {
        AnalyticsStartDatePicker.SelectedDate = null;
        AnalyticsEndDatePicker.SelectedDate = null;
        AnalyticsServiceStatusComboBox.SelectedIndex = 0;

        LoadAnalytics();
    }

    private void AnalyticsServiceStatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        LoadAnalytics();
    }

    private void RefreshSelectedVehicleDetailsAnalytics()
    {
        if (AnalyticsDataGrid.SelectedItem is VehicleAnalyticsViewModel selectedVehicle)
        {
            LoadVehicleDetailsAnalytics(selectedVehicle.VehicleId);
        }
        else
        {
            VehicleDetailsAnalyticsDataGrid.ItemsSource = null;
        }
    }

    private bool TryGetAnalyticsDateRange(
        out DateTime? startDate,
        out DateTime? endDate)
    {
        startDate = AnalyticsStartDatePicker?.SelectedDate?.Date;
        endDate = AnalyticsEndDatePicker?.SelectedDate?.Date;

        if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
        {
            MessageBox.Show("Дата початку періоду не може бути більшою за дату завершення.");
            return false;
        }

        return true;
    }

    private static List<FuelRecord> GetFilteredFuelRecords(
        AppDbContext db,
        DateTime? startDate,
        DateTime? endDate)
    {
        var query = db.FuelRecords.AsNoTracking().AsQueryable();

        if (startDate.HasValue)
            query = query.Where(f => f.Date >= startDate.Value);

        if (endDate.HasValue)
        {
            var endExclusive = endDate.Value.AddDays(1);
            query = query.Where(f => f.Date < endExclusive);
        }

        return query.ToList();
    }

    private static List<ServiceRecord> GetFilteredServiceRecords(
        AppDbContext db,
        DateTime? startDate,
        DateTime? endDate)
    {
        var query = db.ServiceRecords.AsNoTracking().AsQueryable();

        if (startDate.HasValue)
            query = query.Where(s => s.Date >= startDate.Value);

        if (endDate.HasValue)
        {
            var endExclusive = endDate.Value.AddDays(1);
            query = query.Where(s => s.Date < endExclusive);
        }

        return query.ToList();
    }

    private static string GetAnalyticsPeriodText(DateTime? startDate, DateTime? endDate)
    {
        if (startDate.HasValue && endDate.HasValue)
            return $"з {startDate.Value:dd.MM.yyyy} по {endDate.Value:dd.MM.yyyy}";

        if (startDate.HasValue)
            return $"з {startDate.Value:dd.MM.yyyy}";

        if (endDate.HasValue)
            return $"до {endDate.Value:dd.MM.yyyy}";

        return "увесь період";
    }

    private void GenerateReportButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetAnalyticsDateRange(out var startDate, out var endDate))
            return;

        var analytics = BuildVehicleAnalyticsList(startDate, endDate);
        analytics = ApplyAnalyticsServiceStatusFilter(analytics);

        var saveFileDialog = new SaveFileDialog
        {
            Filter = "Excel файл (*.xlsx)|*.xlsx",
            FileName = $"Fleet_Report_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };

        if (saveFileDialog.ShowDialog() != true)
            return;

        var reportService = new ReportService();
        reportService.GenerateVehicleAnalyticsReport(
            analytics,
            saveFileDialog.FileName,
            startDate,
            endDate,
            GetSelectedAnalyticsServiceStatusText());

        MessageBox.Show("XLSX-звіт успішно сформовано.");
    }

    private void VehicleSearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        LoadVehicles();
    }

    private void ClearVehicleSearchButton_Click(object sender, RoutedEventArgs e)
    {
        VehicleSearchTextBox.Clear();
        LoadVehicles();
    }

    // =====================================================
    // ДОПОМІЖНІ МЕТОДИ
    // =====================================================

    private static string GetServiceStatus(int kmUntilService)
    {
        if (kmUntilService < 0)
            return "ТО прострочене";

        if (kmUntilService <= 1000)
            return "Наближається ТО";

        return "Норма";
    }

    private static string GetComboBoxValue(ComboBox comboBox)
    {
        if (comboBox.SelectedItem is ComboBoxItem item)
        {
            return item.Content.ToString() ?? string.Empty;
        }

        return string.Empty;
    }

    private static void SetComboBoxValue(ComboBox comboBox, string value)
    {
        foreach (var item in comboBox.Items)
        {
            if (item is ComboBoxItem comboBoxItem &&
                comboBoxItem.Content.ToString() == value)
            {
                comboBox.SelectedItem = comboBoxItem;
                return;
            }
        }

        comboBox.SelectedIndex = -1;
    }
}