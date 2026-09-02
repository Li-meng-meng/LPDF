# PDFium 集成指南

## PDFium 源码位置

LPDFkit.Native 依赖位于 `E:\LPDF\pdfium_dev` 的 PDFium 源码。

## 当前状态

- ✅ **PDFium 源码**: 已克隆到 `E:\LPDF\pdfium_dev`
- ✅ **Git 仓库**: 已正确初始化，初始提交为 `717d73c91`
- ✅ **远程源**: `https://github.com/chromium/pdfium.git`

## 集成策略

### 1. 当前阶段：源码引用

在 LPDFkit.Native 的 CMake 配置中，我们直接引用 PDFium 源码路径：

```cmake
set(PDFIUM_SOURCE_DIR "${CMAKE_CURRENT_SOURCE_DIR}/../../../pdfium_dev")
include_directories(
    ${PDFIUM_SOURCE_DIR}
    ${PDFIUM_SOURCE_DIR}/public
    ${PDFIUM_SOURCE_DIR}/third_party
)
```

### 2. 后续阶段：PDFium 构建

完整的 PDFium 集成将需要：

#### 阶段 1：PDFium 本地构建
```bash
# 需要 depot_tools 和 Python 环境
cd E:\LPDF\pdfium_dev
gn gen out/Release
ninja -C out/Release pdfium
```

#### 阶段 2：链接 PDFium 库
在 CMake 中添加：
```cmake
# 添加 PDFium 库
add_library(pdfium STATIC IMPORTED)
set_property(TARGET pdfium PROPERTY
    IMPORTED_LOCATION ${PDFIUM_BUILD_DIR}/pdfium.lib
)
target_link_libraries(LPDFkit PRIVATE pdfium)
```

### 3. API 适配层

我们的 C API 将封装 PDFium 的 C++ API：

```cpp
// 示例：文档加载
LPDF_Document* LPDF_LoadFromFile(const char* path) {
    // 调用 PDFium 的 FPDF_LoadDocument
    // 包装错误处理
    // 返回 LPDF 文档句柄
}
```

## PDFium 模块映射

### 核心 PDFium 功能

| PDFium 组件 | LPDF API 模块 | 状态 |
|-------------|--------------|------|
| `FPDF_DOCUMENT` | `lpdf_document.h` | 🔄 待实现 |
| `FPDF_PAGE` | `lpdf_page.h` | 🔄 待实现 |
| `FPDF_VIEW` | `lpdf_render.h` | 🔄 待实现 |
| `FPDF_TEXT` | `lpdf_text.h` | 🔄 待实现 |
| 字体/图像资源 | `lpdf_resources.h` | 🔄 待实现 |

## 上游更新策略

### 安全补丁跟踪
1. **监控**: PDFium 安全公告
2. **评估**: 对 LPDF 的影响评估
3. **合并**: 选择性合并关键补丁

### 更新流程
```bash
cd E:\LPDF\pdfium_dev
git fetch origin
git checkout origin/main
# 评估变更...
# 创建 LPDF 分支
git checkout -b lpdf/custom-2026-08-22
# 应用自定义修改
```

## 构建复杂性

PDFium 使用 Google 的构建系统（GN + Ninja），具有以下复杂性：

### 依赖项
- **Skia**: 图形渲染库
- **第三方库**: ICU, zlib, libpng 等
- **工具**: depot_tools, Python 3

### 构建时间
- **首次构建**: 约 30-60 分钟
- **增量构建**: 约 1-5 分钟
- **磁盘空间**: 约 2-3 GB

## 当前限制

⚠️ **重要提示**: 当前阶段我们仅设置目录结构和头文件引用，完整的 PDFium 构建集成将在后续阶段完成。

当前可以：
- ✅ 创建 LPDF C API 头文件结构
- ✅ 设置 CMake 构建系统
- ✅ 实现基础 C 函数签名

当前不能：
- ❌ 实际链接 PDFium 库
- ❌ 调用 PDFium 函数
- ❌ 运行完整的集成测试

## 下一步工作

1. **实现核心 C API 头文件** (Task 4)
2. **设置完整的 PDFium 构建流程**
3. **实现 PDFium 函数封装**
4. **编写集成测试**

---

**技术负责人**: LPDF-Engine-Lead  
**最后更新**: 2026-08-22
