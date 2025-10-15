using ImpactAnalysisSystem.Data;
using ImpactAnalysisSystem.Dialogs;
using ImpactAnalysisSystem.Models;
using System.Windows;
using System.Windows.Controls;

namespace ImpactAnalysisSystem.Pages
{
    /// <summary>
    /// ActionManage.xaml 的交互逻辑
    /// </summary>
    public partial class ActionManage : Page
    {
        private DataAccess dataAccess;

        public ActionManage(DataAccess dataAccess)
        {
            InitializeComponent();
            this.dataAccess = dataAccess;
            LoadActions();
        }

        private void LoadActions()
        {
            dgActions.ItemsSource = dataAccess.GetAllImpactActions();
            statusText.Text = $"共 {dgActions.Items.Count} 条记录";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ActionEditDialog(dataAccess);
            dialog.Owner = Window.GetWindow(this);
            if (dialog.ShowDialog() == true)
            {
                dataAccess.AddImpactAction(dialog.ImpactAction);
                LoadActions();
                statusText.Text = "添加成功";
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgActions.SelectedItem as ImpactAction;
            if (selected == null)
            {
                MessageBox.Show("请选择要编辑的记录", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new ActionEditDialog(selected, dataAccess);
            dialog.Owner = Window.GetWindow(this);
            if (dialog.ShowDialog() == true)
            {
                dataAccess.UpdateImpactAction(dialog.ImpactAction);
                LoadActions();
                statusText.Text = "更新成功";
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgActions.SelectedItem as ImpactAction;
            if (selected == null)
            {
                MessageBox.Show("请选择要删除的记录", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"确定要删除该操作记录吗？", "确认", 
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                dataAccess.DeleteImpactAction(selected.ImpactName, selected.GroupFieldValue);
                LoadActions();
                statusText.Text = "删除成功";
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadActions();
            statusText.Text = "刷新成功";
        }
    }
}