// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

#ifndef LPDFKIT_INCLUDE_LPDF_TEXT_H_
#define LPDFKIT_INCLUDE_LPDF_TEXT_H_

#include "lpdf_types.h"

#ifdef __cplusplus
extern "C" {
#endif

// =============================================================================
// Text Extraction and Search
// =============================================================================

/**
 * Load text page for extraction/search
 * @param page Page handle
 * @param textpage_out Output text page handle (caller-owned)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_TextPage_Load(LPDF_PAGE page, LPDF_TEXTPAGE* textpage_out);

/**
 * Close text page
 * @param textpage Text page handle (caller-owned)
 */
void LPDF_TextPage_Close(LPDF_TEXTPAGE textpage);

/**
 * Extract all text from a page
 * @param textpage Text page handle
 * @param buffer Output buffer (caller-allocated)
 * @param buffer_size Buffer size on input, actual text length on output
 * @return LPDF_SUCCESS or error code
 */
int LPDF_TextPage_GetText(LPDF_TEXTPAGE textpage, char* buffer, size_t* buffer_size);

/**
 * Get text at specified character range
 * @param textpage Text page handle
 * @param start_index Start character index (0-based)
 * @param char_count Number of characters
 * @param buffer Output buffer
 * @param buffer_size Buffer size
 * @return LPDF_SUCCESS or error code
 */
int LPDF_TextPage_GetTextRange(LPDF_TEXTPAGE textpage, int start_index, int char_count,
                              char* buffer, size_t* buffer_size);

/**
 * Get character count
 * @param textpage Text page handle
 * @param count_out Output character count
 * @return LPDF_SUCCESS or error code
 */
int LPDF_TextPage_GetCharCount(LPDF_TEXTPAGE textpage, int* count_out);

/**
 * Get character bounding box
 * @param textpage Text page handle
 * @param char_index Character index (0-based)
 * @param rect_out Output bounding rectangle in PDF points (left, top, right, bottom)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_TextPage_GetCharRect(LPDF_TEXTPAGE textpage, int char_index, double* rect_out);

/**
 * Start text search
 * @param textpage Text page handle
 * @param search_text Text to search for (UTF-8)
 * @param case_sensitive Case-sensitive search
 * @param whole_words Match whole words only
 * @param search_out Output search handle (caller-owned)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_TextPage_SearchStart(LPDF_TEXTPAGE textpage, const char* search_text,
                             int case_sensitive, int whole_words, LPDF_SEARCH* search_out);

/**
 * Find next match
 * @param search Search handle
 * @param start_index Starting character index for search
 * @param found_out Output: 1 if found, 0 if not found
 * @param match_start_out Output starting character index of match
 * @param match_count_out Output number of characters in match
 * @return LPDF_SUCCESS or error code
 */
int LPDF_TextPage_SearchFindNext(LPDF_SEARCH search, int start_index,
                                 int* found_out, int* match_start_out, int* match_count_out);

/**
 * Close search handle
 * @param search Search handle (caller-owned)
 */
void LPDF_TextPage_SearchClose(LPDF_SEARCH search);

#ifdef __cplusplus
}
#endif

#endif  // LPDFKIT_INCLUDE_LPDF_TEXT_H_
