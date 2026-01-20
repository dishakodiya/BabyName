using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BabyName.Models;

public partial class BabyNameContext : DbContext
{
    public BabyNameContext()
    {
    }

    public BabyNameContext(DbContextOptions<BabyNameContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BabyName> BabyNames { get; set; }

    public virtual DbSet<CategorieWeisName> CategorieWeisNames { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<FavoriteBabyName> FavoriteBabyNames { get; set; }

    public virtual DbSet<Religion> Religions { get; set; }

    public virtual DbSet<ReligionsWeisName> ReligionsWeisNames { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<ZodiacSign> ZodiacSigns { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BabyName>(entity =>
        {
            entity.HasKey(e => e.NameId).HasName("PK__BabyName__EE1C17C1713DAFD2");

            entity.Property(e => e.NameId).HasColumnName("NameID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.GenderName).HasMaxLength(10);
            entity.Property(e => e.Meaning).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Religion).HasMaxLength(100);
            entity.Property(e => e.ReligionId).HasColumnName("ReligionID");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Category).WithMany(p => p.BabyNames)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__BabyNames__Categ__7A672E12");

            entity.HasOne(d => d.ReligionNavigation).WithMany(p => p.BabyNames)
                .HasForeignKey(d => d.ReligionId)
                .HasConstraintName("FK__BabyNames__Relig__797309D9");

            entity.HasOne(d => d.User).WithMany(p => p.BabyNames)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__BabyNames__UserI__7B5B524B");
        });

        modelBuilder.Entity<CategorieWeisName>(entity =>
        {
            entity.HasKey(e => e.CategorieWeisNamesId).HasName("PK__Categori__41F28B38270803B9");

            entity.Property(e => e.CategorieWeisNamesId).HasColumnName("CategorieWeisNamesID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.NameId).HasColumnName("NameID");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Category).WithMany(p => p.CategorieWeisNames)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__Categorie__Categ__00200768");

            entity.HasOne(d => d.NameNavigation).WithMany(p => p.CategorieWeisNames)
                .HasForeignKey(d => d.NameId)
                .HasConstraintName("FK__Categorie__NameI__7F2BE32F");

            entity.HasOne(d => d.User).WithMany(p => p.CategorieWeisNames)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Categorie__UserI__01142BA1");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Categori__19093A2B9FF5E94C");

            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Categories)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Categorie__UserI__71D1E811");
        });

        modelBuilder.Entity<FavoriteBabyName>(entity =>
        {
            entity.HasKey(e => e.FavoriteId).HasName("PK__Favorite__CE74FAF5FA9EF74A");

            entity.Property(e => e.FavoriteId).HasColumnName("FavoriteID");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.NameId).HasColumnName("NameID");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Name).WithMany(p => p.FavoriteBabyNames)
                .HasForeignKey(d => d.NameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FavoriteB__NameI__0F624AF8");

            entity.HasOne(d => d.User).WithMany(p => p.FavoriteBabyNames)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FavoriteB__UserI__0E6E26BF");
        });

        modelBuilder.Entity<Religion>(entity =>
        {
            entity.HasKey(e => e.ReligionId).HasName("PK__Religion__D3ADAB4A9AF91873");

            entity.Property(e => e.ReligionId).HasColumnName("ReligionID");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ReligionName).HasMaxLength(100);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Religions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Religions__UserI__75A278F5");
        });

        modelBuilder.Entity<ReligionsWeisName>(entity =>
        {
            entity.HasKey(e => e.ReligionsWeisNamesId).HasName("PK__Religion__A5AAE7CA7446C831");

            entity.Property(e => e.ReligionsWeisNamesId).HasColumnName("ReligionsWeisNamesID");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.NameId).HasColumnName("NameID");
            entity.Property(e => e.Religion).HasMaxLength(100);
            entity.Property(e => e.ReligionId).HasColumnName("ReligionID");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.NameNavigation).WithMany(p => p.ReligionsWeisNames)
                .HasForeignKey(d => d.NameId)
                .HasConstraintName("FK__Religions__NameI__04E4BC85");

            entity.HasOne(d => d.ReligionNavigation).WithMany(p => p.ReligionsWeisNames)
                .HasForeignKey(d => d.ReligionId)
                .HasConstraintName("FK__Religions__Relig__05D8E0BE");

            entity.HasOne(d => d.User).WithMany(p => p.ReligionsWeisNames)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Religions__UserI__06CD04F7");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACAFDC4EE5");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Role).HasMaxLength(50);
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<ZodiacSign>(entity =>
        {
            entity.HasKey(e => e.ZodiacSignId).HasName("PK__ZodiacSi__484241221A57FDF3");

            entity.Property(e => e.ZodiacSignId).HasColumnName("ZodiacSignID");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Element).HasMaxLength(50);
            entity.Property(e => e.ImageUrl).HasColumnName("ImageURL");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.ZodiacSigns)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__ZodiacSig__UserI__0A9D95DB");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
