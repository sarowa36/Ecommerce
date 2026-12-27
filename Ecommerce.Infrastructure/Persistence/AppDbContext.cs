using Ecommerce.Domain.Common;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.ValueObjects;
using Ecommerce.Infrastructure.Persistence.Extensions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;

namespace Ecommerce.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    private static ValueComparer<List<T>> CreateJsonListComparer<T>() =>
        new(
            (a, b) => JsonConvert.SerializeObject(a) == JsonConvert.SerializeObject(b),
            c => JsonConvert.SerializeObject(c).GetHashCode(),
            c => c == null
                ? new List<T>()
                : JsonConvert.DeserializeObject<List<T>>(JsonConvert.SerializeObject(c)) ?? new List<T>());

    private static ValueComparer<List<T>?> CreateNullableJsonListComparer<T>() =>
        new(
            (a, b) => JsonConvert.SerializeObject(a) == JsonConvert.SerializeObject(b),
            c => JsonConvert.SerializeObject(c).GetHashCode(),
            c => c == null
                ? null
                : JsonConvert.DeserializeObject<List<T>>(JsonConvert.SerializeObject(c)));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyGlobalDefaultSqlValue<ICreateDate, DateTime>(x => x.CreateDate, "getdate()");
        modelBuilder.ApplyGlobalFilters<ISoftDeletable>(x => !x.IsDeleted);

        modelBuilder.Entity<Product>()
            .Property(x => x.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Product>()
            .Property(x => x.CompareAtPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Product>()
            .Property(x => x.Stock)
            .HasDefaultValue(20);

        modelBuilder.Entity<Product>()
            .Property(x => x.Images)
            .HasConversion(
                x => JsonConvert.SerializeObject(x),
                x => JsonConvert.DeserializeObject<List<string>>(x) ?? new List<string>(),
                CreateJsonListComparer<string>());

        modelBuilder.Entity<Product>()
            .Property(x => x.Variation)
            .HasConversion(
                x => JsonConvert.SerializeObject(x),
                x => JsonConvert.DeserializeObject<List<ProductVariation>>(x),
                CreateNullableJsonListComparer<ProductVariation>());

        modelBuilder.Entity<Product>()
            .Property(x => x.VariantStocks)
            .HasConversion(
                x => x == null ? null : JsonConvert.SerializeObject(x),
                x => string.IsNullOrWhiteSpace(x) ? null : JsonConvert.DeserializeObject<List<ProductVariantStock>>(x),
                CreateNullableJsonListComparer<ProductVariantStock>());

        modelBuilder.Entity<ShoppingCartItem>()
            .Property(x => x.Variation)
            .HasConversion(
                x => JsonConvert.SerializeObject(x),
                x => JsonConvert.DeserializeObject<List<SelectedProductVariation>>(x) ?? new List<SelectedProductVariation>(),
                CreateJsonListComparer<SelectedProductVariation>());

        modelBuilder.Entity<UserAddress>()
            .Property(x => x.Zip)
            .HasMaxLength(10);

        modelBuilder.Entity<Order>()
            .Property(x => x.TotalPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.ShippingFee)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.DiscountAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.CouponCode)
            .HasMaxLength(32);

        modelBuilder.Entity<Order>()
            .Property(x => x.PaidPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.PaymentId)
            .HasMaxLength(64);

        modelBuilder.Entity<Order>()
            .Property(x => x.PaymentErrorCode)
            .HasMaxLength(64);

        modelBuilder.Entity<Order>()
            .Property(x => x.PaymentErrorGroup)
            .HasMaxLength(64);

        modelBuilder.Entity<Order>()
            .Property(x => x.PaymentFailureReason)
            .HasMaxLength(500);

        modelBuilder.Entity<Order>()
            .Property(x => x.PaymentResult)
            .HasColumnName("PaymentResult");

        modelBuilder.Entity<OrderRefund>()
            .Property(x => x.TotalRefundAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<OrderRefund>()
            .Property(x => x.RefundResult)
            .HasColumnName("RefundResult");

        modelBuilder.Entity<Order>()
            .Property(x => x.WebhookRequests)
            .HasConversion(
                x => JsonConvert.SerializeObject(x),
                x => JsonConvert.DeserializeObject<List<object>>(x) ?? new List<object>(),
                CreateJsonListComparer<object>());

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
            .Property(x => x.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<OrderItem>()
            .Property(x => x.Variation)
            .HasConversion(
                x => JsonConvert.SerializeObject(x),
                x => JsonConvert.DeserializeObject<List<SelectedProductVariation>>(x) ?? new List<SelectedProductVariation>(),
                CreateJsonListComparer<SelectedProductVariation>());

        modelBuilder.Entity<OrderRefundM2MOrderItem>()
            .HasKey(x => new { x.OrderItemId, x.OrderRefundId });

        modelBuilder.Entity<ProductReview>()
            .HasIndex(x => new { x.ProductId, x.UserId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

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

        modelBuilder.Entity<Coupon>(b =>
        {
            b.Property(x => x.Code).HasMaxLength(32).IsRequired();
            b.Property(x => x.DiscountValue).HasPrecision(18, 2);
            b.Property(x => x.MinimumOrderAmount).HasPrecision(18, 2);
            b.Property(x => x.MaxDiscountAmount).HasPrecision(18, 2);
            b.HasIndex(x => x.Code);
        });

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
    public DbSet<Coupon> Coupons { get; set; } = null!;
}
