# LPDFkit.Native 构建指南

## 环境要求

### 必需工具
- **CMake**: 3.20 或更高版本
- **Ninja**: 最新版本
- **Visual Studio**: 2019 或更高版本（Community/Professional/Enterprise）
- **Windows SDK**: Windows 10 SDK 或更高版本

### 可选工具
- **Git**: 用于版本控制（PDFium 源码管理）
- **Python 3**: PDFium 构建依赖（后续需要）

## 安装依赖

### 1. 安装 CMake
```bash
# 使用 Chocolatey
choco install cmake

# 或从官网下载安装
# https://cmake.org/download/
```

### 2. 安装 Ninja
```bash
# 使用 Chocolatey
choco install ninja

# 或下载二进制文件
# https://github.com/ninja-build/ninja/releases
```

### 3. Visual Studio 设置
确保安装了以下组件：
- C++ 构建工具
- Windows SDK
- CMake 工具（可选）

## 快速开始

### 方法一：使用构建脚本（推荐）

1. **打开 Developer Command Prompt**
   ```cmd
   # 在开始菜单搜索 "Developer Command Prompt for VS 2022"
   ```

2. **运行构建脚本**
   ```cmd
   cd E:\LPDF\LPDF\LPDFkit.Native
   build.bat          # Release 构建
   build.bat debug    # Debug 构建
   ```

3. **验证构建**
   ```cmd
   cd build
   ctest -V
   ```

### 方法二：手动构建

1. **创建构建目录**
   ```cmd
   mkdir build
   cd build
   ```

2. **配置 CMake**
   ```cmd
   cmake -G Ninja -DCMAKE_BUILD_TYPE=Release ..
   ```

3. **编译**
   ```cmd
   ninja
   ```

4. **运行测试**
   ```cmd
   ctest -V
   ```

## 构建输出

### 目录结构
```
build/
├── bin/              # 可执行文件和 DLL
│   └── LPDFkit.dll   # 主要的动态链接库
├── lib/              # 静态库
│   ├── LPDFkit.lib   # 导入库
│   └── LPDFkit_static.lib  # 静态库
└── tests/            # 测试可执行文件
    └── lpdfkit_tests.exe
```

## 架构支持

当前支持的目标架构：
- **x64** (默认)
- **x86** - 使用 32 位 Developer Command Prompt
- **ARM64** - 使用 ARM64 工具链

## 常见问题

### 问题 1: "MSVC environment not detected"
**解决方案**: 确保从 Visual Studio Developer Command Prompt 运行构建脚本。

### 问题 2: "CMake not found"
**解决方案**: 安装 CMake 并将其添加到系统 PATH。

### 问题 3: "Ninja not found"
**解决方案**: 安装 Ninja 并将其添加到系统 PATH。

### 问题 4: PDFium 相关的编译错误
**解决方案**: 确保 `E:\LPDF\pdfium_dev` 目录存在且包含完整的 PDFium 源码。

## 高级配置

### 指定自定义安装路径
```cmd
cmake -DCMAKE_INSTALL_PREFIX=C:\LPDF\install ..
```

### 启用详细输出
```cmd
ninja -v
```

### 清理构建
```cmd
cd build
ninja clean
# 或完全删除
cd ..
rmdir /s /q build
```

## CI/CD 集成

构建脚本设计为可在 CI/CD 环境中运行：
```yaml
# GitHub Actions 示例
- name: Build LPDFkit.Native
  run: |
    call "C:\Program Files\Microsoft Visual Studio\2022\Community\VC\Auxiliary\Build\vcvars64.bat"
    cd LPDF\LPDF\LPDFkit.Native
    build.bat
    cd build
    ctest -V
```

## 性能优化建议

1. **使用 Release 构建** 进行性能测试
2. **启用 LTO** (Link Time Optimization) - 在 CMakeLists.txt 中添加
3. **多核编译** - Ninja 自动检测并使用多个 CPU 核心

---

**如有问题，请联系**: LPDF-Engine-Lead 或查阅项目文档。
