namespace PM.Models
{
    public class TagConfig
    {
        public int Id { get; set; }
        public int DeviceId { get; set; }
        public string TagName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // 数据类型相关
        public string DataType { get; set; } = string.Empty;
        public int DataLength { get; set; } = 4;
        public string FormatType { get; set; } = string.Empty;

        // 地址相关
        public int AsLength { get; set; } = 4;
        public int AsOffset { get; set; }
        public int AsBitOffset { get; set; } = 0;

        // 线性标定
        public bool ScaleValid { get; set; }
        public double AsMin { get; set; }
        public double AsMax { get; set; }
        public double OsMin { get; set; }
        public double OsMax { get; set; }

        // 其他
        public string Unit { get; set; } = string.Empty;
        public double MinValue { get; set; }
        public double MaxValue { get; set; }

        /// <summary>
        /// 原始值换算成工程值
        /// </summary>
        public double ConvertValue(double rawValue)
        {
            if (!ScaleValid || AsMax == AsMin)
                return rawValue;

            return (rawValue - AsMin) / (AsMax - AsMin)
                   * (OsMax - OsMin) + OsMin;
        }
    }


}