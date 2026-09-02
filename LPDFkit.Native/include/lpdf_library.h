// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

#ifndef LPDFKIT_INCLUDE_LPDF_LIBRARY_H_
#define LPDFKIT_INCLUDE_LPDF_LIBRARY_H_

#include "lpdf_types.h"

#ifdef __cplusplus
extern "C" {
#endif

// =============================================================================
// Library Lifecycle
// =============================================================================

/**
 * Initialize the LPDF library (process-level, call once)
 * Thread-safe: Must be called before any other LPDF functions
 */
int LPDF_InitializeLibrary(void);

/**
 * Cleanup the LPDF library (process-level)
 * Thread-safe: Must be called after all document handles are closed
 */
void LPDF_DestroyLibrary(void);

/**
 * Get the last error message for the current thread
 * Returns: Static string buffer (do not free, thread-local)
 */
const char* LPDF_GetLastError(void);

/**
 * Set global library options
 * @param key Option name (e.g., "max_memory_mb", "enable_ocr")
 * @param value Option value
 */
int LPDF_SetLibraryOption(const char* key, const char* value);

#ifdef __cplusplus
}
#endif

#endif  // LPDFKIT_INCLUDE_LPDF_LIBRARY_H_
