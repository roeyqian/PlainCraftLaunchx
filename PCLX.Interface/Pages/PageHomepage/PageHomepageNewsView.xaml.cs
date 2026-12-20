using PCLX.Interface.ViewModel.Homepage;

namespace PCL;

public partial class PageHomepageNewsView : MyPageRight
{
    public PageHomepageNewsView()
    {
        InitializeComponent();
        DataContext = new NewsViewModel();
    }
}