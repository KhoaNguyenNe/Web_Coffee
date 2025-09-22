using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebBanCaPhe.Data;

public partial class QlbanCaPheContext : DbContext
{
    public QlbanCaPheContext()
    {
    }

    public QlbanCaPheContext(DbContextOptions<QlbanCaPheContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<DanhMuc> DanhMucs { get; set; }

    public virtual DbSet<DiaChiGiaoHang> DiaChiGiaoHangs { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<HoaDon> HoaDons { get; set; }

    public virtual DbSet<KieuGiam> KieuGiams { get; set; }

    public virtual DbSet<PhieuGiamGium> PhieuGiamGia { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<ThanhPho> ThanhPhos { get; set; }

    public virtual DbSet<VaiTro> VaiTros { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => new { e.MaDonHang, e.MaSanPham }).HasName("PK__ChiTietD__A2A901DDE3E4EEA1");

            entity.ToTable("ChiTietDonHang");

            entity.Property(e => e.MaDonHang).HasColumnName("maDonHang");
            entity.Property(e => e.MaSanPham).HasColumnName("maSanPham");
            entity.Property(e => e.SoLuong).HasColumnName("soLuong");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaDonHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietDo__maDon__47DBAE45");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietDo__maSan__48CFD27E");
        });

        modelBuilder.Entity<DanhMuc>(entity =>
        {
            entity.HasKey(e => e.MaDanhMuc).HasName("PK__DanhMuc__6B0F914C48C94D0E");

            entity.ToTable("DanhMuc");

            entity.Property(e => e.MaDanhMuc)
                .ValueGeneratedNever()
                .HasColumnName("maDanhMuc");
            entity.Property(e => e.MoTa)
                .HasMaxLength(255)
                .HasColumnName("moTa");
            entity.Property(e => e.TenDanhMuc)
                .HasMaxLength(100)
                .HasColumnName("tenDanhMuc");
        });

        modelBuilder.Entity<DiaChiGiaoHang>(entity =>
        {
            entity.HasKey(e => e.MaDiaChi).HasName("PK__DiaChiGi__0A7DF6201B365848");

            entity.ToTable("DiaChiGiaoHang");

            entity.Property(e => e.MaDiaChi)
                .ValueGeneratedNever()
                .HasColumnName("maDiaChi");
            entity.Property(e => e.DiaChi)
                .HasMaxLength(255)
                .HasColumnName("diaChi");
            entity.Property(e => e.IsDaXoa).HasColumnName("isDaXoa");
            entity.Property(e => e.MaNguoiDung).HasColumnName("maNguoiDung");
            entity.Property(e => e.MaThanhPho).HasColumnName("maThanhPho");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .HasColumnName("soDienThoai");
            entity.Property(e => e.TenNguoiNhan)
                .HasMaxLength(100)
                .HasColumnName("tenNguoiNhan");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DiaChiGiaoHangs)
                .HasForeignKey(d => d.MaNguoiDung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DiaChiGiaoHang_TaiKhoan");

            entity.HasOne(d => d.MaThanhPhoNavigation).WithMany(p => p.DiaChiGiaoHangs)
                .HasForeignKey(d => d.MaThanhPho)
                .HasConstraintName("FK_DiaChiGiaoHang_ThanhPho");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.MaDonHang).HasName("PK__DonHang__871D38191618CC2E");

            entity.ToTable("DonHang");

            entity.Property(e => e.MaDonHang)
                .ValueGeneratedNever()
                .HasColumnName("maDonHang");
            entity.Property(e => e.MaKhachHang).HasColumnName("maKhachHang");
            entity.Property(e => e.NgayDatHang).HasColumnName("ngayDatHang");
            entity.Property(e => e.NgayGiaoHang).HasColumnName("ngayGiaoHang");
            entity.Property(e => e.NgayHuy).HasColumnName("ngayHuy");
            entity.Property(e => e.TinhTrangDh)
                .HasMaxLength(30)
                .HasColumnName("tinhTrangDH");

            entity.HasOne(d => d.MaKhachHangNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaKhachHang)
                .HasConstraintName("FK__DonHang__maKhach__44FF419A");
        });

        modelBuilder.Entity<HoaDon>(entity =>
        {
            entity.HasKey(e => e.MaHoaDon).HasName("PK__HoaDon__026B4D9A11765DB2");

            entity.ToTable("HoaDon");

            entity.Property(e => e.MaHoaDon)
                .ValueGeneratedNever()
                .HasColumnName("maHoaDon");
            entity.Property(e => e.MaDiaChiGiaoHang).HasColumnName("maDiaChiGiaoHang");
            entity.Property(e => e.MaDonHang).HasColumnName("maDonHang");
            entity.Property(e => e.MaPgg).HasColumnName("maPGG");
            entity.Property(e => e.NgayLap).HasColumnName("ngayLap");
            entity.Property(e => e.TienHang).HasColumnName("tienHang");
            entity.Property(e => e.TienShip).HasColumnName("tienShip");
            entity.Property(e => e.TongTien).HasColumnName("tongTien");
            entity.Property(e => e.TrangThaiTt).HasColumnName("trangThaiTT");

            entity.HasOne(d => d.MaDiaChiGiaoHangNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.MaDiaChiGiaoHang)
                .HasConstraintName("FK_HoaDon_DiaChiGiaoHang");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.MaDonHang)
                .HasConstraintName("FK__HoaDon__maDonHan__4BAC3F29");

            entity.HasOne(d => d.MaPggNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.MaPgg)
                .HasConstraintName("FK_TenBang_PhieuGiamGia");
        });

        modelBuilder.Entity<KieuGiam>(entity =>
        {
            entity.HasKey(e => e.MaKieuGiam).HasName("PK__KieuGiam__F1CADE3162E59E91");

            entity.ToTable("KieuGiam");

            entity.Property(e => e.MaKieuGiam)
                .ValueGeneratedNever()
                .HasColumnName("maKieuGiam");
            entity.Property(e => e.TenKieuGiam)
                .HasMaxLength(100)
                .HasColumnName("tenKieuGiam");
        });

        modelBuilder.Entity<PhieuGiamGium>(entity =>
        {
            entity.HasKey(e => e.MaPgg).HasName("PK__PhieuGia__271861E45C1EBD74");

            entity.Property(e => e.MaPgg)
                .ValueGeneratedNever()
                .HasColumnName("maPGG");
            entity.Property(e => e.DonToiThieu).HasColumnName("donToiThieu");
            entity.Property(e => e.GiamToiDa).HasColumnName("giamToiDa");
            entity.Property(e => e.MaKieuGiam).HasColumnName("maKieuGiam");
            entity.Property(e => e.MucGiam).HasColumnName("mucGiam");
            entity.Property(e => e.NgayBatDau).HasColumnName("ngayBatDau");
            entity.Property(e => e.NgayHetHan).HasColumnName("ngayHetHan");
            entity.Property(e => e.SoLuong).HasColumnName("soLuong");
            entity.Property(e => e.TenPgg)
                .HasMaxLength(100)
                .HasColumnName("tenPGG");

            entity.HasOne(d => d.MaKieuGiamNavigation).WithMany(p => p.PhieuGiamGia)
                .HasForeignKey(d => d.MaKieuGiam)
                .HasConstraintName("FK__PhieuGiam__maKie__5070F446");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.MaSanPham).HasName("PK__SanPham__5B439C4364D0600A");

            entity.ToTable("SanPham");

            entity.Property(e => e.MaSanPham)
                .ValueGeneratedNever()
                .HasColumnName("maSanPham");
            entity.Property(e => e.DanhGia).HasColumnName("danhGia");
            entity.Property(e => e.DonGia).HasColumnName("donGia");
            entity.Property(e => e.DonVi)
                .HasMaxLength(20)
                .HasColumnName("donVi");
            entity.Property(e => e.MaDanhMuc).HasColumnName("maDanhMuc");
            entity.Property(e => e.MoTaChiTiet).HasColumnName("moTaChiTiet");
            entity.Property(e => e.MoTaNgan)
                .HasMaxLength(100)
                .HasColumnName("moTaNgan");
            entity.Property(e => e.SoLuongTon).HasColumnName("soLuongTon");
            entity.Property(e => e.TenSanPham)
                .HasMaxLength(100)
                .HasColumnName("tenSanPham");

            entity.HasOne(d => d.MaDanhMucNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaDanhMuc)
                .HasConstraintName("FK__SanPham__maDanhM__4222D4EF");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.MaNguoiDung).HasName("PK__TaiKhoan__446439EAE23E6525");

            entity.ToTable("TaiKhoan");

            entity.Property(e => e.MaNguoiDung)
                .ValueGeneratedNever()
                .HasColumnName("maNguoiDung");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.MaVaiTro).HasColumnName("maVaiTro");
            entity.Property(e => e.MatKhau)
                .HasMaxLength(100)
                .HasColumnName("matKhau");
            entity.Property(e => e.RandomKey).HasMaxLength(30);
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .HasColumnName("soDienThoai");
            entity.Property(e => e.TenNguoiDung)
                .HasMaxLength(100)
                .HasColumnName("tenNguoiDung");

            entity.HasOne(d => d.MaVaiTroNavigation).WithMany(p => p.TaiKhoans)
                .HasForeignKey(d => d.MaVaiTro)
                .HasConstraintName("FK__TaiKhoan__maVaiT__398D8EEE");
        });

        modelBuilder.Entity<ThanhPho>(entity =>
        {
            entity.HasKey(e => e.MaThanhPho).HasName("PK__ThanhPho__6E664794A452234E");

            entity.ToTable("ThanhPho");

            entity.Property(e => e.MaThanhPho)
                .ValueGeneratedNever()
                .HasColumnName("maThanhPho");
            entity.Property(e => e.TenThanhPho)
                .HasMaxLength(100)
                .HasColumnName("tenThanhPho");
        });

        modelBuilder.Entity<VaiTro>(entity =>
        {
            entity.HasKey(e => e.MaVaiTro).HasName("PK__VaiTro__BFC88AB73D4B1441");

            entity.ToTable("VaiTro");

            entity.Property(e => e.MaVaiTro)
                .ValueGeneratedNever()
                .HasColumnName("maVaiTro");
            entity.Property(e => e.TenVaiTro)
                .HasMaxLength(100)
                .HasColumnName("tenVaiTro");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
