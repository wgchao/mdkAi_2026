using System;

namespace EndoscopyConsumableManagementSystem.Models
{
    /// <summary>
    /// 系统日志模型
    /// </summary>
    public class Log
    {
        /// <summary>
        /// 日志ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 日志时间
        /// </summary>
        public DateTime LogTime { get; set; }

        /// <summary>
        /// 日志级别
        /// </summary>
        public string Level { get; set; }

        /// <summary>
        /// 日志消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 异常信息
        /// </summary>
        public string Exception { get; set; }

        /// <summary>
        /// 调用站点
        /// </summary>
        public string CallSite { get; set; }

        /// <summary>
        /// 线程ID
        /// </summary>
        public int ThreadId { get; set; }

        /// <summary>
        /// 日志记录器名称
        /// </summary>
        public string Logger { get; set; }
    }
}