// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

#ifndef LPDFKIT_INCLUDE_LPDF_PAGE_H_
#define LPDFKIT_INCLUDE_LPDF_PAGE_H_

#include "lpdf_types.h"

#ifdef __cplusplus
extern "C" {
#endif

// =============================================================================
// Page Operations
// =============================================================================

/**
 * Close a page and release resources
 * @param page Page handle (caller-owned)
 * Threading: Single-threaded per document handle
 */
void LPDF_Page_Close(LPDF_PAGE page);

/**
 * Get page dimensions in points (72 DPI)
 * @param page Page handle
 * @param width_out Output width in points
 * @param height_out Output height in points
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Page_GetSize(LPDF_PAGE page, double* width_out, double* height_out);

/**
 * Get page rotation (0, 90, 180, 270)
 * @param page Page handle
 * @param rotation_out Output rotation angle
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Page_GetRotation(LPDF_PAGE page, int* rotation_out);

/**
 * Set page rotation
 * @param page Page handle
 * @param rotation Rotation angle (0, 90, 180, 270)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Page_SetRotation(LPDF_PAGE page, int rotation);

#ifdef __cplusplus
}
#endif

#endif  // LPDFKIT_INCLUDE_LPDF_PAGE_H_
