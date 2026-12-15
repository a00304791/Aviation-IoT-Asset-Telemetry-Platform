using Microsoft.AspNetCore.Mvc.Rendering;

namespace IoTPlatform.API.ViewModels;

public class AlertRulesPageViewModel
{
    public List<AlertRuleViewModel> AlertRules { get; set; } = [];

    public AlertRuleViewModel NewAlertRule { get; set; } = new();

    public List<SelectListItem> Devices { get; set; } = [];
}
