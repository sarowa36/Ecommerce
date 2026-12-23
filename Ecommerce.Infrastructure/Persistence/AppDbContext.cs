using Ecommerce.Domain.Common;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.ValueObjects;
using Ecommerce.Infrastructure.Persistence.Extensions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Ecommerce.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyGlobalDefaultSqlValue<ICreateDate, DateTime>(x => x.CreateDate, "getdate()");
        modelBuilder.ApplyGlobalFilters<ISoftDeletable>(x => !x.IsDeleted);

        modelBuilder.Entity<Product>()
            .Property(x => x.Images)
            .HasConversion(
                x => JsonConvert.SerializeObject(x),
                x => JsonConvert.DeserializeObject<List<string>>(x) ?? new List<string>());

        modelBuilder.Entity<Product>()
            .Property(x => x.Variation)
            .HasConversion(
                x => JsonConvert.SerializeObject(x),
                x => JsonConvert.DeserializeObject<List<ProductVariation>>(x));

        modelBuilder.Entity<ShoppingCartItem>()
            .Property(x => x.Variation)
            .HasConversion(
                x => JsonConvert.SerializeObject(x),
                x => JsonConvert.DeserializeObject<List<SelectedProductVariation>>(x) ?? new List<SelectedProductVariation>());

        modelBuilder.Entity<Order>()
            .Property(x => x.PaymentResult)
            .HasColumnName("PaymentResult");

        modelBuilder.Entity<OrderRefund>()
            .Property(x => x.RefundResult)
            .HasColumnName("RefundResult");

        modelBuilder.Entity<Order>()
            .Property(x => x.WebhookRequests)
            .HasConversion(
                x => JsonConvert.SerializeObject(x),
                x => JsonConvert.DeserializeObject<List<object>>(x) ?? new List<object>());

        modelBuilder.Entity<Order>()
            .Property(x => x.Address)
            .HasConversion(
                x => x == null
                    ? null
                    : JsonConvert.SerializeObject(new
                    {
                        x.CityId,
                        x.Detail,
                        x.DistrictId,
                        x.Id,
                        x.Name,
                        x.UserId,
                        x.Zip
                    }),
                x => string.IsNullOrEmpty(x) ? null : JsonConvert.DeserializeObject<UserAddress>(x));

        modelBuilder.Entity<OrderItem>()
            .Property(x => x.Variation)
            .HasConversion(
                x => JsonConvert.SerializeObject(x),
                x => JsonConvert.DeserializeObject<List<SelectedProductVariation>>(x) ?? new List<SelectedProductVariation>());

        modelBuilder.Entity<OrderRefundM2MOrderItem>()
            .HasKey(x => new { x.OrderItemId, x.OrderRefundId });

        modelBuilder.Entity<ProductReview>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ProductReviewVote>()
            .HasIndex(x => new { x.ProductReviewId, x.UserId })
            .IsUnique();

        modelBuilder.Entity<ProductReviewVote>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ProductQuestion>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;
    public DbSet<OrderRefund> OrderRefunds { get; set; } = null!;
    public DbSet<OrderRefundM2MOrderItem> OrderRefundM2MOrderItems { get; set; } = null!;
    public DbSet<UserAddress> UserAddresses { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<CustomerSave> CustomerSaves { get; set; } = null!;
    public DbSet<CustomerSaveItem> CustomerSaveItems { get; set; } = null!;
    public DbSet<ProductReview> ProductReviews { get; set; } = null!;
    public DbSet<ProductReviewVote> ProductReviewVotes { get; set; } = null!;
    public DbSet<ProductQuestion> ProductQuestions { get; set; } = null!;
    public DbSet<ContactMessage> ContactMessages { get; set; } = null!;
}
