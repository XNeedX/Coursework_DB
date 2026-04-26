namespace MusicStore.Presentation.Models.Home;

public class HomeIndexViewModel
{
    public DateTime Today { get; set; }

    public int SalesTodayCount { get; set; }

    public decimal RevenueToday { get; set; }

    public int NewRepairsTodayCount { get; set; }

    public int CompletedRepairsTodayCount { get; set; }

    public int OutOfStockProductsCount { get; set; }
}
