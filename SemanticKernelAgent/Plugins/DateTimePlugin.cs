using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SemanticKernelAgent.Plugins;

/// <summary>
/// Exposes date and time information as kernel functions.
/// </summary>
public sealed class DateTimePlugin
{
    [KernelFunction("get_current_date")]
    [Description("Returns today's date in a human-readable format, e.g. 'Saturday, June 07, 2025'.")]
    public string GetCurrentDate() =>
        DateTime.Now.ToString("dddd, MMMM dd, yyyy");

    [KernelFunction("get_current_time")]
    [Description("Returns the current local time in HH:mm:ss format.")]
    public string GetCurrentTime() =>
        DateTime.Now.ToString("HH:mm:ss");

    [KernelFunction("get_current_datetime")]
    [Description("Returns the current local date and time combined.")]
    public string GetCurrentDateTime() =>
        DateTime.Now.ToString("dddd, MMMM dd, yyyy — HH:mm:ss");

    [KernelFunction("get_day_of_week")]
    [Description("Returns the name of the current day of the week, e.g. 'Monday'.")]
    public string GetDayOfWeek() =>
        DateTime.Now.DayOfWeek.ToString();

    [KernelFunction("get_utc_datetime")]
    [Description("Returns the current UTC date and time.")]
    public string GetUtcDateTime() =>
        DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss") + " UTC";
}
