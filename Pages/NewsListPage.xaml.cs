using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    private List<Article> ArticleList = new();
    private readonly string _categoryName;

    public NewsListPage(string categoryName)
    {
        InitializeComponent();
        _categoryName = categoryName;
        Title = categoryName;
        CvNews.SelectionChanged += CvNews_SelectionChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (ArticleList.Count == 0)
        {
            await LoadNews();
        }
    }

    private async Task LoadNews()
    {
        try
        {
            ApiService apiService = new ApiService();
            var news = await apiService.GetNews(_categoryName);

            if (news != null && news.Articles != null)
            {
                ArticleList = news.Articles;
                CvNews.ItemsSource = ArticleList;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void CvNews_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var selectedArticle = e.CurrentSelection.FirstOrDefault() as Article;

        if (selectedArticle != null)
        {
            await Navigation.PushAsync(new NewsDetailPage(selectedArticle));
            CvNews.SelectedItem = null;
        }
    }
}