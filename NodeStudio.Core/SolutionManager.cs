using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using NodeStudio.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace NodeStudio.Core
{
    public class SolutionManager
    {
        private readonly string systemSettingPath = "./system.json";

        private readonly string solutionDir = "./Solutions";

        private JsonSerializerSettings _settings = new()
        {
            TypeNameHandling = TypeNameHandling.Auto,
            MissingMemberHandling = MissingMemberHandling.Ignore, // 兼容字段缺失场景
        };

        private static readonly Lazy<SolutionManager> _lazyInstance = new(() => new SolutionManager());

        public static SolutionManager Instance => _lazyInstance.Value;

        public Solution? CurrentSolution { get; set; } = null;

        public SystemSetting Setting { get; set; } = null;

        private SolutionManager() 
        {
            Directory.CreateDirectory(solutionDir);
        }

        public void Init()
        {
            LoadSetting();
            NodeFactory.LoadNodeTypes();
            LoadSolution(Setting.LastSolution);
        }
        /// <summary>
        /// 保存系统设置
        /// </summary>
        public void SaveSetting()
        {
            Directory.CreateDirectory(solutionDir);
            File.WriteAllText(systemSettingPath, JsonConvert.SerializeObject(Setting));
        }
        /// <summary>
        /// 加载系统设置
        /// </summary>
        public void LoadSetting()
        {
            if (!File.Exists(systemSettingPath))
            {
                Setting = new SystemSetting();
                return;
            }
            Setting = JsonConvert.DeserializeObject<SystemSetting>(File.ReadAllText(systemSettingPath));
            Setting ??= new SystemSetting();
        }

        /// <summary>
        /// 保存方案
        /// </summary>
        public void SaveSolution()
        {
            if(CurrentSolution is null) return;
            var filePath = Path.Combine(solutionDir, CurrentSolution.Name, "solution.json");
            File.WriteAllText(filePath, JsonConvert.SerializeObject(CurrentSolution, _settings));
        }

        /// <summary>
        /// 加载方案
        /// </summary>
        public void LoadSolution(string solutionName)
        {
            if (string.IsNullOrEmpty(solutionName)) return;

            var filePath = Path.Combine(solutionDir, solutionName, "solution.json");
            if (!File.Exists(filePath))
            {
                return;
            }

            var json = File.ReadAllText(filePath);
            var sln = JsonConvert.DeserializeObject<Solution>(json, _settings);
            CurrentSolution = sln is null ? CurrentSolution : sln;
        }
        public (bool ok, string error) CreateSolution(string solutionName)
        {
            foreach (var item in Directory.GetDirectories(solutionDir))
            {
                if (item.Contains(solutionName)) return (false, "方案名称已存在");
            }
            CurrentSolution = new Solution() { Name = solutionName };
            return (true, "");
        }
    }
    
}
