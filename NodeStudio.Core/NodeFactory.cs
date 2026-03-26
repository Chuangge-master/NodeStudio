using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using NodeStudio.Core.Attributes;

namespace NodeStudio.Core
{
    public class NodeFactory
    {
        private static readonly Dictionary<Type, Func<BaseNode>> _nodeCreators = [];
        public static List<Type> NodeTypes => _nodeCreators.Keys.ToList();
        public static Dictionary<string, List<NodeInfo>> NodeGroupDic { get; } = [];

        /// <summary>
        /// 加载指定目录下所有派生自 BaseNode 的类型
        /// </summary>
        /// <param name="pluginDir">插件目录（默认程序运行目录下的 Plugins 文件夹）</param>
        public static void LoadNodeTypes(string pluginDir = "Plugins")
        {
            _nodeCreators.Clear();

            // 确保插件目录存在
            if (!Directory.Exists(pluginDir))
            {
                Directory.CreateDirectory(pluginDir);
                return;
            }

            // 加载所有 DLL 文件
            var dllFiles = Directory.GetFiles(pluginDir, "*.dll");
            foreach (var dllPath in dllFiles)
            {
                // 加载程序集
                var assembly = Assembly.LoadFrom(dllPath);
                RegisterNodeTypes(assembly);

            }

            // 加载当前程序集内的工具类型
            var currentAssembly = Assembly.GetExecutingAssembly();
            RegisterNodeTypes(currentAssembly);


        }
        /// <summary>
        /// 注册程序集中的所有Node类型（编译表达式树）
        /// </summary>
        private static void RegisterNodeTypes(Assembly assembly)
        {
            var internalNodeTypes = assembly.GetTypes()
                .Where(t => !t.IsAbstract && typeof(BaseNode).IsAssignableFrom(t));
            foreach (var nodeType in internalNodeTypes)
            {
                // 获取node元数据
                var meta_attr = nodeType.GetCustomAttribute<NodeMetaAttribute>() 
                    ?? throw new Exception("BaseNode的派生类必须使用 [NodeMeta] 特性");
                var group_attr = nodeType.GetCustomAttribute<NodeGroupAttribute>();

                var info = new NodeInfo(nodeType, meta_attr.Name, meta_attr.Description);
                if(group_attr is null) AddNodeInfo(info);
                else AddNodeInfo(info, group_attr.Name);

                // 获取无参构造函数
                var ctor = nodeType.GetConstructor(Type.EmptyTypes);
                if (ctor == null) continue;

                var newExpr = Expression.New(ctor);
                var lambda = Expression.Lambda<Func<BaseNode>>(newExpr);
                var creator = lambda.Compile();

                _nodeCreators[nodeType] = creator;
            }
        }
        private static void AddNodeInfo(NodeInfo info, string groupName = "Default")
        {
            if (NodeGroupDic.ContainsKey(groupName))
            {
                NodeGroupDic[groupName].Add(info);
            }
            else
            {
                NodeGroupDic.Add(groupName, [info]);
            }
        }

        /// <summary>
        /// 通过类型全名创建实例（表达式树方式）
        /// </summary>
        public static BaseNode CreateNode(Type nodeType)
        {
            if (_nodeCreators.TryGetValue(nodeType, out var creator))
            {
                return creator();
            }

            throw new ArgumentException($"未注册的工具类型：{nodeType.FullName}");
        }
    }
}
