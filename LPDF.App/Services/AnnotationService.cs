using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LPDF.App.Services
{
    /// <summary>
    /// 注释服务实现 - 负责PDF注释的创建、编辑、删除等操作
    /// </summary>
    public class AnnotationService : IAnnotationService
    {
        private readonly ConcurrentDictionary<int, List<LPDFAnnotation>> _pageAnnotations = new();
        private string _currentAnnotationColor = "#FF0000";
        private double _currentAnnotationThickness = 2.0;
        private string _currentAnnotationFont = "Arial";
        private double _currentAnnotationFontSize = 12.0;

        public string CurrentAnnotationColor => _currentAnnotationColor;
        public double CurrentAnnotationThickness => _currentAnnotationThickness;
        public (string fontName, double fontSize) CurrentAnnotationFont => (_currentAnnotationFont, _currentAnnotationFontSize);

        public event EventHandler<AnnotationChangedEventArgs>? AnnotationChanged;

        public Task<LPDFAnnotation> CreateTextAnnotationAsync(int pageNumber, LPDFRect rect, string text)
        {
            if (pageNumber < 1)
                throw new ArgumentException("页码必须大于0", nameof(pageNumber));

            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("注释文本不能为空", nameof(text));

            return Task.Run(() =>
            {
                // 这里应该调用LPDFLib的实际API
                // var annotation = LPDFAnnotation.CreateText(pageNumber, rect, text);
                // 暂时返回模拟实现
                var annotation = new LPDFAnnotation
                {
                    Type = LPDFAnnotationType.Text,
                    PageNumber = pageNumber,
                    Rect = rect,
                    Contents = text,
                    Color = _currentAnnotationColor
                };

                AddAnnotationToPage(pageNumber, annotation);

                OnAnnotationChanged(new AnnotationChangedEventArgs
                {
                    Annotation = annotation,
                    ChangeType = LPDFAnnotationChangeType.Added,
                    PageNumber = pageNumber
                });

                return annotation;
            });
        }

        public Task<LPDFAnnotation> CreateHighlightAnnotationAsync(int pageNumber, IEnumerable<LPDFRect> rects)
        {
            if (pageNumber < 1)
                throw new ArgumentException("页码必须大于0", nameof(pageNumber));

            if (rects == null || !rects.Any())
                throw new ArgumentException("高亮区域不能为空", nameof(rects));

            return Task.Run(() =>
            {
                // 这里应该调用LPDFLib的实际API
                // var annotation = LPDFAnnotation.CreateHighlight(pageNumber, rects.ToArray());
                // 暂时返回模拟实现
                var annotation = new LPDFAnnotation
                {
                    Type = LPDFAnnotationType.Highlight,
                    PageNumber = pageNumber,
                    Rects = rects.ToArray(),
                    Color = _currentAnnotationColor
                };

                AddAnnotationToPage(pageNumber, annotation);

                OnAnnotationChanged(new AnnotationChangedEventArgs
                {
                    Annotation = annotation,
                    ChangeType = LPDFAnnotationChangeType.Added,
                    PageNumber = pageNumber
                });

                return annotation;
            });
        }

        public Task<LPDFAnnotation> CreateShapeAnnotationAsync(int pageNumber, LPDFAnnotationType annotationType, LPDFRect rect)
        {
            if (pageNumber < 1)
                throw new ArgumentException("页码必须大于0", nameof(pageNumber));

            if (!IsValidShapeType(annotationType))
                throw new ArgumentException("无效的图形注释类型", nameof(annotationType));

            return Task.Run(() =>
            {
                // 这里应该调用LPDFLib的实际API
                // var annotation = LPDFAnnotation.CreateShape(pageNumber, annotationType, rect);
                // 暂时返回模拟实现
                var annotation = new LPDFAnnotation
                {
                    Type = annotationType,
                    PageNumber = pageNumber,
                    Rect = rect,
                    Color = _currentAnnotationColor,
                    Thickness = _currentAnnotationThickness
                };

                AddAnnotationToPage(pageNumber, annotation);

                OnAnnotationChanged(new AnnotationChangedEventArgs
                {
                    Annotation = annotation,
                    ChangeType = LPDFAnnotationChangeType.Added,
                    PageNumber = pageNumber
                });

                return annotation;
            });
        }

        public Task DeleteAnnotationAsync(LPDFAnnotation annotation)
        {
            if (annotation == null)
                throw new ArgumentNullException(nameof(annotation));

            return Task.Run(() =>
            {
                var pageNumber = annotation.PageNumber;

                if (_pageAnnotations.TryGetValue(pageNumber, out var annotations))
                {
                    annotations.Remove(annotation);

                    // 这里应该调用LPDFLib的实际删除API
                    // annotation.Delete();

                    OnAnnotationChanged(new AnnotationChangedEventArgs
                    {
                        Annotation = annotation,
                        ChangeType = LPDFAnnotationChangeType.Deleted,
                        PageNumber = pageNumber
                    });
                }
            });
        }

        public Task UpdateAnnotationAsync(LPDFAnnotation annotation)
        {
            if (annotation == null)
                throw new ArgumentNullException(nameof(annotation));

            return Task.Run(() =>
            {
                var pageNumber = annotation.PageNumber;

                // 这里应该调用LPDFLib的实际更新API
                // annotation.Update();

                OnAnnotationChanged(new AnnotationChangedEventArgs
                {
                    Annotation = annotation,
                    ChangeType = LPDFAnnotationChangeType.Modified,
                    PageNumber = pageNumber
                });
            });
        }

        public Task<IEnumerable<LPDFAnnotation>> GetPageAnnotationsAsync(int pageNumber)
        {
            if (pageNumber < 1)
                throw new ArgumentException("页码必须大于0", nameof(pageNumber));

            return Task.Run(() =>
            {
                if (_pageAnnotations.TryGetValue(pageNumber, out var annotations))
                {
                    return annotations.AsEnumerable();
                }

                return Enumerable.Empty<LPDFAnnotation>();
            });
        }

        public void SetAnnotationColor(string color)
        {
            if (string.IsNullOrWhiteSpace(color))
                throw new ArgumentException("颜色值不能为空", nameof(color));

            _currentAnnotationColor = color;
        }

        public void SetAnnotationThickness(double thickness)
        {
            if (thickness <= 0)
                throw new ArgumentException("线宽必须大于0", nameof(thickness));

            _currentAnnotationThickness = thickness;
        }

        public void SetAnnotationFont(string fontName, double fontSize)
        {
            if (string.IsNullOrWhiteSpace(fontName))
                throw new ArgumentException("字体名称不能为空", nameof(fontName));

            if (fontSize <= 0)
                throw new ArgumentException("字体大小必须大于0", nameof(fontSize));

            _currentAnnotationFont = fontName;
            _currentAnnotationFontSize = fontSize;
        }

        private void AddAnnotationToPage(int pageNumber, LPDFAnnotation annotation)
        {
            if (!_pageAnnotations.ContainsKey(pageNumber))
            {
                _pageAnnotations[pageNumber] = new List<LPDFAnnotation>();
            }

            _pageAnnotations[pageNumber].Add(annotation);
        }

        private void OnAnnotationChanged(AnnotationChangedEventArgs e)
        {
            AnnotationChanged?.Invoke(this, e);
        }

        private static bool IsValidShapeType(LPDFAnnotationType type)
        {
            return type == LPDFAnnotationType.Rectangle ||
                   type == LPDFAnnotationType.Circle ||
                   type == LPDFAnnotationType.Line ||
                   type == LPDFAnnotationType.Polyline ||
                   type == LPDFAnnotationType.Polygon;
        }
    }

    // 模拟LPDFLib中的注释类型（实际应该在LPDFLib中定义）
    public enum LPDFAnnotationType
    {
        Text,
        Highlight,
        Underline,
        StrikeOut,
        Rectangle,
        Circle,
        Line,
        Polyline,
        Polygon,
        Ink,
        Stamp
    }

    // 模拟LPDFLib中的注释类（实际应该在LPDFLib中定义）
    public class LPDFAnnotation
    {
        public LPDFAnnotationType Type { get; set; }
        public int PageNumber { get; set; }
        public LPDFRect Rect { get; set; } = new LPDFRect(0, 0, 0, 0);
        public LPDFRect[]? Rects { get; set; }
        public string Contents { get; set; } = string.Empty;
        public string Color { get; set; } = "#FF0000";
        public double Thickness { get; set; } = 2.0;
    }

    // 模拟LPDFLib中的矩形结构（实际应该在LPDFLib中定义）
    public struct LPDFRect
    {
        public double Left { get; set; }
        public double Top { get; set; }
        public double Right { get; set; }
        public double Bottom { get; set; }

        public LPDFRect(double left, double top, double right, double bottom)
        {
            Left = left;
            Top = top;
            Right = right;
            Bottom = bottom;
        }

        public double Width => Right - Left;
        public double Height => Bottom - Top;
    }
}