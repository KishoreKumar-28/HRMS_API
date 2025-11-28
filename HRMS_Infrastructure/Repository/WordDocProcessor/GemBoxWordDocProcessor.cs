using DocumentFormat.OpenXml.Packaging;
using GemBox.Document;
using HRMS_Domain.Utilities.WordDocProcessor;
using Text = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace HRMS_Infrastructure.Repository.WordDocProcessor
{
    public class GemBoxWordDocProcessor
    {
        public GemBoxWordDocProcessor()
        {
        }
        public WordEditResult EditAndConvert(
                byte[] inputDocxBytes,
                Dictionary<string, string>? replacements = null)
        {
            // Use free license for development
            ComponentInfo.SetLicense("FREE-LIMITED");

            // Load DOCX from memory
            DocumentModel document;
            using (var ms = new MemoryStream(inputDocxBytes))
            {
                document = DocumentModel.Load(ms);
            }

            // ---------------------------------------------
            // 1) Simple TEXT replacements
            // ---------------------------------------------
            if (replacements != null)
            {
                foreach (var kv in replacements)
                    document.Content.Replace(kv.Key, kv.Value);
            }

            //// ---------------------------------------------
            //// 2) Replace MERGEFIELDS if present
            //// ---------------------------------------------
            //foreach (var field in document.GetChildElements(true, ElementType.Field))
            //{
            //    if (field is Field fld && fld.FieldType == FieldType.FieldMergeField)
            //    {
            //        var code = fld.Code?.FieldCode ?? "";
            //        var name = code.Replace("MERGEFIELD", "", StringComparison.OrdinalIgnoreCase).Trim();

            //        // Example: replacements might use keys like "CandidateName"
            //        if (replacements != null && replacements.TryGetValue(name, out var value))
            //        {
            //            fld.Result = new Run(document, value);
            //        }
            //    }
            //}

            //// ---------------------------------------------
            //// 3) Insert summary table (optional)
            //// ---------------------------------------------
            //if (replacements != null && replacements.Count > 0)
            //{
            //    var section = document.Sections[0];
            //    var table = new Table(document);

            //    table.Rows.Add(
            //        new TableRow(document,
            //            new TableCell(document, new Paragraph(document, "Field")),
            //            new TableCell(document, new Paragraph(document, "Value"))
            //        )
            //    );

            //    foreach (var kv in replacements)
            //    {
            //        table.Rows.Add(
            //            new TableRow(document,
            //                new TableCell(document, new Paragraph(document, kv.Key)),
            //                new TableCell(document, new Paragraph(document, kv.Value))
            //            )
            //        );
            //    }

            //    section.Blocks.Add(table);
            //}

            //// ---------------------------------------------
            //// 4) Insert image from byte[]
            //// ---------------------------------------------
            //if (imageBytes != null && imageBytes.Length > 0)
            //{
            //    var section = document.Sections[0];

            //    using (var imgStream = new MemoryStream(imageBytes))
            //    {
            //        var picture = new Picture(document, imgStream)
            //        {
            //            Layout = Layout.Inline
            //        };

            //        section.Blocks.Add(new Paragraph(document, picture));
            //    }
            //}

            // ---------------------------------------------
            // 5) Save DOCX to byte[]
            // ---------------------------------------------
            byte[] updatedDocxBytes;
            using (var ms = new MemoryStream())
            {
                document.Save(ms, SaveOptions.DocxDefault);
                updatedDocxBytes = ms.ToArray();
            }

            // ---------------------------------------------
            // 6) Save PDF to byte[]
            // ---------------------------------------------
            byte[] updatedPdfBytes;
            using (var msPdf = new MemoryStream())
            {
                document.Save(msPdf, SaveOptions.PdfDefault);
                updatedPdfBytes = msPdf.ToArray();
            }

            return new WordEditResult
            {
                UpdatedDocx = updatedDocxBytes,
                UpdatedPdf = updatedPdfBytes
            };
        }


        public byte[] ReplaceTextInDocx(
            byte[] docxBytes,
            Dictionary<string, string> replacements)
        {
            using var input = new MemoryStream(docxBytes);
            using var output = new MemoryStream();

            input.CopyTo(output);
            output.Position = 0;

            using (var doc = WordprocessingDocument.Open(output, true))
            {
                var body = doc.MainDocumentPart.Document.Body;

                foreach (var text in body.Descendants<Text>())
                {
                    if (string.IsNullOrEmpty(text.Text))
                        continue;

                    foreach (var kvp in replacements)
                    {
                        if (text.Text.Contains(kvp.Key))
                        {
                            text.Text = text.Text.Replace(kvp.Key, kvp.Value ?? "");
                        }
                    }
                }

                doc.MainDocumentPart.Document.Save();
            }

            return output.ToArray();
        }

       

    }

}