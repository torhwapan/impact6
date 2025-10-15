using ImpactAnalysisSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace ImpactAnalysisSystem.Data
{
    public class DataAccess
    {
        // 模拟数据库表的List
        private List<DbConnect> dbConnects = new List<DbConnect>();
        private List<AbnormalImpact> abnormalImpacts = new List<AbnormalImpact>();
        private List<ImpactSqlReplace> impactSqlReplaces = new List<ImpactSqlReplace>();
        private List<ImpactAction> impactActions = new List<ImpactAction>();

        // DbConnect 表操作
        public void AddDbConnect(DbConnect connect)
        {
            dbConnects.Add(connect);
        }

        public void UpdateDbConnect(DbConnect connect)
        {
            var existing = dbConnects.FirstOrDefault(d => d.ConnectName == connect.ConnectName);
            if (existing != null)
            {
                existing.Ip = connect.Ip;
                existing.Port = connect.Port;
                existing.Schema = connect.Schema;
            }
        }

        public void DeleteDbConnect(string connectName)
        {
            dbConnects.RemoveAll(d => d.ConnectName == connectName);
        }

        public List<DbConnect> GetAllDbConnects()
        {
            return dbConnects;
        }

        public DbConnect GetDbConnectByName(string connectName)
        {
            return dbConnects.FirstOrDefault(d => d.ConnectName == connectName);
        }

        // AbnormalImpact 表操作
        public void AddAbnormalImpact(AbnormalImpact impact)
        {
            abnormalImpacts.Add(impact);
        }

        public void UpdateAbnormalImpact(AbnormalImpact impact)
        {
            var existing = abnormalImpacts.FirstOrDefault(a => a.ImpactName == impact.ImpactName);
            if (existing != null)
            {
                existing.SceneName = impact.SceneName;
                existing.Sql = impact.Sql;
                existing.GroupField = impact.GroupField;
                existing.ConnectName = impact.ConnectName;
            }
        }

        public void DeleteAbnormalImpact(string impactName)
        {
            abnormalImpacts.RemoveAll(a => a.ImpactName == impactName);
            // 同时删除相关的replace项和action
            impactSqlReplaces.RemoveAll(r => r.ImpactId == impactName);
            impactActions.RemoveAll(a => a.ImpactName == impactName);
        }

        public List<AbnormalImpact> GetAllAbnormalImpacts()
        {
            return abnormalImpacts;
        }

        public AbnormalImpact GetAbnormalImpactByName(string impactName)
        {
            return abnormalImpacts.FirstOrDefault(a => a.ImpactName == impactName);
        }

        public List<AbnormalImpact> GetAbnormalImpactsByScene(string sceneName)
        {
            return abnormalImpacts.Where(a => a.SceneName == sceneName).ToList();
        }

        // ImpactSqlReplace 表操作
        public void AddImpactSqlReplace(ImpactSqlReplace replace)
        {
            impactSqlReplaces.Add(replace);
        }

        public void DeleteImpactSqlReplacesByImpactId(string impactId)
        {
            impactSqlReplaces.RemoveAll(r => r.ImpactId == impactId);
        }

        public List<ImpactSqlReplace> GetImpactSqlReplacesByImpactId(string impactId)
        {
            return impactSqlReplaces.Where(r => r.ImpactId == impactId).ToList();
        }

        // ImpactAction 表操作
        public void AddImpactAction(ImpactAction action)
        {
            impactActions.Add(action);
        }

        public void UpdateImpactAction(ImpactAction action)
        {
            var existing = impactActions.FirstOrDefault(a => 
                a.ImpactName == action.ImpactName && 
                a.GroupFieldValue == action.GroupFieldValue);
            if (existing != null)
            {
                existing.ActionDesc = action.ActionDesc;
                existing.OpOwner = action.OpOwner;
                existing.ActionOwner = action.ActionOwner;
                existing.ActionTool = action.ActionTool;
            }
        }

        public void DeleteImpactAction(string impactName, string groupFieldValue)
        {
            impactActions.RemoveAll(a => 
                a.ImpactName == impactName && 
                a.GroupFieldValue == groupFieldValue);
        }

        public List<ImpactAction> GetAllImpactActions()
        {
            return impactActions;
        }

        public List<ImpactAction> GetImpactActionsByImpactName(string impactName)
        {
            return impactActions.Where(a => a.ImpactName == impactName).ToList();
        }

        public List<ImpactAction> GetImpactActionsByImpactNameAndGroupValue(string impactName, string groupFieldValue)
        {
            return impactActions.Where(a => 
                a.ImpactName == impactName && 
                a.GroupFieldValue == groupFieldValue).ToList();
        }

        // 获取所有唯一的sceneName
        public List<string> GetAllSceneNames()
        {
            return abnormalImpacts.Select(a => a.SceneName).Distinct().ToList();
        }

        // 获取所有唯一的impactName
        public List<string> GetAllImpactNames()
        {
            return abnormalImpacts.Select(a => a.ImpactName).Distinct().ToList();
        }
    }
}