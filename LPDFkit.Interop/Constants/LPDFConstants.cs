// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

namespace LPDFkit.InteropServices.Constants;

/// <summary>
/// LPDF error codes
/// </summary>
public static class LPDFErrorCodes
{
    public const int LPDF_SUCCESS = 0;
    public const int LPDF_ERROR_INVALID_ARGUMENT = 1;
    public const int LPDF_ERROR_INVALID_HANDLE = 2;
    public const int LPDF_ERROR_FILE_NOT_FOUND = 3;
    public const int LPDF_ERROR_FILE_ACCESS = 4;
    public const int LPDF_ERROR_PASSWORD_REQUIRED = 5;
    public const int LPDF_ERROR_INVALID_PASSWORD = 6;
    public const int LPDF_ERROR_OUT_OF_MEMORY = 7;
    public const int LPDF_ERROR_CORRUPTED = 8;
    public const int LPDF_ERROR_NOT_SUPPORTED = 9;
    public const int LPDF_ERROR_INTERNAL = 10;
    public const int LPDF_ERROR_RENDER = 11;
    public const int LPDF_ERROR_SECURITY = 12;
    public const int LPDF_ERROR_SAVE = 13;
    public const int LPDF_ERROR_ENCRYPTION = 14;
    public const int LPDF_ERROR_VERSION = 15;
    public const int LPDF_ERROR_RANGE = 16;
    public const int LPDF_ERROR_STATE = 17;
    public const int LPDF_ERROR_UNKNOWN = 18;
}

/// <summary>
/// Metadata keys for document properties
/// </summary>
public static class LPDFMetadataKeys
{
    public const int LPDF_META_TITLE = 0;
    public const int LPDF_META_AUTHOR = 1;
    public const int LPDF_META_SUBJECT = 2;
    public const int LPDF_META_KEYWORDS = 3;
    public const int LPDF_META_CREATOR = 4;
    public const int LPDF_META_PRODUCER = 5;
}

/// <summary>
/// Save flags for document operations
/// </summary>
public static class LPDFSaveFlags
{
    public const uint LPDF_SAVE_NONE = 0;
    public const uint LPDF_SAVE_NO_INCREMENTAL = 1 << 0;
    public const uint LPDF_SAVE_REMOVE_SECURITY = 1 << 1;
    public const uint LPDF_SAVE_REMOVE_FORM_FIELDS = 1 << 2;
    public const uint LPDF_SAVE_REMOVE_ANNOTATIONS = 1 << 3;
    public const uint LPDF_SAVE_REMOVE_BOOKMARKS = 1 << 4;
    public const uint LPDF_SAVE_COMPRESS_IMAGES = 1 << 5;
    public const uint LPDF_SAVE_LINEARIZED = 1 << 6;
    public const uint LPDF_SAVE_NO_PROGRESSIVE = 1 << 7;
}

/// <summary>
/// Render flags for rendering operations
/// </summary>
public static class LPDFRenderFlags
{
    public const uint LPDF_RENDER_NONE = 0;
    public const uint LPDF_RENDER_ANNOTATIONS = 1 << 0;
    public const uint LPDF_RENDER_FORM_FIELDS = 1 << 1;
    public const uint LPDF_RENDER_FORCE_HALFTONE = 1 << 2;
    public const uint LPDF_RENDER_NO_SMOOTH_IMAGE = 1 << 3;
    public const uint LPDF_RENDER_NO_SMOOTH_TEXT = 1 << 4;
    public const uint LPDF_RENDER_NO_SMOOTH_PATH = 1 << 5;
    public const uint LPDF_RENDER_REVERSE_BYTE_ORDER = 1 << 6;
    public const uint LPDF_RENDER_GRAYSCALE = 1 << 7;
    public const uint LPDF_RENDER_LIMIT_IMAGE_CACHE = 1 << 8;
}

/// <summary>
/// Annotation types
/// </summary>
public static class LPDFAnnotationTypes
{
    public const int LPDF_ANNOT_UNKNOWN = 0;
    public const int LPDF_ANNOT_HIGHLIGHT = 1;
    public const int LPDF_ANNOT_UNDERLINE = 2;
    public const int LPDF_ANNOT_STRIKEOUT = 3;
    public const int LPDF_ANNOT_SQUIGGLY = 4;
    public const int LPDF_ANNOT_TEXT = 5;
    public const int LPDF_ANNOT_INK = 6;
    public const int LPDF_ANNOT_LINK = 7;
    public const int LPDF_ANNOT_POPUP = 8;
    public const int LPDF_ANNOT_WIDGET = 9;
    public const int LPDF_ANNOT_FILEATTACHMENT = 10;
    public const int LPDF_ANNOT_STAMP = 11;
    public const int LPDF_ANNOT_CARET = 12;
    public const int LPDF_ANNOT_SOUND = 13;
    public const int LPDF_ANNOT_MOVIE = 14;
}

/// <summary>
/// Color types for annotation operations
/// </summary>
public static class LPDFColorTypes
{
    public const int LPDF_COLOR_STROKE = 0;
    public const int LPDF_COLOR_FILL = 1;
}

/// <summary>
/// Document permission flags
/// </summary>
public static class LPDFPermissionFlags
{
    public const uint LPDF_PERMISSION_PRINT = 1 << 2;
    public const uint LPDF_PERMISSION_MODIFY = 1 << 3;
    public const uint LPDF_PERMISSION_COPY_EXTRACT = 1 << 4;
    public const uint LPDF_PERMISSION_ANNOTATE = 1 << 5;
    public const uint LPDF_PERMISSION_FILL_FORMS = 1 << 8;
    public const uint LPDF_PERMISSION_EXTRACT = 1 << 9;
    public const uint LPDF_PERMISSION_ASSEMBLE = 1 << 11;
    public const uint LPDF_PERMISSION_PRINT_HIGH = 1 << 12;
}

/// <summary>
/// Encryption levels
/// </summary>
public static class LPDFEncryptionLevels
{
    public const int LPDF_ENCRYPTION_NONE = 0;
    public const int LPDF_ENCRYPTION_RC4_40 = 1;
    public const int LPDF_ENCRYPTION_RC4_128 = 2;
    public const int LPDF_ENCRYPTION_AES_128 = 3;
    public const int LPDF_ENCRYPTION_AES_256 = 4;
}

/// <summary>
/// Library options
/// </summary>
public static class LPDFLibraryOptions
{
    public const int LPDF_OPTION_MAX_IMAGE_CACHE_SIZE = 1;
    public const int LPDF_OPTION_RENDER_LIMIT = 2;
    public const int LPDF_OPTION_TEMP_PATH = 3;
    public const int LPDF_OPTION_JS_ACTIONCallback = 4;
    public const int LPDF_OPTION_FPDF_PLUGIN_FLAGS = 5;
}