# Red Who Jump

Game 3D platformer yang terinspirasi dari *Only Up!*. Pemain mengendalikan Red, melompat dan memanjat benda-benda melayang dari parkiran rusak sampai ke Taman Langit.

Tugas akhir praktikum Grafik Komputer, dibuat dengan Unity dan Blender.

## Cara membuka

1. Install Unity **6000.7.1f1** lewat Unity Hub.
2. Clone atau extract project ini.
3. Di Unity Hub, klik **Add > Add project from disk**, lalu pilih folder project.
4. Buka `Assets/Scenes/Menu`, lalu tekan **Play**.

Saat pertama dibuka, Unity butuh internet dan waktu agak lama untuk membuat folder `Library`.

## Kontrol

| Tombol | Fungsi |
|---|---|
| W A S D | Bergerak (bisa juga di udara) |
| Mouse | Memutar kamera |
| Shift kiri | Lari cepat |
| Space | Lompat |
| Space 2x | Meraih tepi objek dan memanjat |

## Cara main

- Ambil 5 kubus merah. Kubus berikutnya baru muncul setelah yang sebelumnya diambil.
- Musik berganti setiap kubus diambil.
- Kubus terakhir ada di Taman Langit dan membuka Victory Menu.
- Kalau jatuh ke parkiran, naik lagi dari bawah. Kalau keluar dari parkiran, karakter kembali ke posisi awal.

## Isi folder

| Folder di `Assets` | Isi |
|---|---|
| `Animations` | Animator karakter |
| `Audio` | Musik |
| `Input` | Pengaturan tombol |
| `Materials` | Material |
| `Models` | Model 3D (FBX) |
| `Prefabs` | Kubus poin |
| `Scenes` | `Menu` dan `GameScene` |
| `Scripts` | Script C# |
| `UI` | Gambar latar menu |

## Kredit

- Game ini dikembangkan dari project *Red Who Jump* (praktikum Grafik Komputer 2, 2025).
- Model 3D, animasi, dan sebagian script dibuat dengan bantuan AI (Claude).
- Lagu di folder `Audio` adalah milik penciptanya masing-masing dan hanya dipakai untuk keperluan tugas: Pecvndang, Minggit Koe, The End of the World, Cikini, Batang Panjang, dan Glorious Purpose.
