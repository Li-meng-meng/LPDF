// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

#ifndef LPDFKIT_INCLUDE_LPDF_RESOURCES_H_
#define LPDFKIT_INCLUDE_LPDF_RESOURCES_H_

#include "lpdf_types.h"

#ifdef __cplusplus
extern "C" {
#endif

// =============================================================================
// Annotation Operations
// =============================================================================

/**
 * Get annotation count on a page
 * @param page Page handle
 * @param count_out Output annotation count
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_GetCount(LPDF_PAGE page, int* count_out);

/**
 * Load annotation by index
 * @param page Page handle
 * @param annot_index Annotation index (0-based)
 * @param annot_out Output annotation handle (caller-owned)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_LoadByIndex(LPDF_PAGE page, int annot_index, LPDF_ANNOTATION* annot_out);

/**
 * Close annotation handle
 * @param annot Annotation handle (caller-owned)
 */
void LPDF_Annot_Close(LPDF_ANNOTATION annot);

/**
 * Get annotation type
 * @param annot Annotation handle
 * @param type_out Output annotation type (LPDF_ANNOT_HIGHLIGHT, LPDF_ANNOT_UNDERLINE, etc.)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_GetType(LPDF_ANNOTATION annot, int* type_out);

/**
 * Get annotation bounding rectangle
 * @param annot Annotation handle
 * @param rect_out Output bounding rectangle in PDF points (left, top, right, bottom)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_GetRect(LPDF_ANNOTATION annot, double* rect_out);

/**
 * Set annotation bounding rectangle
 * @param annot Annotation handle
 * @param rect New bounding rectangle (left, top, right, bottom)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_SetRect(LPDF_ANNOTATION annot, const double* rect);

/**
 * Get annotation color
 * @param annot Annotation handle
 * @param color_type Color type (LPDF_COLOR_STROKE, LPDF_COLOR_FILL)
 * @param color_out Output color (RGBA: red, green, blue, alpha, each 0-255)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_GetColor(LPDF_ANNOTATION annot, int color_type, uint8_t* color_out);

/**
 * Set annotation color
 * @param annot Annotation handle
 * @param color_type Color type (LPDF_COLOR_STROKE, LPDF_COLOR_FILL)
 * @param color Color to set (RGBA: red, green, blue, alpha, each 0-255)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_SetColor(LPDF_ANNOTATION annot, int color_type, const uint8_t* color);

/**
 * Get annotation content (note text)
 * @param annot Annotation handle
 * @param buffer Output buffer
 * @param buffer_size Buffer size on input, actual text length on output
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_GetContent(LPDF_ANNOTATION annot, char* buffer, size_t* buffer_size);

/**
 * Set annotation content
 * @param annot Annotation handle
 * @param content New content text (UTF-8)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_SetContent(LPDF_ANNOTATION annot, const char* content);

/**
 * Get annotation author/creator
 * @param annot Annotation handle
 * @param buffer Output buffer
 * @param buffer_size Buffer size
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_GetAuthor(LPDF_ANNOTATION annot, char* buffer, size_t* buffer_size);

/**
 * Set annotation author
 * @param annot Annotation handle
 * @param author Author name (UTF-8)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_SetAuthor(LPDF_ANNOTATION annot, const char* author);

/**
 * Delete annotation
 * @param page Page handle
 * @param annot Annotation handle to delete
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_Delete(LPDF_PAGE page, LPDF_ANNOTATION annot);

/**
 * Create highlight annotation
 * @param page Page handle
 * @param rects Array of bounding rectangles (quadpoints)
 * @param rect_count Number of rectangles
 * @param color Color (RGBA)
 * @param annot_out Output new annotation handle (caller-owned)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_CreateHighlight(LPDF_PAGE page, const double* rects, int rect_count,
                              const uint8_t* color, LPDF_ANNOTATION* annot_out);

/**
 * Create underline annotation
 * @param page Page handle
 * @param rects Array of bounding rectangles
 * @param rect_count Number of rectangles
 * @param color Color (RGBA)
 * @param annot_out Output new annotation handle (caller-owned)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_CreateUnderline(LPDF_PAGE page, const double* rects, int rect_count,
                              const uint8_t* color, LPDF_ANNOTATION* annot_out);

/**
 * Create text annotation (sticky note)
 * @param page Page handle
 * @param rect Bounding rectangle
 * @param content Note text (UTF-8)
 * @param author Author name (UTF-8)
 * @param color Color (RGBA)
 * @param annot_out Output new annotation handle (caller-owned)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_CreateText(LPDF_PAGE page, const double* rect, const char* content,
                         const char* author, const uint8_t* color, LPDF_ANNOTATION* annot_out);

/**
 * Create ink annotation (freehand drawing)
 * @param page Page handle
 * @param points Array of point coordinates (x0,y0,x1,y1,...)
 * @param point_count Number of points
 * @param color Color (RGBA)
 * @param line_width Line width in points
 * @param annot_out Output new annotation handle (caller-owned)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Annot_CreateInk(LPDF_PAGE page, const double* points, int point_count,
                        const uint8_t* color, double line_width, LPDF_ANNOTATION* annot_out);

// =============================================================================
// Form Field Operations
// =============================================================================

/**
 * Get form field count on a page
 * @param page Page handle
 * @param count_out Output field count
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Form_GetFieldCount(LPDF_PAGE page, int* count_out);

/**
 * Get form field value
 * @param doc Document handle
 * @param field_name Field name (UTF-8)
 * @param buffer Output buffer
 * @param buffer_size Buffer size on input, actual value length on output
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Form_GetFieldValue(LPDF_DOCUMENT doc, const char* field_name,
                            char* buffer, size_t* buffer_size);

/**
 * Set form field value
 * @param doc Document handle
 * @param field_name Field name (UTF-8)
 * @param value New field value (UTF-8)
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Form_SetFieldValue(LPDF_DOCUMENT doc, const char* field_name, const char* value);

/**
 * Reset all form fields to default values
 * @param doc Document handle
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Form_ResetFields(LPDF_DOCUMENT doc);

/**
 * Export form data to FDF format
 * @param doc Document handle
 * @param output_path Output FDF file path
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Form_ExportFDF(LPDF_DOCUMENT doc, const char* output_path);

/**
 * Import form data from FDF format
 * @param doc Document handle
 * @param fdf_path Input FDF file path
 * @return LPDF_SUCCESS or error code
 */
int LPDF_Form_ImportFDF(LPDF_DOCUMENT doc, const char* fdf_path);

#ifdef __cplusplus
}
#endif

#endif  // LPDFKIT_INCLUDE_LPDF_RESOURCES_H_
