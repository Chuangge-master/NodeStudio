using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace NodeStudio.Core
{
    public class NodeTerminal
    {
        public string NodeId { get; set; }
        public string Name { get; set; }
        public NodeTerminalType Type { get; set; }
        public Type DataType { get; set; }

        [JsonConverter(typeof(PolyListConverter<IDataValue>))]
        public IDataValue Data {  get; set; }

        public NodeTerminal(NodeTerminalType type, string name, Type dataType = null) 
        {
            Type = type;
            Name = name;
            DataType = dataType ?? typeof(object);
        }

    }
    public enum NodeTerminalType
    {
        Input, Output
    }
    // 数据值
    public interface IDataValue
    {
        object Value { get; }
        Type ValueType { get; }
    }

    // 泛型数据值
    public class DataValue<T> : IDataValue
    {
        public T Value { get; set; }

        object IDataValue.Value => Value;
        public Type ValueType => typeof(T);

        public DataValue(T value)
        {
            Value = value;
        }
    }
}
