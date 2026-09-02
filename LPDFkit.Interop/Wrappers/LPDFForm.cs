// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Text;
using LPDFkit.InteropServices.ErrorHandling;
using LPDFNM = LPDFkit.InteropServices.NativeMethods.NativeMethods;

namespace LPDFkit.InteropServices.Wrappers;

/// <summary>
/// Managed wrapper for PDF form field operations
/// </summary>
public static class LPDFForm
{
    /// <summary>
    /// Gets form field value from a document
    /// </summary>
    /// <param name="document">Target document</param>
    /// <param name="fieldName">Field name (UTF-8)</param>
    /// <returns>Field value</returns>
    public static string GetFieldValue(LPDFDocument document, string fieldName)
    {
        if (document == null) throw new ArgumentNullException(nameof(document));
        if (string.IsNullOrEmpty(fieldName)) throw new ArgumentNullException(nameof(fieldName));

        uint size = 4096; // Start with reasonable buffer size
        StringBuilder sb = new((int)size);

        int result = LPDFNM.LPDF_Form_GetFieldValue(document.Handle.DangerousGetHandle(), fieldName, sb, ref size);
        if (result != 0 && size > sb.Capacity)
        {
            // Buffer too small, retry with larger buffer
            sb = new((int)size);
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Form_GetFieldValue(document.Handle.DangerousGetHandle(), fieldName, sb, ref size), "LPDF_Form_GetFieldValue");
        }
        else
        {
            ErrorMapper.CheckSuccess(result, "LPDF_Form_GetFieldValue");
        }

        return sb.ToString();
    }

    /// <summary>
    /// Sets form field value in a document
    /// </summary>
    /// <param name="document">Target document</param>
    /// <param name="fieldName">Field name (UTF-8)</param>
    /// <param name="value">New field value (UTF-8)</param>
    public static void SetFieldValue(LPDFDocument document, string fieldName, string value)
    {
        if (document == null) throw new ArgumentNullException(nameof(document));
        if (string.IsNullOrEmpty(fieldName)) throw new ArgumentNullException(nameof(fieldName));
        if (value == null) throw new ArgumentNullException(nameof(value));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Form_SetFieldValue(document.Handle.DangerousGetHandle(), fieldName, value), "LPDF_Form_SetFieldValue");
    }

    /// <summary>
    /// Resets all form fields to default values
    /// </summary>
    /// <param name="document">Target document</param>
    public static void ResetFields(LPDFDocument document)
    {
        if (document == null) throw new ArgumentNullException(nameof(document));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Form_ResetFields(document.Handle.DangerousGetHandle()), "LPDF_Form_ResetFields");
    }

    /// <summary>
    /// Exports form data to FDF format
    /// </summary>
    /// <param name="document">Source document</param>
    /// <param name="outputPath">Output FDF file path</param>
    public static void ExportFDF(LPDFDocument document, string outputPath)
    {
        if (document == null) throw new ArgumentNullException(nameof(document));
        if (string.IsNullOrEmpty(outputPath)) throw new ArgumentNullException(nameof(outputPath));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Form_ExportFDF(document.Handle.DangerousGetHandle(), outputPath), "LPDF_Form_ExportFDF");
    }

    /// <summary>
    /// Imports form data from FDF format
    /// </summary>
    /// <param name="document">Target document</param>
    /// <param name="fdfPath">Input FDF file path</param>
    public static void ImportFDF(LPDFDocument document, string fdfPath)
    {
        if (document == null) throw new ArgumentNullException(nameof(document));
        if (string.IsNullOrEmpty(fdfPath)) throw new ArgumentNullException(nameof(fdfPath));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Form_ImportFDF(document.Handle.DangerousGetHandle(), fdfPath), "LPDF_Form_ImportFDF");
    }

    /// <summary>
    /// Gets form field count on a page
    /// </summary>
    /// <param name="page">Target page</param>
    /// <returns>Number of form fields on the page</returns>
    public static int GetFieldCount(LPDFPage page)
    {
        if (page == null) throw new ArgumentNullException(nameof(page));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Form_GetFieldCount(page.Handle.DangerousGetHandle(), out int count), "LPDF_Form_GetFieldCount");
        return count;
    }
}