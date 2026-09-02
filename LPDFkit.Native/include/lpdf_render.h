// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

#ifndef LPDFKIT_INCLUDE_LPDF_RENDER_H_
#define LPDFKIT_INCLUDE_LPDF_RENDER_H_

#include "lpdf_types.h"

#ifdef __cplusplus
extern "C" {
#endif

// =============================================================================
// Rendering Operations
// =============================================================================

/**
 * Create a renderer for a page
 * @param page Page handle
 * @param renderer_out Output renderer handle (caller-owned)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Renderer_Create(LPDF_PAGE page, LPDF_RENDERER* renderer_out);

/**
 * Destroy a renderer
 * @param renderer Renderer handle (caller-owned)
 */
void LPDF_Renderer_Destroy(LPDF_RENDERER renderer);

/**
 * Render a page to a bitmap
 * @param renderer Renderer handle
 * @param bitmap_out Output bitmap handle (platform-specific)
 * @param dpi Resolution in dots per inch
 * @param flags Render flags (LPDF_RENDER_ANNOTATIONS, LPDF_RENDER_FORM_FIELDS, etc.)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Renderer_RenderToBitmap(LPDF_RENDERER renderer, LPDF_BITMAP* bitmap_out, double dpi, uint32_t flags);

/**
 * Render a page region to a bitmap (for tile rendering)
 * @param renderer Renderer handle
 * @param bitmap_out Output bitmap handle
 * @param dpi Resolution in dots per inch
 * @param x Start X coordinate in PDF points
 * @param y Start Y coordinate in PDF points
 * @param width Region width in PDF points
 * @param height Region height in PDF points
 * @param flags Render flags
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Renderer_RenderRegionToBitmap(LPDF_RENDERER renderer, LPDF_BITMAP* bitmap_out, double dpi,
                                      double x, double y, double width, double height, uint32_t flags);

/**
 * Destroy a bitmap handle
 * @param bitmap Bitmap handle to destroy
 */
void LPDF_Bitmap_Destroy(LPDF_BITMAP bitmap);

/**
 * Get bitmap pixel data
 * @param bitmap Bitmap handle
 * @param data_out Output pixel data pointer (BGRA format)
 * @param width_out Output width in pixels
 * @param height_out Output height in pixels
 * @param stride_out Output row stride in bytes
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Bitmap_GetData(LPDF_BITMAP bitmap, uint8_t** data_out, int* width_out, int* height_out, int* stride_out);

#ifdef __cplusplus
}
#endif

#endif  // LPDFKIT_INCLUDE_LPDF_RENDER_H_
