# LPDFkit.Native

LPDF 原生 C API 库 - 基于 PDFium 的 PDF 渲染引擎核心组件。

## 目录结构

```
LPDFkit.Native/
├── include/          # 公共 C API 头文件
├── src/             # C API 实现源码
├── tests/           # 单元测试
└── README.md        # 本文件
```

## 职责

LPDFkit.Native 是 LPDF 的核心渲染引擎，负责：

1. **PDF 文档处理**: 文档加载、页面管理、结构解析
2. **页面渲染**: 将 PDF 页面渲染到图像缓冲区
3. **文本提取**: 从 PDF 页面提取文本内容和位置信息
4. **资源管理**: 字体、图像、色彩空间的正确生命周期管理
5. **线程安全**: 确保多线程环境下的安全访问

## 依赖关系

- **上游依赖**: PDFium (E:\LPDF\pdfium_dev)
- **下游消费者**: LPDFkit.Interop (C# P/Invoke 调用此 C API)

## 构建要求

- **平台**: Windows 10+ (x64, x86, ARM64)
- **编译器**: MSVC 2019+ / Visual Studio 2019+
- **构建系统**: CMake 3.20+ + Ninja
- **C 标准**: C11
- **C++ 标准**: C++17

## 线程安全保证

本库提供的 C API 必须满足以下线程安全要求：

- **文档对象**: 线程安全，支持并发读取
- **页面对象**: 与文档对象绑定，继承文档的线程安全性
- **渲染上下文**: 每个线程独立的上下文，无共享状态
- **资源管理**: 使用 RAII 模式确保资源自动清理

## 开发约束

- ❌ 禁止复制 Samplecode 的任何代码或资源
- ❌ 不提交编译产物（*.dll, *.lib, *.obj）
- ✅ 所有公共 API 必须与 `docs/architecture/c-api/` 规范一致
- ✅ 遵循 Google C++ Style Guide

## 版本信息

- **基于**: PDFium (Chromium PDFium)
- **API 版本**: 1.0 (根据 `docs/architecture/c-api/lpdfkit-c-api-draft.md`)
- **首次构建**: 2026-08-22

---

**技术负责人**: LPDF-Engine-Lead  
**维护者**: LPDF 开发团队
