using ImpactAnalysisSystem.Models;
using System.Windows;

namespace ImpactAnalysisSystem.Dialogs
{
    /// <summary>
    /// DbConnectEditDialog.xaml 的交互逻辑
    /// </summary>
    public partial class DbConnectEditDialog : Window
    {
        public DbConnect DbConnect { get; private set; }

        public DbConnectEditDialog()
        {
            InitializeComponent();
            DbConnect = new DbConnect();
        }

        public DbConnectEditDialog(DbConnect connect)
        {
            InitializeComponent();
            DbConnect = connect;
            // 填充表单
            txtConnectName.Text = connect.ConnectName;
            txtConnectName.IsReadOnly = true; // 连接名称不可修改
            txtIp.Text = connect.Ip;
            txtPort.Text = connect.Port;
            txtSchema.Text = connect.Schema;
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            // 验证输入
            if (string.IsNullOrWhiteSpace(txtConnectName.Text))
            {
                MessageBox.Show("请输入连接名称", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                txtConnectName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIp.Text))
            {
                MessageBox.Show("请输入IP地址", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                txtIp.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPort.Text))
            {
                MessageBox.Show("请输入端口", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                txtPort.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSchema.Text))
            {
                MessageBox.Show("请输入Schema", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                txtSchema.Focus();
                return;
            }

            // 更新数据
            DbConnect.ConnectName = txtConnectName.Text;
            DbConnect.Ip = txtIp.Text;
            DbConnect.Port = txtPort.Text;
            DbConnect.Schema = txtSchema.Text;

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