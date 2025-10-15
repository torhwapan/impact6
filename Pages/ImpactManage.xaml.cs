using ImpactAnalysisSystem.Data;
using ImpactAnalysisSystem.Dialogs;
using ImpactAnalysisSystem.Models;
using System.Windows;
using System.Windows.Controls;

namespace ImpactAnalysisSystem.Pages
{
    /// <summary>
    /// ImpactManage.xaml 的交互逻辑
    /// </summary>
    public partial class ImpactManage : Page
    {
        private DataAccess dataAccess;

        public ImpactManage(DataAccess dataAccess)
        {
            InitializeComponent();
            this.dataAccess = dataAccess;
            LoadImpacts();
        }

        private void LoadImpacts()
        {
            dgImpacts.ItemsSource = dataAccess.GetAllAbnormalImpacts();
            statusText.Text = $"共 {dgImpacts.Items.Count} 条记录";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ImpactEditDialog(dataAccess);
            dialog.Owner = Window.GetWindow(this);
            if (dialog.ShowDialog() == true)
            {
                dataAccess.AddAbnormalImpact(dialog.AbnormalImpact);
                // 保存replace items
                foreach (var replaceItem in dialog.ReplaceItems)
                {
                    dataAccess.AddImpactSqlReplace(new ImpactSqlReplace
                    {
                        ImpactId = dialog.AbnormalImpact.ImpactName,
                        ReplaceItem = replaceItem
                    });
                }
                LoadImpacts();
                statusText.Text = "添加成功";
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgImpacts.SelectedItem as AbnormalImpact;
            if (selected == null)
            {
                MessageBox.Show("请选择要编辑的记录", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var replaceItems = dataAccess.GetImpactSqlReplacesByImpactId(selected.ImpactName)
                .Select(r => r.ReplaceItem).ToList();
            
            var dialog = new ImpactEditDialog(selected, replaceItems, dataAccess);
            dialog.Owner = Window.GetWindow(this);
            if (dialog.ShowDialog() == true)
            {
                dataAccess.UpdateAbnormalImpact(dialog.AbnormalImpact);
                // 先删除原有的replace items，再添加新的
                dataAccess.DeleteImpactSqlReplacesByImpactId(selected.ImpactName);
                foreach (var replaceItem in dialog.ReplaceItems)
                {
                    dataAccess.AddImpactSqlReplace(new ImpactSqlReplace
                    {
                        ImpactId = selected.ImpactName,
                        ReplaceItem = replaceItem
                    });
                }
                LoadImpacts();
                statusText.Text = "更新成功";
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgImpacts.SelectedItem as AbnormalImpact;
            if (selected == null)
            {
                MessageBox.Show("请选择要删除的记录", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"确定要删除影响 '{selected.ImpactName}' 吗？", "确认", 
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                dataAccess.DeleteAbnormalImpact(selected.ImpactName);
                LoadImpacts();
                statusText.Text = "删除成功";
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadImpacts();
            statusText.Text = "刷新成功";
        }
    }
}