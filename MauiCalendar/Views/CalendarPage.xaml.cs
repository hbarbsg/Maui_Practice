
using MauiCalendar.ViewModel;

namespace MauiCalendar.Views;

public partial class CalendarPage : ContentPage
{
    public CalendarPage(CalendarViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private void OnCarouselScrolled(object sender, ItemsViewScrolledEventArgs e)
    {
        if (e.HorizontalDelta > 50) // Swipe para esquerda (proximo)
        {
            ((CalendarViewModel)BindingContext).NextMonthCommand.Execute(null);
        }
        else if (e.HorizontalDelta < -50) // Swipe para direita (anterior)
        {
            ((CalendarViewModel)BindingContext).PreviousMonthCommand.Execute(null);
        }
    }
}