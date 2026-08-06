using System;
using System.Collections.Generic;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

/// <summary>
/// Merges multiple PDF files into one destination file.
/// PdfReaders must stay open until Document.Close() finishes (iTextSharp imports pages by reference).
/// </summary>
public class PdfMerge
{
    public static void MergeFiles(string destinationFile, string[] sourceFiles)
    {
        if (string.IsNullOrEmpty(destinationFile))
            throw new ArgumentException("destinationFile is required.", "destinationFile");
        if (sourceFiles == null || sourceFiles.Length == 0)
            throw new ArgumentException("At least one source PDF is required.", "sourceFiles");

        for (int i = 0; i < sourceFiles.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(sourceFiles[i]))
                throw new FileNotFoundException("Merge source PDF path is null or empty at index " + i + ".");
            if (!File.Exists(sourceFiles[i]))
                throw new FileNotFoundException("Merge source PDF not found: " + sourceFiles[i], sourceFiles[i]);
        }

        string destDir = Path.GetDirectoryName(destinationFile);
        if (!string.IsNullOrEmpty(destDir) && !Directory.Exists(destDir))
            Directory.CreateDirectory(destDir);

        Document document = null;
        FileStream fs = null;
        List<PdfReader> readers = new List<PdfReader>();
        bool mergeSucceeded = false;

        try
        {
            PdfReader firstReader = new PdfReader(sourceFiles[0]);
            readers.Add(firstReader);

            document = new Document(firstReader.GetPageSizeWithRotation(1));
            fs = new FileStream(destinationFile, FileMode.Create, FileAccess.Write, FileShare.None);
            PdfWriter writer = PdfWriter.GetInstance(document, fs);
            document.Open();
            PdfContentByte cb = writer.DirectContent;

            for (int f = 0; f < sourceFiles.Length; f++)
            {
                PdfReader reader;
                if (f == 0)
                {
                    reader = firstReader;
                }
                else
                {
                    reader = new PdfReader(sourceFiles[f]);
                    readers.Add(reader);
                }

                int n = reader.NumberOfPages;
                for (int i = 1; i <= n; i++)
                {
                    document.SetPageSize(reader.GetPageSizeWithRotation(i));
                    document.NewPage();
                    PdfImportedPage page = writer.GetImportedPage(reader, i);
                    int rotation = reader.GetPageRotation(i);
                    if (rotation == 90 || rotation == 270)
                    {
                        cb.AddTemplate(page, 0, -1f, 1f, 0, 0, reader.GetPageSizeWithRotation(i).Height);
                    }
                    else
                    {
                        cb.AddTemplate(page, 1f, 0, 0, 1f, 0, 0);
                    }
                }
            }

            // Readers must still be open here — Close writes imported page streams.
            document.Close();
            document = null;
            mergeSucceeded = true;
        }
        catch
        {
            try
            {
                if (document != null)
                    document.Close();
            }
            catch { }

            try
            {
                if (fs != null)
                {
                    fs.Dispose();
                    fs = null;
                }
            }
            catch { }

            try
            {
                if (File.Exists(destinationFile))
                    File.Delete(destinationFile);
            }
            catch { }

            throw;
        }
        finally
        {
            for (int r = 0; r < readers.Count; r++)
            {
                try
                {
                    readers[r].Close();
                }
                catch { }
            }

            if (mergeSucceeded && fs != null)
            {
                try { fs.Dispose(); }
                catch { }
            }
        }
    }

    public int CountPageNo(string strFileName)
    {
        PdfReader reader = new PdfReader(strFileName);
        try
        {
            return reader.NumberOfPages;
        }
        finally
        {
            reader.Close();
        }
    }
}
