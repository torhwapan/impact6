using ImpactAnalysisSystem.Data;
using ImpactAnalysisSystem.Models;
using System.Windows;

namespace ImpactAnalysisSystem.Dialogs
{
    /// <summary>
    /// ActionEditDialog.xaml 的交互逻辑
    /// </summary>
    public partial class ActionEditDialog : Window
    {
        private DataAccess dataAccess;
        public ImpactAction ImpactAction { get; private set; }

        public ActionEditDialog(DataAccess dataAccess)
        {
            InitializeComponent();
            this.dataAccess = dataAccess;
            ImpactAction = new ImpactAction();
            InitializeComboBox();
        }

        public ActionEditDialog(ImpactAction action, DataAccess dataAccess)
        {
            InitializeComponent();
            this.dataAccess = dataAccess;
            ImpactAction = action;
            InitializeComboBox();

            // 填充表单
            cmbImpactName.SelectedItem = action.ImpactName;
            txtGroupFieldValue.Text = action.GroupFieldValue;
            txtActionDesc.Text = action.ActionDesc;
            txtOpOwner.Text = action.OpOwner;
            txtActionOwner.Text = action.ActionOwner;
            txtActionTool.Text = action.ActionTool;
        }

        private void InitializeComboBox()
        {
            var impactNames = dataAccess.GetAllImpactNames();
            cmbImpactName.ItemsSource = impactNames;
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            // 验证输入
            if (cmbImpactName.SelectedItem == null)
            {
                MessageBox.Show("请选择影响名称", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                cmbImpactName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtActionDesc.Text))
            {
                MessageBox.Show("请输入操作描述", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                txtActionDesc.Focus();
                return;
            }

            // 更新数据
            ImpactAction.ImpactName = cmbImpactName.SelectedItem.ToString();
            ImpactAction.GroupFieldValue = txtGroupFieldValue.Text;
            ImpactAction.ActionDesc = txtActionDesc.Text;
            ImpactAction.OpOwner = txtOpOwner.Text;
            ImpactAction.ActionOwner = txtActionOwner.Text;
            ImpactAction.ActionTool = txtActionTool.Text;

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