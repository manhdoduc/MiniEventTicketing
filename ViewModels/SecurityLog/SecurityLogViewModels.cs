namespace MiniEventTicketing.ViewModels.SecurityLog;

public class SecurityLogFilterViewModel
{
    public Guid? UserId { get; set; }
    public string? LogAction { get; set; }
    public string? Result { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public IEnumerable<SecurityLogViewModel> Logs { get; set; } = new List<SecurityLogViewModel>();
}

public class SecurityLogViewModel
{
    public Guid Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
}
