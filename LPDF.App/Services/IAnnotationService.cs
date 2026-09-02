using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LPDF.App.Services
{
    /// <summary>
    /// 注释服务接口 - 负责PDF注释的创建、编辑、删除等操作
    /// </summary>
    public interface IAnnotationService
    {
        /// <summary>
        /// 创建文本注释
        /// </summary>
        /// <param name="pageNumber">页码</param>
        /// <param name="rect">注释位置和大小</param>
        /// <param name="text">注释文本</param>
        Task<LPDFAnnotation> CreateTextAnnotationAsync(int pageNumber, LPDFRect rect, string text);

        /// <summary>
        /// 创建高亮注释
        /// </summary>
        /// <param name="pageNumber">页码</param>
        /// <param name="rects">高亮区域集合</param>
        Task<LPDFAnnotation> CreateHighlightAnnotationAsync(int pageNumber, IEnumerable<LPDFRect> rects);

        /// <summary>
        /// 创建图形注释（矩形、圆形、线条等）
        /// </summary>
        /// <param name="pageNumber">页码</param>
        /// <param name="annotationType">注释类型</param>
        /// <param name="rect">注释位置和大小</param>
        Task<LPDFAnnotation> CreateShapeAnnotationAsync(int pageNumber, LPDFAnnotationType annotationType, LPDFRect rect);

        /// <summary>
        /// 删除注释
        /// </summary>
        Task DeleteAnnotationAsync(LPDFAnnotation annotation);

        /// <summary>
        /// 更新注释属性
        /// </summary>
        Task UpdateAnnotationAsync(LPDFAnnotation annotation);

        /// <summary>
        /// 获取指定页面的所有注释
        /// </summary>
        Task<IEnumerable<LPDFAnnotation>> GetPageAnnotationsAsync(int pageNumber);

        /// <summary>
        /// 设置注释颜色
        /// </summary>
        void SetAnnotationColor(string color);

        /// <summary>
        /// 设置注释线宽
        /// </summary>
        void SetAnnotationThickness(double thickness);

        /// <summary>
        /// 设置注释字体
        /// </summary>
        void SetAnnotationFont(string fontName, double fontSize);

        /// <summary>
        /// 注释变更事件
        /// </summary>
        event EventHandler<AnnotationChangedEventArgs>? AnnotationChanged;

        /// <summary>
        /// 获取当前注释颜色
        /// </summary>
        string CurrentAnnotationColor { get; }

        /// <summary>
        /// 获取当前注释线宽
        /// </summary>
        double CurrentAnnotationThickness { get; }

        /// <summary>
        /// 获取当前注释字体
        /// </summary>
        (string fontName, double fontSize) CurrentAnnotationFont { get; }
    }

    /// <summary>
    /// 注释变更事件参数
    /// </summary>
    public class AnnotationChangedEventArgs : EventArgs
    {
        public required LPDFAnnotation Annotation { get; set; }
        public LPDFAnnotationChangeType ChangeType { get; set; }
        public int PageNumber { get; set; }
    }

    /// <summary>
    /// 注释变更类型
    /// </summary>
    public enum LPDFAnnotationChangeType
    {
        Added,
        Modified,
        Deleted
    }
}