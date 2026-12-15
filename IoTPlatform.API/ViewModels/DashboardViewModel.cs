namespace IoTPlatform.API.ViewModels;

public class DashboardViewModel
{
    public int TotalDevices { get; set; }

    public int ActiveDevices { get; set; }

    public int DevicesUnderMaintenance { get; set; }

    public int TotalTelemetryReadings { get; set; }

    public int EnabledAlertRules { get; set; }

    public int TotalMaintenanceRecords { get; set; }
}
