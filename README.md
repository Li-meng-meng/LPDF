# LPDF

**Fast, private, and easy PDF editing for Windows.**

LPDF is a native Windows PDF editor being built for distribution through the Microsoft Store. It is designed around local-first privacy, fast rendering, and a clean, modern interface — so you can read, annotate, fill, sign, and manage PDF documents without sending your files anywhere.

> Status: Early stage. Architecture and product planning are in progress; there are no stable builds yet.

## Why LPDF

- **Local-first and private** — documents are processed on your device by default. No account or cloud upload is required for core features.
- **Fast and lightweight** — built as a native Windows application on a self-maintained PDF engine core (LPDFkit), designed to stay smooth even with large documents.
- **Free where it matters** — core reading, annotation, form filling, and document management are planned to be free, with advanced capabilities available as a one-time purchase.
- **Modern and clean** — modular architecture with a dedicated UI component kit and a strict MVVM application layer.

## Planned Features

### Reading & Browsing

- Continuous, single-page, and double-page scrolling
- Zoom (50%–800%), fit-to-page, and fit-to-width
- Page rotation, outline (bookmark) navigation, and thumbnails
- Full-text search with hit highlighting
- Reading mode and dark mode

### Annotations

- Highlight, underline, strikeout, and squiggly
- Sticky notes, text boxes, and callouts
- Freehand ink
- Stamps and attachments (planned)

### Forms & Signatures

- Fill, save, and clear PDF forms (text, checkboxes, radio buttons, dropdowns, dates)
- Handwritten, typed, and image signatures

### Document Management

- Insert, delete, rotate, extract, and reorder pages
- Merge and split PDFs
- Export pages as images
- Print through the system print dialog

### Security

- Open-password and permission protection (planned)

## Roadmap

| Version | Highlights |
| --- | --- |
| V1.0 | Reading, search, text selection, annotations, forms, signatures, page management, merge/split, image export, print |
| V1.1 | Text editing, measurement annotations |
| V1.2 | Image editing, PDF ↔ Word/Excel/PPT conversion, batch export |
| V2.0 | OCR (searchable PDFs), digital signatures, batch processing |

## Technology

- Windows 10/11, x64 (ARM64 planned)
- .NET 8 / WPF
- LPDFkit — self-maintained PDF engine core
- MSIX packaging for Microsoft Store distribution
- Strict MVVM architecture with modular libraries (UI kit, engine core, conversion, OCR)

## Repository

This repository currently contains the early-stage project description. Source code and detailed documentation will be added as development progresses.

## License

© 2026 LPDF. All rights reserved.

Third-party components used by LPDF are listed in [NOTICE](NOTICE).
