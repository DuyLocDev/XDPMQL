using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyKhoVPP
{
    // In phieu / bao cao; chon "Microsoft Print to PDF" de xuat PDF
    static class Printer
    {
        public static void Print(string title, string[] head, DataTable data, string[] columns, string[] foot)
        {
            var doc = new PrintDocument();
            doc.DefaultPageSettings.Landscape = true;
            doc.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40);
            using (var choose = new PrintDialog { Document = doc, UseEXDialog = true })
                if (choose.ShowDialog() != DialogResult.OK) return;

            var font = new Font("Segoe UI", 9F);
            var bold = new Font("Segoe UI", 9F, FontStyle.Bold);
            var big = new Font("Segoe UI", 15F, FontStyle.Bold);
            var weights = columns.Select(c => c.StartsWith("Ten") ? 3f : c == "STT" ? 0.5f : 1.2f).ToArray();
            int next = 0, footLine = 0;
            doc.BeginPrint += (s, e) => { next = 0; footLine = 0; };
            doc.PrintPage += (s, e) =>
            {
                var g = e.Graphics;
                var area = e.MarginBounds;
                float y = area.Top;
                if (next == 0 && footLine == 0)
                {
                    g.DrawString(title, big, Brushes.Black, area.Left, y);
                    y += 35;
                    foreach (var line in head) { g.DrawString(line, font, Brushes.Black, area.Left, y); y += 20; }
                    y += 8;
                }
                float unit = area.Width / weights.Sum();
                Action<string[], Font> row = (cells, f) =>
                {
                    float x = area.Left, height = 24;
                    for (int i = 0; i < cells.Length; i++)
                        height = Math.Max(height, g.MeasureString(cells[i], f, (int)(weights[i] * unit) - 4).Height + 6);
                    for (int i = 0; i < cells.Length; i++)
                    {
                        float w = weights[i] * unit;
                        g.DrawRectangle(Pens.Black, x, y, w, height);
                        g.DrawString(cells[i], f, Brushes.Black, new RectangleF(x + 2, y + 3, w - 4, height - 3));
                        x += w;
                    }
                    y += height;
                };
                if (next < data.Rows.Count) row(columns.Select(c => Ui.Header(c)).ToArray(), bold);
                while (next < data.Rows.Count && y < area.Bottom - 40)
                {
                    var r = data.Rows[next++];
                    row(columns.Select(c => r[c] is DateTime ? ((DateTime)r[c]).ToString("dd/MM/yyyy")
                        : c == "DonGia" || c.StartsWith("ThanhTien") || c.StartsWith("Tong")
                        ? Convert.ToDecimal(r[c]).ToString("N0") : Convert.ToString(r[c])).ToArray(), font);
                }
                if (next >= data.Rows.Count)
                {
                    y += 8;
                    while (footLine < foot.Length && y < area.Bottom - 20)
                    {
                        g.DrawString(foot[footLine++], font, Brushes.Black, area.Left, y);
                        y += 20;
                    }
                }
                e.HasMorePages = next < data.Rows.Count || footLine < foot.Length;
            };
            using (var preview = new PrintPreviewDialog { Document = doc, Width = 1000, Height = 700 })
                preview.ShowDialog();
        }
    }
}
