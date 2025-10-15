using ImpactAnalysisSystem.Data;
using ImpactAnalysisSystem.Dialogs;
using ImpactAnalysisSystem.Models;
using System.Windows;
using System.Windows.Controls;

namespace ImpactAnalysisSystem.Pages
{
    /// <summary>
    /// DbConnectManage.xaml 的交互逻辑
    /// </summary>
    public partial class DbConnectManage : Page
    {
        private DataAccess dataAccess;

        public DbConnectManage(DataAccess dataAccess)
        {
            InitializeComponent();
            this.dataAccess = dataAccess;
            LoadDbConnects();
        }

        private void LoadDbConnects()
        {
            dgDbConnects.ItemsSource = dataAccess.GetAllDbConnects();
            statusText.Text = $"共 {dgDbConnects.Items.Count} 条记录";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new DbConnectEditDialog();
            dialog.Owner = Window.GetWindow(this);
            if (dialog.ShowDialog() == true)
            {
                dataAccess.AddDbConnect(dialog.DbConnect);
                LoadDbConnects();
                statusText.Text = "添加成功";
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgDbConnects.SelectedItem as DbConnect;
            if (selected == null)
            {
                MessageBox.Show("请选择要编辑的记录", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new DbConnectEditDialog(selected);
            dialog.Owner = Window.GetWindow(this);
            if (dialog.ShowDialog() == true)
            {
                dataAccess.UpdateDbConnect(dialog.DbConnect);
                LoadDbConnects();
                statusText.Text = "更新成功";
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgDbConnects.SelectedItem as DbConnect;
            if (selected == null)
            {
                MessageBox.Show("请选择要删除的记录", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"确定要删除连接 '{selected.ConnectName}' 吗？", "确认", 
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                dataAccess.DeleteDbConnect(selected.ConnectName);
                LoadDbConnects();
                statusText.Text = "删除成功";
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadDbConnects();
            statusText.Text = "刷新成功";
        }
    }
}