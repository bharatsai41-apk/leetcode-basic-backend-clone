namespace leetcode.AppContext;

using leetcode.Models;
using Microsoft.EntityFrameworkCore;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }
    public DbSet<User> users {  get; set; }
    public DbSet<Question> questions { get; set; }
    public DbSet<Submissions> submissions { get; set; }
    public DbSet<Feedback> feedbacks { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        //----------------1.User Table------------------//
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e=>e.Id);
            entity.Property(e => e.UserName).IsUnique().IsRequired().HasMaxLength(50);
            entity.Property(e=>e.Password).IsRequired().HasMaxLength(255);
            //indexed
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasMany(e=>e.submissions).WithOne(s=>s.user).HasForeignKey(s=>s.user_id);
            entity.HasMany(e=>e.Feedbacks).WithOne(f=>f.user).HasForeignKey(f=>f.user_id);
        });
        //-----------------2.Question Table--------------//
        modelBuilder.Entity<Question>(entity => 
        {
            entity.HasKey(e =>e.QuestionId);
            entity.Property(e=>e.Title).IsRequired().HasMaxLength(50);
            entity.Property(e=>e.Q_level).IsRequired().HasMaxLength(50);
            entity.Property(e=>e.Description).IsRequired().HasMaxLength(5000);
            entity.Property(e => e.Sub_cnt).HasColumnType("bigint");
            entity.Property(e => e.Tags).ToJson();
            entity.HasMany(e=>e.feeds).WithOne(f=>f.question).HasForeignKey(f=>f.qid).OnDelete(DeleteBehavior.Cascade);
        });
        //-----------------3.Submission Table--------------//
        modelBuilder.Entity<Submissions>(entity =>
        {
            entity.HasKey(e => e.sub_id).ValueGeneratedNever();
            entity.Property(e => e.sub_time).HasColumnType("datetime(6)");
            //index
            entity.HasIndex(e => e.q_id);
            entity.Property(e=>e.q_level).IsRequired().HasMaxLength(10);
            entity.Property(e=>e.Verdict).IsRequired().HasMaxLength(10);
        });
        //-----------------4.Feedback Table--------------//
        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(e => e.feed_id);
            entity.Property(e => e.feed_time).HasColumnType("datetime(6)");
            entity.Property(e => e.Content).IsRequired().HasMaxLength(500);
        });
    }
}