using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ImpactAnalysisSystem.Data;
using ImpactAnalysisSystem.Pages;

namespace ImpactAnalysisSystem;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private DataAccess dataAccess;

    public MainWindow()
    {
        InitializeComponent();
        
        // 初始化数据访问层（全局单例）
        dataAccess = new DataAccess();
        
        // 默认显示数据库连接管理页面
        NavigateToDbConnectPage();
    }

    private void BtnDbConnect_Click(object sender, RoutedEventArgs e)
    {
        NavigateToDbConnectPage();
    }

    private void BtnImpact_Click(object sender, RoutedEventArgs e)
    {
        NavigateToImpactPage();
    }

    private void BtnAction_Click(object sender, RoutedEventArgs e)
    {
        NavigateToActionPage();
    }

    private void BtnExecute_Click(object sender, RoutedEventArgs e)
    {
        NavigateToExecutePage();
    }

    private void NavigateToDbConnectPage()
    {
        mainFrame.Navigate(new DbConnectManage(dataAccess));
        Title = "Impact Analysis System - 数据库连接管理";
    }

    private void NavigateToImpactPage()
    {
        mainFrame.Navigate(new ImpactManage(dataAccess));
        Title = "Impact Analysis System - 影响配置管理";
    }

    private void NavigateToActionPage()
    {
        mainFrame.Navigate(new ActionManage(dataAccess));
        Title = "Impact Analysis System - 动作配置管理";
    }

    private void NavigateToExecutePage()
    {
        mainFrame.Navigate(new ImpactExecute(dataAccess));
        Title = "Impact Analysis System - 影响执行";
    }
}