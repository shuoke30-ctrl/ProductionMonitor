using System;
using System.Collections.Generic;
using System.Text;

namespace PM.Models
{
    /// <summary>
    /// 标签实时值
    /// </summary>
    public class TagValue
    {
        public int TagId { get; set; }         // 对应标签ID
        public string TagName { get; set; } = string.Empty;  // 标签名
        public double Value { get; set; }      // 当前值
        public bool IsAlarm { get; set; }      // 是否报警
        public DateTime Timestamp { get; set; }// 采集时间
    }

}
