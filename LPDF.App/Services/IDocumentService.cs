using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LPDF;

namespace LPDF.App.Services
{
    /// <summary>
    /// 文档服务接口 - 负责PDF文档的打开、关闭、保存等操作
    /// </summary>
    public interface IDocumentService
    {
        /// <summary>
        /// 打开PDF文档
        /// </summary>
        /// <param name="filePath">PDF文件路径</param>
        /// <returns>打开的文档对象</returns>
        Task<PDFDocument> OpenDocumentAsync(string filePath);

        /// <summary>
        /// 关闭当前文档
        /// </summary>
        Task CloseDocumentAsync();

        /// <summary>
        /// 保存当前文档
        /// </summary>
        Task SaveDocumentAsync();

        /// <summary>
        /// 另存为文档
        /// </summary>
        /// <param name="filePath">目标文件路径</param>
        Task SaveDocumentAsAsync(string filePath);

        /// <summary>
        /// 获取当前文档
        /// </summary>
        PDFDocument? CurrentDocument { get; }

        /// <summary>
        /// 当前文档文件路径
        /// </summary>
        string? CurrentFilePath { get; }

        /// <summary>
        /// 文档变更事件
        /// </summary>
        event EventHandler<DocumentChangedEventArgs>? DocumentChanged;

        /// <summary>
        /// 最近打开的文件列表
        /// </summary>
        IList<string> RecentFiles { get; }

        /// <summary>
        /// 添加到最近文件列表
        /// </summary>
        void AddRecentFile(string filePath);
    }

    /// <summary>
    /// 文档变更事件参数
    /// </summary>
    public class DocumentChangedEventArgs : EventArgs
    {
        public PDFDocument? OldDocument { get; set; }
        public PDFDocument? NewDocument { get; set; }
        public string? FilePath { get; set; }
    }
}