using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using LPDF;

namespace LPDF.App.Services
{
    /// <summary>
    /// 文档服务实现 - 负责PDF文档的打开、关闭、保存等操作
    /// </summary>
    public class DocumentService : IDocumentService
    {
        private PDFDocument? _currentDocument;
        private string? _currentFilePath;
        private readonly List<string> _recentFiles = new();
        private readonly ISettingsService _settingsService;

        public DocumentService(ISettingsService settingsService)
        {
            _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
            LoadRecentFiles();
        }

        public PDFDocument? CurrentDocument => _currentDocument;

        public string? CurrentFilePath => _currentFilePath;

        public IList<string> RecentFiles => _recentFiles.AsReadOnly();

        public event EventHandler<DocumentChangedEventArgs>? DocumentChanged;

        public async Task<PDFDocument> OpenDocumentAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("文件路径不能为空", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"文件不存在: {filePath}");

            try
            {
                // 关闭当前文档
                if (_currentDocument != null)
                {
                    await CloseDocumentAsync();
                }

                // 使用LPDFLib打开文档
                var document = await Task.Run(() =>
                {
                    // 这里应该调用LPDFLib的实际API
                    // var openResult = PDFDocument.Open(filePath);
                    // 暂时返回模拟实现
                    return new PDFDocument();
                });

                var oldDocument = _currentDocument;
                _currentDocument = document;
                _currentFilePath = filePath;

                OnDocumentChanged(new DocumentChangedEventArgs
                {
                    OldDocument = oldDocument,
                    NewDocument = _currentDocument,
                    FilePath = _currentFilePath
                });

                return document;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"打开文档失败: {ex.Message}", ex);
            }
        }

        public async Task CloseDocumentAsync()
        {
            if (_currentDocument == null)
                return;

            try
            {
                await Task.Run(() =>
                {
                    // 这里应该调用LPDFLib的实际关闭API
                    // _currentDocument.Close();
                    // 暂时只是清理引用
                });

                var oldDocument = _currentDocument;
                var oldFilePath = _currentFilePath;

                _currentDocument = null;
                _currentFilePath = null;

                OnDocumentChanged(new DocumentChangedEventArgs
                {
                    OldDocument = oldDocument,
                    NewDocument = null,
                    FilePath = oldFilePath
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"关闭文档失败: {ex.Message}", ex);
            }
        }

        public async Task SaveDocumentAsync()
        {
            if (_currentDocument == null || string.IsNullOrWhiteSpace(_currentFilePath))
                throw new InvalidOperationException("没有打开的文档");

            try
            {
                await Task.Run(() =>
                {
                    // 这里应该调用LPDFLib的实际保存API
                    // _currentDocument.Save(_currentFilePath);
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"保存文档失败: {ex.Message}", ex);
            }
        }

        public async Task SaveDocumentAsAsync(string filePath)
        {
            if (_currentDocument == null)
                throw new InvalidOperationException("没有打开的文档");

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("文件路径不能为空", nameof(filePath));

            try
            {
                await Task.Run(() =>
                {
                    // 这里应该调用LPDFLib的实际另存为API
                    // _currentDocument.Save(filePath);
                    _currentFilePath = filePath;
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"另存为失败: {ex.Message}", ex);
            }
        }

        public void AddRecentFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return;

            // 移除重复项
            _recentFiles.Remove(filePath);

            // 添加到开头
            _recentFiles.Insert(0, filePath);

            // 保持最近文件数量限制
            var maxRecentFiles = _settingsService.ApplicationSettings.RecentFilesMax;
            while (_recentFiles.Count > maxRecentFiles)
            {
                _recentFiles.RemoveAt(_recentFiles.Count - 1);
            }

            SaveRecentFiles();
        }

        private void OnDocumentChanged(DocumentChangedEventArgs e)
        {
            DocumentChanged?.Invoke(this, e);
        }

        private void LoadRecentFiles()
        {
            try
            {
                // 从设置中加载最近文件
                var recentFiles = _settingsService.GetSetting<string[]>("RecentFiles", Array.Empty<string>());
                _recentFiles.Clear();
                _recentFiles.AddRange(recentFiles.Where(File.Exists));
            }
            catch
            {
                // 如果加载失败，清空列表
                _recentFiles.Clear();
            }
        }

        private void SaveRecentFiles()
        {
            try
            {
                _settingsService.SetSetting("RecentFiles", _recentFiles.ToArray());
                _settingsService.SaveSettingsAsync().Wait();
            }
            catch
            {
                // 忽略保存失败
            }
        }
    }
}