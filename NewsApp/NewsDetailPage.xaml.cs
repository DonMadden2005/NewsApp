using NewsApp.Models;

namespace NewsApp;

public partial class NewsDetailPage : ContentPage
{
    public NewsDetailPage(Article article)
    {
        InitializeComponent();

        this.Title = "News Details";

        imgNews.Source = article.Image;
        lblTitle.Text = article.Title;
        lblContent.Text = article.Content;
    }
}