Imports System.Drawing

' =====================================================================
'  WarnaUser.vb
'  Token warna TAMBAHAN khusus menu Kelola User (diterjemahkan dari
'  prototipe web). Melengkapi, bukan menggantikan, Module Warna di
'  KontrolModern.vb. Untuk token yang sudah ada di Warna, PAKAI Warna:
'     Warna.Aksen / AksenHover / AksenTekan / AksenLembut
'     Warna.GarisHalus / BorderInput / TeksUtama / TeksSekunder / TeksNonaktif
'     Warna.Sukses / Galat / HoverNetral / TekanNetral
'
'  Aturan kontras (sudah dihitung, target >= 4,5:1 untuk teks kecil):
'     JANGAN pakai #8C91A0 untuk teks  -> pakai Warna.TeksSekunder
'     JANGAN pakai #10B981 untuk teks  -> pakai AktifTeks / Warna.Sukses
'  (#10B981 hanya boleh untuk titik dekoratif / toast, bukan teks.)
' =====================================================================
Friend Module WarnaUser

#Region "Halaman & tabel"
    Friend ReadOnly LatarHalaman As Color = Color.FromArgb(245, 247, 250)   ' #F5F7FA
    Friend ReadOnly PemisahBaris As Color = Color.FromArgb(240, 242, 246)   ' #F0F2F6
    Friend ReadOnly HoverBaris As Color = Color.FromArgb(249, 248, 255)     ' #F5F3FF @60% di atas putih
    Friend ReadOnly LatarBarisNonaktif As Color = Color.FromArgb(248, 250, 252) ' #F8FAFC
    Friend ReadOnly TeksIsi As Color = Color.FromArgb(70, 75, 90)           ' #464B5A (isi tabel)
    Friend ReadOnly OverlayModal As Color = Color.FromArgb(128, 15, 23, 42) ' #0F172A alpha 50%
#End Region

#Region "Badge role"
    Friend ReadOnly AdminLatar As Color = Color.FromArgb(237, 233, 254)     ' #EDE9FE
    Friend ReadOnly AdminTeks As Color = Color.FromArgb(108, 60, 233)       ' #6C3CE9
    Friend ReadOnly KasirLatar As Color = Color.FromArgb(224, 242, 254)     ' #E0F2FE (sky-100)
    Friend ReadOnly KasirTeks As Color = Color.FromArgb(3, 105, 161)        ' #0369A1 (sky-700)
#End Region

#Region "Badge status & penanda"
    Friend ReadOnly AktifLatar As Color = Color.FromArgb(209, 250, 229)     ' #D1FAE5
    Friend ReadOnly AktifTeks As Color = Color.FromArgb(4, 120, 87)         ' #047857 (4,8:1 di atas AktifLatar)
    Friend ReadOnly NonaktifLatar As Color = Color.FromArgb(241, 243, 247)  ' #F1F3F7
    Friend ReadOnly NonaktifTeks As Color = Color.FromArgb(100, 105, 120)   ' #646978
    Friend ReadOnly AkunAndaLatar As Color = Color.FromArgb(254, 243, 199)  ' #FEF3C7
    Friend ReadOnly AkunAndaTeks As Color = Color.FromArgb(146, 64, 14)     ' #92400E
#End Region

#Region "Kartu KPI (titik & border hover)"
    Friend ReadOnly KpiTitikTotal As Color = Color.FromArgb(108, 60, 233)   ' #6C3CE9
    Friend ReadOnly KpiTitikAdmin As Color = Color.FromArgb(139, 92, 246)   ' #8B5CF6
    Friend ReadOnly KpiTitikKasir As Color = Color.FromArgb(59, 130, 246)   ' #3B82F6
    Friend ReadOnly KpiTitikAktif As Color = Color.FromArgb(16, 185, 129)   ' #10B981 (dekoratif saja)

    Friend ReadOnly KpiHoverTotal As Color = Color.FromArgb(196, 181, 253)  ' #C4B5FD
    Friend ReadOnly KpiHoverAdmin As Color = Color.FromArgb(216, 180, 254)  ' #D8B4FE (purple-300)
    Friend ReadOnly KpiHoverKasir As Color = Color.FromArgb(125, 211, 252)  ' #7DD3FC (sky-300)
    Friend ReadOnly KpiHoverAktif As Color = Color.FromArgb(110, 231, 183)  ' #6EE7B7 (emerald-300)
#End Region

#Region "Tombol aksi baris"
    ' "Ubah": lembut ungu
    Friend ReadOnly UbahLatar As Color = Color.FromArgb(245, 243, 255)      ' #F5F3FF
    Friend ReadOnly UbahHover As Color = Color.FromArgb(237, 233, 254)      ' #EDE9FE
    Friend ReadOnly UbahTepi As Color = Color.FromArgb(233, 213, 255)       ' #E9D5FF (purple-200)
    Friend ReadOnly UbahTeks As Color = Color.FromArgb(108, 60, 233)        ' #6C3CE9

    ' "Nonaktifkan": sekunder putih, hover merah lembut
    Friend ReadOnly NonaktifkanHoverLatar As Color = Color.FromArgb(254, 236, 236) ' #FEE2E2 @60%
    Friend ReadOnly NonaktifkanHoverTepi As Color = Color.FromArgb(254, 205, 211)  ' #FECDD3 (rose-200)

    ' "Aktifkan": hijau lembut tebal
    Friend ReadOnly AktifkanLatar As Color = Color.FromArgb(232, 253, 242)  ' #D1FAE5 @50%
    Friend ReadOnly AktifkanHover As Color = Color.FromArgb(209, 250, 229)  ' #D1FAE5
    Friend ReadOnly AktifkanTepi As Color = Color.FromArgb(167, 243, 208)   ' #A7F3D0 (emerald-200)

    ' Tombol dinonaktifkan (akun sendiri)
    Friend ReadOnly TombolMatiLatar As Color = Color.FromArgb(248, 250, 252) ' #F8FAFC
    Friend ReadOnly TombolMatiTepi As Color = Color.FromArgb(226, 232, 240)  ' #E2E8F0
#End Region

#Region "Bahaya & sukses (dialog konfirmasi)"
    Friend ReadOnly BahayaLatar As Color = Color.FromArgb(254, 226, 226)    ' #FEE2E2 (lingkaran ikon)
    Friend ReadOnly Bahaya As Color = Color.FromArgb(220, 38, 38)           ' #DC2626 (tombol; putih di atasnya 4,8:1)
    Friend ReadOnly BahayaHover As Color = Color.FromArgb(185, 28, 28)      ' #B91C1C
    Friend ReadOnly SuksesLatar As Color = Color.FromArgb(209, 250, 229)    ' #D1FAE5 (lingkaran ikon)
    Friend ReadOnly SuksesTombol As Color = Color.FromArgb(21, 128, 61)     ' #15803D (= Warna.Sukses)
    Friend ReadOnly SuksesTombolHover As Color = Color.FromArgb(22, 101, 52) ' #166534
#End Region

#Region "Kotak hint role & kartu panduan"
    Friend ReadOnly HintKasirLatar As Color = Color.FromArgb(240, 249, 255) ' #F0F9FF
    Friend ReadOnly HintKasirTepi As Color = Color.FromArgb(186, 230, 253)  ' #BAE6FD
    Friend ReadOnly HintKasirTeks As Color = Color.FromArgb(12, 74, 110)    ' #0C4A6E

    Friend ReadOnly HintAdminLatar As Color = Color.FromArgb(245, 243, 255) ' #F5F3FF
    Friend ReadOnly HintAdminTepi As Color = Color.FromArgb(221, 214, 254)  ' #DDD6FE
    ' Teks isi hint admin = Warna.TeksUtama; label tebal = AdminTeks
#End Region

#Region "Toast"
    Friend ReadOnly ToastLatar As Color = Color.FromArgb(15, 23, 42)        ' #0F172A
    Friend ReadOnly ToastTeks As Color = Color.White
    Friend ReadOnly ToastTepi As Color = Color.FromArgb(51, 65, 85)         ' #334155
    Friend ReadOnly ToastTitikSukses As Color = Color.FromArgb(16, 185, 129) ' #10B981
    Friend ReadOnly ToastTitikError As Color = Color.FromArgb(251, 113, 133) ' #FB7185
    Friend ReadOnly ToastTitikNetral As Color = Color.FromArgb(108, 60, 233) ' #6C3CE9
#End Region

End Module