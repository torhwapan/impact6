using ImpactAnalysisSystem.Data;
using ImpactAnalysisSystem.Models;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace ImpactAnalysisSystem.Pages
{
    /// <summary>
    /// ImpactExecute.xaml 的交互逻辑
    /// </summary>
    public partial class ImpactExecute : Page
    {
        private DataAccess dataAccess;
        private DataTable originalResults; // 保存原始查询结果
        private string currentGroupField; // 当前分组字段

        public ImpactExecute(DataAccess dataAccess)
        {
            InitializeComponent();
            this.dataAccess = dataAccess;
            InitializeSceneNames();
            // 初始隐藏分组过滤和操作区域
            stackGroupFilter.Visibility = Visibility.Collapsed;
            stackActions.Visibility = Visibility.Collapsed;
            stackReplaceItems.Visibility = Visibility.Collapsed;
        }

        private void InitializeSceneNames()
        {
            var sceneNames = dataAccess.GetAllSceneNames();
            cmbSceneName.ItemsSource = sceneNames;
        }

        private void CmbSceneName_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSceneName.SelectedItem != null)
            {
                string sceneName = cmbSceneName.SelectedItem.ToString();
                var impacts = dataAccess.GetAbnormalImpactsByScene(sceneName);
                cmbImpactName.ItemsSource = impacts.Select(i => i.ImpactName).ToList();
                cmbImpactName.SelectedIndex = -1;
                ClearQueryResults();
            }
        }

        private void CmbImpactName_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbImpactName.SelectedItem != null)
            {
                string impactName = cmbImpactName.SelectedItem.ToString();
                var impact = dataAccess.GetAbnormalImpactByName(impactName);
                if (impact != null)
                {
                    // 显示数据库连接信息
                    var dbConnect = dataAccess.GetDbConnectByName(impact.ConnectName);
                    if (dbConnect != null)
                    {
                        txtDbInfo.Text = $"{dbConnect.ConnectName} + {dbConnect.Ip} + {dbConnect.Port} + {dbConnect.Schema}";
                    }

                    // 显示SQL语句
                    txtSql.Text = impact.Sql;

                    // 处理替换项
                    var replaceItems = dataAccess.GetImpactSqlReplacesByImpactId(impactName);
                    if (replaceItems.Any())
                    {
                        stackReplaceItems.Visibility = Visibility.Visible;
                        var replaceDict = replaceItems.Select(r => new { Key = r.ReplaceItem, Value = string.Empty }).ToList();
                        icReplaceItems.ItemsSource = replaceDict;
                    }
                    else
                    {
                        stackReplaceItems.Visibility = Visibility.Collapsed;
                    }

                    // 保存分组字段
                    currentGroupField = impact.GroupField;

                    // 初始隐藏分组过滤
                    stackGroupFilter.Visibility = Visibility.Collapsed;
                    stackActions.Visibility = Visibility.Collapsed;
                }
            }
            ClearQueryResults();
        }

        private void BtnQuery_Click(object sender, RoutedEventArgs e)
        {
            // 即使没有选择影响名称，也显示mock数据以便演示
            string impactName = cmbImpactName.SelectedItem?.ToString() ?? "测试影响";
            
            // 显示mock数据库连接信息
            txtDbInfo.Text = "Server: 192.168.1.100, Port: 1433, Schema: TestDB";
            
            // 显示mock SQL语句
            txtSql.Text = @"SELECT 
    t1.id AS ID,
    t1.name AS NAME,
    t2.status AS STATUS,
    t1.create_time AS CREATE_TIME
FROM 
    test_table1 t1
JOIN 
    test_table2 t2 ON t1.id = t2.ref_id
WHERE 
    t1.status = 'ACTIVE'
ORDER BY 
    t1.create_time DESC";
            
            // 显示mock替换项
            stackReplaceItems.Visibility = Visibility.Visible;
            var mockReplaceItems = new List<object> {
                new { Key = "${CURRENT_DATE}", Value = string.Empty },
                new { Key = "${ENVIRONMENT}", Value = string.Empty },
                new { Key = "${USERNAME}", Value = string.Empty }
            };
            icReplaceItems.ItemsSource = mockReplaceItems;
            
            // 保存当前的分组字段
            currentGroupField = "DEPARTMENT";
            
            // 生成mock查询结果
            originalResults = new DataTable();
            originalResults.Columns.Add("ID", typeof(string));
            originalResults.Columns.Add("NAME", typeof(string));
            originalResults.Columns.Add("STATUS", typeof(string));
            originalResults.Columns.Add("CREATE_TIME", typeof(string));
            originalResults.Columns.Add("DEPARTMENT", typeof(string));
            
            // 添加mock数据
            originalResults.Rows.Add("EMP001", "张三", "正常", "2023-10-01 10:00:00", "研发部");
            originalResults.Rows.Add("EMP002", "李四", "异常", "2023-10-02 11:30:00", "财务部");
            originalResults.Rows.Add("EMP003", "王五", "正常", "2023-10-03 09:15:00", "人力资源部");
            originalResults.Rows.Add("EMP004", "赵六", "异常", "2023-10-04 14:45:00", "研发部");
            originalResults.Rows.Add("EMP005", "孙七", "正常", "2023-10-05 16:20:00", "市场部");
            
            dgResults.ItemsSource = originalResults.DefaultView;
            
            // 加载分组字段值
            var groupValues = originalResults.AsEnumerable()
                .Select(row => row["DEPARTMENT"].ToString())
                .Distinct()
                .ToList();
            cmbGroupFieldValue.ItemsSource = groupValues;
            cmbGroupFieldValue.SelectedIndex = -1;
            stackGroupFilter.Visibility = Visibility.Visible;
            
            // 显示mock操作信息
            var mockActions = new List<object> {
                new { ActionDesc = "更新系统配置", OpOwner = "系统管理员", ActionOwner = "技术主管", ActionTool = "配置工具" },
                new { ActionDesc = "验证数据完整性", OpOwner = "数据分析师", ActionOwner = "数据主管", ActionTool = "数据审计工具" }
            };
            dgActions.ItemsSource = mockActions;
            stackActions.Visibility = Visibility.Visible;
        }

        private DataTable ExecuteMockSql(string sql, string connectName)
        {   
            // 模拟SQL执行结果
            DataTable dt = new DataTable();

            // 根据不同的SQL模式返回不同的模拟数据
            if (sql.Contains("SELECT"))
            {
                // 创建一些示例列
                dt.Columns.Add("ID", typeof(int));
                dt.Columns.Add("NAME", typeof(string));
                dt.Columns.Add("STATUS", typeof(string));
                dt.Columns.Add("CREATE_TIME", typeof(string));
                
                // 如果有分组字段，添加到结果中
                if (!string.IsNullOrEmpty(currentGroupField) && !dt.Columns.Contains(currentGroupField))
                {
                    dt.Columns.Add(currentGroupField, typeof(string));
                }

                // 添加一些示例数据
                for (int i = 1; i <= 10; i++)
                {
                    var row = dt.NewRow();
                    row["ID"] = i;
                    row["NAME"] = $"测试数据{i}";
                    row["STATUS"] = i % 2 == 0 ? "正常" : "异常";
                    row["CREATE_TIME"] = $"2023-10-{i:D2} 10:00:00";
                    if (!string.IsNullOrEmpty(currentGroupField))
                    {
                        row[currentGroupField] = $"组{i % 3 + 1}";
                    }
                    dt.Rows.Add(row);
                }
            }

            return dt;
        }

        private void CmbGroupFieldValue_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbGroupFieldValue.SelectedItem != null && originalResults != null && !string.IsNullOrEmpty(currentGroupField))
            {
                string groupValue = cmbGroupFieldValue.SelectedItem.ToString();
                
                // 过滤结果
                var filteredRows = originalResults.AsEnumerable()
                    .Where(row => row[currentGroupField]?.ToString() == groupValue);
                
                DataTable filteredTable = filteredRows.Any() ? 
                    filteredRows.CopyToDataTable() : originalResults.Clone();
                
                dgResults.ItemsSource = filteredTable.DefaultView;

                // 显示对应的操作信息
                if (cmbImpactName.SelectedItem != null)
                {
                    string impactName = cmbImpactName.SelectedItem.ToString();
                    var actions = dataAccess.GetImpactActionsByImpactNameAndGroupValue(impactName, groupValue);
                    dgActions.ItemsSource = actions;
                    stackActions.Visibility = actions.Any() ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (dgResults.ItemsSource == null)
            {
                MessageBox.Show("没有查询结果可以导出", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // 模拟导出功能
            try
            {
                DataView dv = dgResults.ItemsSource as DataView;
                if (dv != null)
                {
                    // 在实际项目中，这里应该实现真正的导出逻辑
                    // 比如导出到Excel、CSV等
                    string fileName = $"Export_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv";
                    string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

                    // 简单的CSV导出模拟
                    using (StreamWriter writer = new StreamWriter(filePath))
                    {
                        // 写入列名
                        writer.WriteLine(string.Join(",", dv.Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));
                        // 写入数据
                        foreach (DataRowView row in dv)
                        {
                            writer.WriteLine(string.Join(",", dv.Table.Columns.Cast<DataColumn>().Select(c => row[c.ColumnName])));
                        }
                    }

                    MessageBox.Show($"数据已成功导出到：{filePath}", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearQueryResults()
        {
            dgResults.ItemsSource = null;
            originalResults = null;
            stackGroupFilter.Visibility = Visibility.Collapsed;
            stackActions.Visibility = Visibility.Collapsed;
        }
    }
}