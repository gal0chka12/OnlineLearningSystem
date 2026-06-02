using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;


namespace OnlineLearningSystem.Models;

public partial class OnlineLearningSystemContext : DbContext
{
    public OnlineLearningSystemContext()
    {
    }

    public OnlineLearningSystemContext(DbContextOptions<OnlineLearningSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Answer> Answers { get; set; }

    public virtual DbSet<AverageTestScore> AverageTestScores { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<LessonProgress> LessonProgress { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Simulator> Simulators { get; set; }

    public virtual DbSet<SimulatorResult> SimulatorResults { get; set; }

    public virtual DbSet<Test> Tests { get; set; }

    public virtual DbSet<TestResult> TestResults { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<CourseRating> CourseRatings { get; set; }

    public virtual DbSet<CourseReview> CourseReviews { get; set; }

    public virtual DbSet<UserLog> UserLogs { get; set; }

    public virtual DbSet<SimulatorStep> SimulatorSteps { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=OnlineLearningSystem;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Answers__3214EC077E940A56");

            entity.HasOne(d => d.Question).WithMany(p => p.Answers)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK__Answers__Questio__693CA210");
        });

        modelBuilder.Entity<AverageTestScore>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AverageTestScore");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Courses__3214EC0761AC22B8");

            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Level).HasMaxLength(50);
            entity.Property(e => e.Rating).HasDefaultValue(0.0);
            entity.Property(e => e.StudentsCount).HasDefaultValue(0);
            entity.Property(e => e.Title).HasMaxLength(300);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Courses)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK__Courses__Created__5DCAEF64");
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Lessons__3214EC0748B1485B");

            entity.Property(e => e.Title).HasMaxLength(300);
            entity.Property(e => e.VideoUrl).HasMaxLength(500);

            entity.HasOne(d => d.Course).WithMany(p => p.Lessons)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("FK__Lessons__CourseI__60A75C0F");
        });

        modelBuilder.Entity<LessonProgress>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LessonProgress");
            entity.ToTable("LessonProgress");
            entity.Property(e => e.CompletedAt).HasColumnType("datetime");

            // Убираем навигационные свойства, так как их нет в модели
            // entity.HasOne(d => d.User)
            //     .WithMany()
            //     .HasForeignKey(d => d.UserId)
            //     .OnDelete(DeleteBehavior.Cascade);

            // entity.HasOne(d => d.Lesson)
            //     .WithMany()
            //     .HasForeignKey(d => d.LessonId)
            //     .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Notifica__3214EC07677734E5");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Link).HasMaxLength(500);
            entity.Property(e => e.Message).HasMaxLength(1000);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Type).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Notificat__UserI__0D7A0286");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Question__3214EC07AA8DA953");

            entity.HasOne(d => d.Test).WithMany(p => p.Questions)
                .HasForeignKey(d => d.TestId)
                .HasConstraintName("FK__Questions__TestI__66603565");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Roles__3214EC07F49155C6");

            entity.Property(e => e.RoleName).HasMaxLength(100);
        });

        modelBuilder.Entity<Simulator>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Simulato__3214EC076634D1A2");

            entity.Property(e => e.Title).HasMaxLength(300);

            entity.HasOne(d => d.Course).WithMany(p => p.Simulators)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("FK__Simulator__Cours__70DDC3D8");
        });

        modelBuilder.Entity<SimulatorResult>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Simulato__3214EC07E964CB62");

            entity.Property(e => e.CompletedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Simulator).WithMany(p => p.SimulatorResults)
                .HasForeignKey(d => d.SimulatorId)
                .HasConstraintName("FK__Simulator__Simul__75A278F5");

            entity.HasOne(d => d.User).WithMany(p => p.SimulatorResults)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Simulator__UserI__74AE54BC");
        });

        modelBuilder.Entity<Test>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tests__3214EC075AACF376");

            entity.Property(e => e.Title).HasMaxLength(300);

            entity.HasOne(d => d.Course).WithMany(p => p.Tests)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("FK__Tests__CourseId__6383C8BA");
        });

        modelBuilder.Entity<TestResult>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TestResu__3214EC0737DCC179");

            entity.Property(e => e.AttemptNumber).HasDefaultValue(1);
            entity.Property(e => e.CompletedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Test).WithMany(p => p.TestResults)
                .HasForeignKey(d => d.TestId)
                .HasConstraintName("FK__TestResul__TestI__6E01572D");

            entity.HasOne(d => d.User).WithMany(p => p.TestResults)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__TestResul__UserI__6D0D32F4");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07FE40685C");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D1053472F7F70A").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__Users__RoleId__59FA5E80");
        });

        modelBuilder.Entity<CourseRating>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CourseRatings");

            entity.ToTable("CourseRatings");

            entity.HasIndex(e => new { e.CourseId, e.UserId })
                .IsUnique()
                .HasDatabaseName("UK_CourseRating_User");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Course)
                .WithMany()
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CourseReview>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CourseReviews");

            entity.ToTable("CourseReviews");

            entity.Property(e => e.ReviewText).HasMaxLength(1000);
            entity.Property(e => e.Pros).HasMaxLength(500);
            entity.Property(e => e.Cons).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Course)
                .WithMany()
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserLogs");

            entity.ToTable("UserLogs");

            entity.Property(e => e.ActionType).HasMaxLength(50);
            entity.Property(e => e.EntityType).HasMaxLength(50);
            entity.Property(e => e.Details).HasMaxLength(1000);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SimulatorStep>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SimulatorSteps");
            entity.ToTable("SimulatorSteps");

            entity.Property(e => e.Instruction).HasMaxLength(500);
            entity.Property(e => e.Question).HasMaxLength(500);
            entity.Property(e => e.Options).HasMaxLength(2000);
            entity.Property(e => e.CorrectAnswer).HasMaxLength(500);
            entity.Property(e => e.Explanation).HasMaxLength(1000);

            entity.HasOne(d => d.Simulator)
                .WithMany(s => s.SimulatorSteps)
                .HasForeignKey(d => d.SimulatorId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_SimulatorSteps_Simulator");
        });


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
