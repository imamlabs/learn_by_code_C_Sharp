# C# W3Schools Pack — Batch 1 + Batch 2

Folder:
- `batch1/` — dasar (Home/Intro sampai Arrays) dengan komentar detail baris-demi-baris.
- `batch2/` — Methods & OOP (Methods sampai Exceptions) dengan komentar detail.

## Jalankan lokal
Pilih salah satu file, salin ke `Program.cs` proyek console (.NET 8), lalu `dotnet run`.

## CI: GitHub Actions
Workflow membangun **semua file .cs** satu per satu sebagai aplikasi console menggunakan .NET 8,
menaruh keluaran di `./build`, lalu **smoke-test** tiap assembly (`dotnet <file>.dll`) 3 detik.
