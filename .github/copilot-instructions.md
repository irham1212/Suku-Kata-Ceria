# Instruksi proyek untuk GitHub Copilot

Proyek: **Suku Kata Ceria**, game edukasi + AR untuk anak kelas 1 SD (membaca suku kata). Platform: Android. Engine: Unity 6 LTS (URP), C#.

## Aturan umum
- Baca `docs/SPEC.md` dan `docs/GAME_FLOW.md` sebelum membuat atau mengubah kode.
- Semua teks yang tampil ke anak memakai Bahasa Indonesia. Nama class, method, dan komentar kode boleh berbahasa Inggris.
- Gunakan AR Foundation 6 (`trackablesChanged`), bukan API lama (`trackedImagesChanged`).
- Jangan edit file `.meta`, `ProjectSettings/`, atau `Packages/manifest.json` secara manual kecuali diminta. Jika perlu perubahan di sana, tulis langkahnya di `docs/MANUAL_STEPS.md`.
- Scene dan prefab dibuat lewat **Editor script** (menu `Tools/Suku Kata Ceria/...`), bukan ditulis YAML manual.
- Gunakan namespace `SukuKataCeria` dan satu class per file; nama file sama dengan nama class.
- Hindari library berbayar atau tanpa lisensi jelas. Hanya paket Unity resmi dan aset di folder `Assets/`.
- Kode harus aman untuk anak: tanpa iklan, tanpa pelacakan, tanpa koneksi internet wajib, tanpa pembelian.
- Tulis kode sederhana dan mudah dibaca mahasiswa. Beri komentar singkat pada bagian penting.
- Setelah setiap tahap, buat atau perbarui `docs/PROGRESS.md` (apa yang selesai, apa yang perlu dicek manual di Unity).
- Jangan mengubah isi `Assets/Art/CardImages/` dan `Assets/Resources/cards.csv`.
