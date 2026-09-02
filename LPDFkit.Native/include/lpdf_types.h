// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

#ifndef LPDFKIT_INCLUDE_LPDF_TYPES_H_
#define LPDFKIT_INCLUDE_LPDF_TYPES_H_

#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

// =============================================================================
// Error Codes
// =============================================================================

#define LPDF_SUCCESS                         0
#define LPDF_ERROR_UNKNOWN                 -1
#define LPDF_ERROR_INVALID_PARAM           -2
#define LPDF_ERROR_OUT_OF_MEMORY           -3
#define LPDF_ERROR_FILE_NOT_FOUND          -4
#define LPDF_ERROR_FILE_ACCESS             -5
#define LPDF_ERROR_PASSWORD_REQUIRED       -6
#define LPDF_ERROR_PASSWORD_INVALID        -7
#define LPDF_ERROR_CORRUPTED_FILE          -8
#define LPDF_ERROR_UNSUPPORTED_VERSION    -9
#define LPDF_ERROR_PAGE_NOT_FOUND         -10
#define LPDF_ERROR_ANNOT_NOT_FOUND        -11
#define LPDF_ERROR_OPERATION_CANCELLED    -12
#define LPDF_ERROR_RENDER_FAILED          -13
#define LPDF_ERROR_FONT_NOT_FOUND         -14
#define LPDF_ERROR_ENCRYPTION_FAILED      -15
#define LPDF_ERROR_PERMISSION_DENIED      -16

// Internal errors (should not bubble to interop)
#define LPDF_ERROR_INTERNAL_STATE        -100
#define LPDF_ERROR_NATIVE_CALL_FAILED    -101

// =============================================================================
// Core Types and Handles
// =============================================================================

// Forward declarations for opaque handles
typedef struct LPDF_DocumentRec* LPDF_DOCUMENT;
typedef struct LPDF_PageRec* LPDF_PAGE;
typedef struct LPDF_AnnotRec* LPDF_ANNOTATION;
typedef struct LPDF_TextPageRec* LPDF_TEXTPAGE;
typedef struct LPDF_SearchRec* LPDF_SEARCH;

// Renderer types
typedef struct LPDF_RendererRec* LPDF_RENDERER;
typedef void* LPDF_BITMAP;  // Platform-specific bitmap handle

// Callback types
typedef void (*LPDF_PasswordCallback)(const char* password, void* user_data);
typedef void (*LPDF_ProgressCallback)(int current, int total, void* user_data);
typedef int (*LPDF_PageRenderCallback)(LPDF_PAGE page, LPDF_BITMAP bitmap, void* user_data);

// =============================================================================
// Save Flags
// =============================================================================

#define LPDF_SAVE_INCREMENTAL    0x01  // Append changes (default, fast)
#define LPDF_SAVE_FULL           0x02  // Rewrite entire file (slow but smaller)
#define LPDF_SAVE_NO_INCREMENTAL  0x04  // Force full save
#define LPDF_SAVE_LINEARIZED     0x08  // Optimize for web viewing

// =============================================================================
// Render Flags
// =============================================================================

#define LPDF_RENDER_ANNOTATIONS    0x01  // Render annotations
#define LPDF_RENDER_FORM_FIELDS    0x02  // Render form fields
#define LPDF_RENDER_NO_SMOOTH      0x04  // Disable anti-aliasing
#define LPDF_RENDER_GRAYSCALE      0x08  // Render in grayscale
#define LPDF_RENDER_LIMIT_CACHE    0x10  // Limit memory usage for large pages

// =============================================================================
// Annotation Types
// =============================================================================

#define LPDF_ANNOT_TEXT            1  // Text/sticky note
#define LPDF_ANNOT_LINK            2  // Link
#define LPDF_ANNOT_HIGHLIGHT       3  // Highlight
#define LPDF_ANNOT_UNDERLINE       4  // Underline
#define LPDF_ANNOT_STRIKEOUT       5  // Strikeout
#define LPDF_ANNOT_SQUIGGLY        6  // Squiggly underline
#define LPDF_ANNOT_INK             7  // Freehand drawing
#define LPDF_ANNOT_STAMP           8  // Stamp
#define LPDF_ANNOT_FILEATTACHMENT  9  // File attachment
#define LPDF_ANNOT_POPUP          10  // Popup window
#define LPDF_ANNOT_LINE           11  // Line
#define LPDF_ANNOT_SQUARE         12  // Square rectangle
#define LPDF_ANNOT_CIRCLE         13  // Circle ellipse
#define LPDF_ANNOT_POLYGON        14  // Polygon
#define LPDF_ANNOT_POLYLINE       15  // Polyline
#define LPDF_ANNOT_COUNT         16  // Number of annotation types

// =============================================================================
// Color Types
// =============================================================================

#define LPDF_COLOR_STROKE         0  // Stroke/border color
#define LPDF_COLOR_FILL           1  // Fill color

// =============================================================================
// Permission Flags
// =============================================================================

#define LPDF_PERMISSION_PRINT           0x0004  // Allow printing
#define LPDF_PERMISSION_MODIFY          0x0008  // Allow document modification
#define LPDF_PERMISSION_COPY            0x0010  // Allow copy/extract
#define LPDF_PERMISSION_ANNOTATE        0x0020  // Allow annotations
#define LPDF_PERMISSION_FILL_FORMS      0x0100  // Allow form filling
#define LPDF_PERMISSION_EXTRACT        0x0200  // Allow extract pages
#define LPDF_PERMISSION_ASSEMBLE       0x0400  // Allow document assembly
#define LPDF_PERMISSION_PRINT_HIGH     0x0800  // Allow high-quality printing

// =============================================================================
// Encryption Levels
// =============================================================================

#define LPDF_ENCRYPT_RC4_128           1  // RC4 128-bit
#define LPDF_ENCRYPT_AES_128           2  // AES 128-bit
#define LPDF_ENCRYPT_AES_256           3  // AES 256-bit

#ifdef __cplusplus
}
#endif

#endif  // LPDFKIT_INCLUDE_LPDF_TYPES_H_
