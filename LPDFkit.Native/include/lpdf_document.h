// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

#ifndef LPDFKIT_INCLUDE_LPDF_DOCUMENT_H_
#define LPDFKIT_INCLUDE_LPDF_DOCUMENT_H_

#include "lpdf_types.h"

#ifdef __cplusplus
extern "C" {
#endif

// =============================================================================
// Document Operations
// =============================================================================

/**
 * Open a PDF document from file path
 * @param path File path (UTF-8 on Windows, UTF-8 on Unix)
 * @param password Optional password (NULL for no password)
 * @param doc_out Output document handle (caller-owned)
 * @return LPDF_SUCCESS or error code
 * Threading: Single-threaded per document handle
 */
int LPDF_Document_Open(const char* path, const char* password, LPDF_DOCUMENT* doc_out);

/**
 * Open a PDF document from memory buffer
 * @param data Buffer containing PDF data
 * @param size Buffer size in bytes
 * @param password Optional password (NULL for no password)
 * @param doc_out Output document handle (caller-owned)
 * @return LPDF_SUCCESS or error code
 * Threading: Single-threaded per document handle
 */
int LPDF_Document_OpenMemory(const uint8_t* data, size_t size, const char* password, LPDF_DOCUMENT* doc_out);

/**
 * Close a document and release all resources
 * @param doc Document handle (caller-owned, must be valid)
 * Threading: Single-threaded per document handle
 */
void LPDF_Document_Close(LPDF_DOCUMENT doc);

/**
 * Save document to file (incremental save by default)
 * @param doc Document handle
 * @param path Output file path
 * @param flags Save flags (LPDF_SAVE_INCREMENTAL, LPDF_SAVE_FULL, etc.)
 * @return LPDF_SUCCESS or error code
 * Threading: Single-threaded per document handle
 */
int LPDF_Document_Save(LPDF_DOCUMENT doc, const char* path, uint32_t flags);

/**
 * Get document metadata
 * @param doc Document handle
 * @param key Metadata key (e.g., "Title", "Author", "Subject", "Keywords", "Creator", "Producer")
 * @param buffer Output buffer
 * @param buffer_size Buffer size on input, actual string length on output
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_GetMetadata(LPDF_DOCUMENT doc, const char* key, char* buffer, size_t* buffer_size);

/**
 * Set document metadata
 * @param doc Document handle
 * @param key Metadata key
 * @param value Metadata value
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_SetMetadata(LPDF_DOCUMENT doc, const char* key, const char* value);

/**
 * Get page count
 * @param doc Document handle
 * @param count_out Output page count
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_GetPageCount(LPDF_DOCUMENT doc, int* count_out);

/**
 * Load a page by index (0-based)
 * @param doc Document handle
 * @param page_index Page index (0 to page_count-1)
 * @param page_out Output page handle (caller-owned, must be closed)
 * @return LPDF_SUCCESS or error code
 * Threading: Single-threaded per document handle
 */
int LPDF_Document_LoadPage(LPDF_DOCUMENT doc, int page_index, LPDF_PAGE* page_out);

/**
 * Insert a blank page at specified index
 * @param doc Document handle
 * @param page_index Insertion index (0 to page_count)
 * @param width Page width in points
 * @param height Page height in points
 * @param page_out Output new page handle (caller-owned)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_InsertBlankPage(LPDF_DOCUMENT doc, int page_index, double width, double height, LPDF_PAGE* page_out);

/**
 * Delete a page
 * @param doc Document handle
 * @param page_index Page index to delete (0 to page_count-1)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_DeletePage(LPDF_DOCUMENT doc, int page_index);

/**
 * Rotate a page by specified degrees
 * @param doc Document handle
 * @param page_index Page index
 * @param rotation_degrees Rotation amount (90, 180, 270, -90, -180, -270)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_RotatePage(LPDF_DOCUMENT doc, int page_index, int rotation_degrees);

// =============================================================================
// Document Modification Operations
// =============================================================================

/**
 * Merge multiple PDF documents into current document
 * @param target_doc Target document handle
 * @param source_paths Array of source file paths
 * @param source_count Number of source files
 * @param password_callback Optional callback for password-protected files
 * @param callback_user_data User data for callback
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_Merge(LPDF_DOCUMENT target_doc, const char** source_paths, int source_count,
                       LPDF_PasswordCallback password_callback, void* callback_user_data);

/**
 * Split document and save specified page ranges to separate files
 * @param source_doc Source document handle
 * @param ranges Array of page ranges (e.g., "1-5,8,10-12")
 * @param range_count Number of ranges
 * @param output_pattern Output file pattern (e.g., "output_%d.pdf")
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_Split(LPDF_DOCUMENT source_doc, const char** ranges, int range_count,
                        const char* output_pattern);

/**
 * Extract pages to a new document
 * @param source_doc Source document handle
 * @param page_indices Array of page indices to extract
 * @param page_count Number of pages
 * @param output_path Output file path
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_ExtractPages(LPDF_DOCUMENT source_doc, const int* page_indices, int page_count,
                               const char* output_path);

// =============================================================================
// Security and Encryption
// =============================================================================

/**
 * Set document encryption (password and permissions)
 * @param doc Document handle
 * @param user_password User password (empty string for no user password)
 * @param owner_password Owner password (required for permissions)
 * @param encryption_level Encryption level (LPDF_ENCRYPT_RC4_128, LPDF_ENCRYPT_AES_128, LPDF_ENCRYPT_AES_256)
 * @param permissions Permission flags
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_SetEncryption(LPDF_DOCUMENT doc, const char* user_password,
                               const char* owner_password, int encryption_level, uint32_t permissions);

/**
 * Remove document encryption
 * @param doc Document handle
 * @param password Current owner password
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_RemoveEncryption(LPDF_DOCUMENT doc, const char* password);

/**
 * Check if document is encrypted
 * @param doc Document handle
 * @param is_encrypted_out Output: 1 if encrypted, 0 if not
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Document_IsEncrypted(LPDF_DOCUMENT doc, int* is_encrypted_out);

#ifdef __cplusplus
}
#endif

#endif  // LPDFKIT_INCLUDE_LPDF_DOCUMENT_H_
