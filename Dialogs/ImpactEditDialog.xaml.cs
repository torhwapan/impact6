using ImpactAnalysisSystem.Data;
using ImpactAnalysisSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ImpactAnalysisSystem.Dialogs
{
    /// <summary>
    /// ImpactEditDialog.xaml 的交互逻辑
    /// </summary>
    public partial class ImpactEditDialog : Window
    {
        private DataAccess dataAccess;
        public AbnormalImpact AbnormalImpact { get; private set; }
        public List<string> ReplaceItems { get; private set; }

        public ImpactEditDialog(DataAccess dataAccess)
        {
            InitializeComponent();
            this.dataAccess = dataAccess;
            AbnormalImpact = new AbnormalImpact();
            ReplaceItems = new List<string>();
            InitializeComboBox();
            dgReplaceItems.ItemsSource = ReplaceItems;
        }

        public ImpactEditDialog(AbnormalImpact impact, List<string> replaceItems, DataAccess dataAccess)
        {
            InitializeComponent();
            this.dataAccess = dataAccess;
            AbnormalImpact = impact;
            ReplaceItems = replaceItems ?? new List<string>();
            InitializeComboBox();
            dgReplaceItems.ItemsSource = ReplaceItems;

            // 填充表单
            txtSceneName.Text = impact.SceneName;
            txtImpactName.Text = impact.ImpactName;
            txtImpactName.IsReadOnly = true; // 影响名称不可修改
            txtSql.Text = impact.Sql;
            txtGroupField.Text = impact.GroupField;
            cmbConnectName.SelectedItem = impact.ConnectName;
        }

        private void InitializeComboBox()
        {
            var connectNames = dataAccess.GetAllDbConnects().Select(d => d.ConnectName).ToList();
            cmbConnectName.ItemsSource = connectNames;
        }

        private void BtnAddReplace_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtReplaceItem.Text))
            {
                ReplaceItems.Add(txtReplaceItem.Text);
                dgReplaceItems.Items.Refresh();
                txtReplaceItem.Clear();
            }
        }

        private void BtnRemoveReplace_Click(object sender, RoutedEventArgs e)
        {
            if (dgReplaceItems.SelectedItem != null)
            {
                ReplaceItems.Remove(dgReplaceItems.SelectedItem.ToString());
                dgReplaceItems.Items.Refresh();
            }
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            // 验证输入
            if (string.IsNullOrWhiteSpace(txtSceneName.Text))
            {
                MessageBox.Show("请输入场景名称", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                txtSceneName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtImpactName.Text))
            {
                MessageBox.Show("请输入影响名称", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                txtImpactName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSql.Text))
            {
                MessageBox.Show("请输入SQL语句", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                txtSql.Focus();
                return;
            }

            if (cmbConnectName.SelectedItem == null)
            {
                MessageBox.Show("请选择连接名称", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                cmbConnectName.Focus();
                return;
            }

            // 更新数据
            AbnormalImpact.SceneName = txtSceneName.Text;
            AbnormalImpact.ImpactName = txtImpactName.Text;
            AbnormalImpact.Sql = txtSql.Text;
            AbnormalImpact.GroupField = txtGroupField.Text;
            AbnormalImpact.ConnectName = cmbConnectName.SelectedItem.ToString();

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}