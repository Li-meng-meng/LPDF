// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

#ifndef LPDFKIT_INCLUDE_LPDFKIT_H_
#define LPDFKIT_INCLUDE_LPDFKIT_H_

// LPDFkit C API 主头文件
//
// 本头文件提供 LPDF 原生 C API 的统一入口点。
// 包含核心功能模块的头文件：
// - 文档管理 (lpdf_document.h)
// - 页面管理 (lpdf_page.h)
// - 渲染操作 (lpdf_render.h)
// - 文本提取 (lpdf_text.h)
// - 资源管理 (lpdf_resources.h)

#ifdef __cplusplus
extern "C" {
#endif

// 版本信息
#define LPDF_VERSION_MAJOR 1
#define LPDF_VERSION_MINOR 0
#define LPDF_VERSION_PATCH 0
#define LPDF_VERSION_STRING "1.0.0"

// 平台检测
#if defined(_WIN64) || defined(__x86_64__)
#define LPDF_ARCH_X64 1
#elif defined(_WIN32) || defined(__i386__)
#define LPDF_ARCH_X86 1
#elif defined(_ARM64_) || defined(__aarch64__)
#define LPDF_ARCH_ARM64 1
#else
#define LPDF_ARCH_UNKNOWN 1
#endif

// 核心模块头文件
// 注意：这些头文件将在后续任务中实现

// 文档管理
#include "lpdf_document.h"

// 页面管理
#include "lpdf_page.h"

// 渲染操作
#include "lpdf_render.h"

// 文本提取
#include "lpdf_text.h"

// 资源管理和注释
#include "lpdf_resources.h"

// 库生命周期
#include "lpdf_library.h"

// 基础类型定义
#include "lpdf_types.h"

#ifdef __cplusplus
}
#endif

#endif  // LPDFKIT_INCLUDE_LPDFKIT_H_
