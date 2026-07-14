using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Persistence.Configurations;

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");

        builder.HasKey(orderItem => orderItem.Id);

        builder.Property(orderItem => orderItem.Id)
            .ValueGeneratedNever();

        builder.Property(orderItem => orderItem.OrderId)
            .IsRequired();

        builder.Property(orderItem => orderItem.ProductName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(orderItem => orderItem.Quantity)
            .IsRequired();

        builder.Property(orderItem => orderItem.UnitPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Ignore(orderItem => orderItem.SubTotal);

        builder.Property(orderItem => orderItem.CreatedAt)
            .IsRequired();

        builder.Property(orderItem => orderItem.UpdatedAt);

        IgnoreDomainEvents(builder);
    }

    private static void IgnoreDomainEvents(EntityTypeBuilder<OrderItem> builder)
    {
        if (typeof(OrderItem).GetProperty("DomainEvents") is not null)
        {
            builder.Ignore("DomainEvents");
        }
    }
}
