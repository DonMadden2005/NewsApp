using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp;

public partial class NewsListPage : ContentPage
{
    public List<Article> ArticleList;

    public NewsListPage(string category)
    {
        InitializeComponent();

        Title = category;

        ArticleList = new List<Article>();

        // Provide the required apiKey argument here
        var apiKey = "YOUR_API_KEY"; // Replace with your actual API key
        GetNews(category, apiKey);
    }

    private async void GetNews(string category, string apiKey)
    {
        var apiService = new ApiService(apiKey);

        var newsResult = await apiService.GetNews(category);

        foreach (var item in newsResult.Articles)
        {
            ArticleList.Add(item);
        }

        CvNews.ItemsSource = ArticleList;
    }

    private async void CvNews_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
            return;

        var selectedArticle = e.CurrentSelection[0] as Article;

        await Navigation.PushAsync(new NewsDetailPage(selectedArticle));
    }
}