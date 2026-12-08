using Eato.Api.DataContexts.DataModels.Cart;
using Eato.Api.DataContexts.DataModels.Common;
using Eato.Api.DataContexts.DataModels.Delivery;
using Eato.Api.DataContexts.DataModels.Inventory;
using Eato.Api.DataContexts.DataModels.Menu;
using Eato.Api.DataContexts.DataModels.Notification;
using Eato.Api.DataContexts.DataModels.Order;
using Eato.Api.DataContexts.DataModels.Payment;
using Eato.Api.DataContexts.DataModels.Promotion;
using Eato.Api.DataContexts.DataModels.Restaurant;
using Eato.Api.DataContexts.DataModels.Review;
using Eato.Api.DataContexts.DataModels.Support;
using Eato.Api.DataContexts.DataModels.SystemManagement;
using Eato.Api.DataContexts.DataModels.User;
using Microsoft.EntityFrameworkCore;

public class AppDataContext : DbContext
{
    public AppDataContext(DbContextOptions<AppDataContext> options) : base(options) { }

    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserSubscription> UserSubscriptions => Set<UserSubscription>();
    public DbSet<EmailVerificationToken> EmailVerificationTokens => Set<EmailVerificationToken>();
    public DbSet<UserRefreshToken> UserRefreshTokens => Set<UserRefreshToken>();
    public DbSet<UserAddress> UserAddresses => Set<UserAddress>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();

    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<RestaurantStaff> RestaurantStaff => Set<RestaurantStaff>();
    public DbSet<RestaurantOperatingHour> RestaurantOperatingHours => Set<RestaurantOperatingHour>();
    public DbSet<RestaurantHoliday> RestaurantHolidays => Set<RestaurantHoliday>();
    public DbSet<RestaurantSetting> RestaurantSettings => Set<RestaurantSetting>();
    public DbSet<RestaurantDocument> RestaurantDocuments => Set<RestaurantDocument>();
    public DbSet<RestaurantApproval> RestaurantApprovals => Set<RestaurantApproval>();
    public DbSet<RestaurantBankAccount> RestaurantBankAccounts => Set<RestaurantBankAccount>();

    public DbSet<MenuCategory> MenuCategories => Set<MenuCategory>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<MenuItemImage> MenuItemImages => Set<MenuItemImage>();
    public DbSet<MenuItemVariant> MenuItemVariants => Set<MenuItemVariant>();
    public DbSet<AddOnGroup> AddOnGroups => Set<AddOnGroup>();
    public DbSet<AddOn> AddOns => Set<AddOn>();
    public DbSet<MenuItemAddOnGroup> MenuItemAddOnGroups => Set<MenuItemAddOnGroup>();
    public DbSet<MenuItemAvailability> MenuItemAvailability => Set<MenuItemAvailability>();

    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<CartItemAddOn> CartItemAddOns => Set<CartItemAddOn>();

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderItemAddOn> OrderItemAddOns => Set<OrderItemAddOn>();
    public DbSet<OrderStatusHistory> OrderStatusHistory => Set<OrderStatusHistory>();
    public DbSet<OrderNote> OrderNotes => Set<OrderNote>();
    public DbSet<OrderCancellation> OrderCancellations => Set<OrderCancellation>();

    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<PaymentRefund> PaymentRefunds => Set<PaymentRefund>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
    public DbSet<CommissionConfiguration> CommissionConfigurations => Set<CommissionConfiguration>();
    public DbSet<RestaurantCommissionSetting> RestaurantCommissionSettings => Set<RestaurantCommissionSetting>();
    public DbSet<CommissionTransaction> CommissionTransactions => Set<CommissionTransaction>();
    public DbSet<Settlement> Settlements => Set<Settlement>();
    public DbSet<SettlementTransaction> SettlementTransactions => Set<SettlementTransaction>();

    public DbSet<DeliveryPartner> DeliveryPartners => Set<DeliveryPartner>();
    public DbSet<DeliveryAssignment> DeliveryAssignments => Set<DeliveryAssignment>();
    public DbSet<DeliveryTracking> DeliveryTracking => Set<DeliveryTracking>();
    public DbSet<DeliveryZone> DeliveryZones => Set<DeliveryZone>();
    public DbSet<DeliveryCharge> DeliveryCharges => Set<DeliveryCharge>();
    public DbSet<DeliveryPartnerDocument> DeliveryPartnerDocuments => Set<DeliveryPartnerDocument>();
    public DbSet<DeliveryPartnerAvailability> DeliveryPartnerAvailability => Set<DeliveryPartnerAvailability>();
    public DbSet<DeliveryPartnerStatusHistory> DeliveryPartnerStatusHistory => Set<DeliveryPartnerStatusHistory>();
    public DbSet<DeliveryPartnerBankAccount> DeliveryPartnerBankAccounts => Set<DeliveryPartnerBankAccount>();

    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<CouponUsage> CouponUsage => Set<CouponUsage>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<PromotionItem> PromotionItems => Set<PromotionItem>();

    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Inventory> Inventory => Set<Inventory>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<RecipeItem> RecipeItems => Set<RecipeItem>();

    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewImage> ReviewImages => Set<ReviewImage>();
    public DbSet<ReviewResponse> ReviewResponses => Set<ReviewResponse>();

    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();

    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<SupportMessage> SupportMessages => Set<SupportMessage>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ApplicationSetting> ApplicationSettings => Set<ApplicationSetting>();
    public DbSet<FileAttachment> FileAttachments => Set<FileAttachment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDataContext).Assembly);

        modelBuilder.Entity<Status>().Property(status => status.StatusId).ValueGeneratedNever();
        modelBuilder.Entity<Role>().Property(role => role.RoleId).ValueGeneratedNever();
        modelBuilder.Entity<UserRefreshToken>().HasIndex(token => token.TokenHash).IsUnique();
        modelBuilder.Entity<UserRefreshToken>().HasIndex(token => new { token.UserId, token.SessionId });

        modelBuilder.Entity<UserRole>()
            .HasOne(userRole => userRole.User)
            .WithMany(user => user.UserRoles)
            .HasForeignKey(userRole => userRole.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<UserRole>()
            .HasOne(userRole => userRole.Role)
            .WithMany(role => role.UserRoles)
            .HasForeignKey(userRole => userRole.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<RolePermission>()
            .HasOne(mapping => mapping.Role)
            .WithMany(role => role.RolePermissions)
            .HasForeignKey(mapping => mapping.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<RolePermission>()
            .HasOne(mapping => mapping.Permission)
            .WithMany(permission => permission.RolePermissions)
            .HasForeignKey(mapping => mapping.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<UserAddress>()
            .HasOne(address => address.User)
            .WithMany(user => user.Addresses)
            .HasForeignKey(address => address.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<UserSession>()
            .HasOne(session => session.User)
            .WithMany(user => user.Sessions)
            .HasForeignKey(session => session.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<User>()
            .HasOne(user => user.Status)
            .WithMany()
            .HasForeignKey(user => user.StatusId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<User>()
            .HasOne(user => user.Subscription)
            .WithMany()
            .HasForeignKey(user => user.SubscriptionId)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<UserSubscription>()
            .HasOne(subscription => subscription.Status)
            .WithMany()
            .HasForeignKey(subscription => subscription.StatusId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<EmailVerificationToken>()
            .HasOne(token => token.User)
            .WithMany()
            .HasForeignKey(token => token.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<UserRefreshToken>()
            .HasOne(token => token.User)
            .WithMany(user => user.RefreshTokens)
            .HasForeignKey(token => token.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        ConfigureRestaurantRelationships(modelBuilder);
        ConfigureMenuRelationships(modelBuilder);
        ConfigureCartRelationships(modelBuilder);
        ConfigurePaymentRelationships(modelBuilder);
        ConfigureFinancialRelationships(modelBuilder);
        ConfigurePromotionRelationships(modelBuilder);
        ConfigureInventoryRelationships(modelBuilder);
        ConfigureReviewRelationships(modelBuilder);
        ConfigureNotificationRelationships(modelBuilder);
        ConfigureSupportRelationships(modelBuilder);
        ConfigureSystemRelationships(modelBuilder);
        ConfigureAuditRelationships(modelBuilder);
        ConfigureDefaultsAndPrecision(modelBuilder);
        ConfigureIndexes(modelBuilder);
        ConfigureChecks(modelBuilder);
        ConfigureTableDescriptions(modelBuilder);
        ConfigureDeleteBehavior(modelBuilder);
    }

    private static void ConfigureRestaurantRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurant>().HasOne(restaurant => restaurant.User).WithMany(user => user.Restaurants).HasForeignKey(restaurant => restaurant.UserId);
        modelBuilder.Entity<RestaurantStaff>().HasOne(staff => staff.Restaurant).WithMany().HasForeignKey(staff => staff.RestaurantId);
        modelBuilder.Entity<RestaurantStaff>().HasOne(staff => staff.User).WithMany().HasForeignKey(staff => staff.UserId);
        modelBuilder.Entity<RestaurantOperatingHour>().HasOne(hours => hours.Restaurant).WithMany(restaurant => restaurant.OperatingHours).HasForeignKey(hours => hours.RestaurantId);
        modelBuilder.Entity<RestaurantHoliday>().HasOne(holiday => holiday.Restaurant).WithMany(restaurant => restaurant.Holidays).HasForeignKey(holiday => holiday.RestaurantId);
        modelBuilder.Entity<RestaurantSetting>().HasOne(setting => setting.Restaurant).WithMany(restaurant => restaurant.Settings).HasForeignKey(setting => setting.RestaurantId);
        modelBuilder.Entity<RestaurantDocument>().HasOne(document => document.Restaurant).WithMany(restaurant => restaurant.Documents).HasForeignKey(document => document.RestaurantId);
        modelBuilder.Entity<RestaurantDocument>().HasOne(document => document.FileAttachment).WithMany().HasForeignKey(document => document.FileAttachmentId);
        modelBuilder.Entity<RestaurantApproval>().HasOne(approval => approval.Restaurant).WithMany(restaurant => restaurant.Approvals).HasForeignKey(approval => approval.RestaurantId);
        modelBuilder.Entity<RestaurantApproval>().HasOne(approval => approval.ReviewedByUser).WithMany().HasForeignKey(approval => approval.ReviewedByUserId);
        modelBuilder.Entity<RestaurantBankAccount>().HasOne(account => account.Restaurant).WithMany(restaurant => restaurant.BankAccounts).HasForeignKey(account => account.RestaurantId);
    }

    private static void ConfigureMenuRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MenuCategory>().HasAlternateKey(category => new { category.MenuCategoryId, category.RestaurantId });
        modelBuilder.Entity<MenuItem>().HasAlternateKey(item => new { item.MenuItemId, item.RestaurantId });
        modelBuilder.Entity<MenuItemVariant>().HasAlternateKey(variant => new { variant.MenuItemVariantId, variant.MenuItemId });
        modelBuilder.Entity<AddOnGroup>().HasAlternateKey(group => new { group.AddOnGroupId, group.RestaurantId });
        modelBuilder.Entity<AddOn>().HasAlternateKey(addOn => new { addOn.AddOnId, addOn.RestaurantId });

        modelBuilder.Entity<MenuCategory>().HasOne(category => category.Restaurant).WithMany().HasForeignKey(category => category.RestaurantId);
        modelBuilder.Entity<MenuItem>().HasOne(item => item.Restaurant).WithMany().HasForeignKey(item => item.RestaurantId);
        modelBuilder.Entity<MenuItem>().HasOne(item => item.MenuCategory).WithMany(category => category.MenuItems)
            .HasForeignKey(item => new { item.MenuCategoryId, item.RestaurantId })
            .HasPrincipalKey(category => new { category.MenuCategoryId, category.RestaurantId });
        modelBuilder.Entity<MenuItemImage>().HasOne(image => image.MenuItem).WithMany(item => item.Images).HasForeignKey(image => image.MenuItemId);
        modelBuilder.Entity<MenuItemImage>().HasOne(image => image.FileAttachment).WithMany().HasForeignKey(image => image.FileAttachmentId);
        modelBuilder.Entity<MenuItemVariant>().HasOne(variant => variant.MenuItem).WithMany(item => item.Variants).HasForeignKey(variant => variant.MenuItemId);
        modelBuilder.Entity<AddOnGroup>().HasOne(group => group.Restaurant).WithMany().HasForeignKey(group => group.RestaurantId);
        modelBuilder.Entity<AddOn>().HasOne(addOn => addOn.Restaurant).WithMany().HasForeignKey(addOn => addOn.RestaurantId);
        modelBuilder.Entity<AddOn>().HasOne(addOn => addOn.AddOnGroup).WithMany(group => group.AddOns)
            .HasForeignKey(addOn => new { addOn.AddOnGroupId, addOn.RestaurantId })
            .HasPrincipalKey(group => new { group.AddOnGroupId, group.RestaurantId });
        modelBuilder.Entity<MenuItemAddOnGroup>().HasOne(mapping => mapping.MenuItem).WithMany()
            .HasForeignKey(mapping => new { mapping.MenuItemId, mapping.RestaurantId })
            .HasPrincipalKey(item => new { item.MenuItemId, item.RestaurantId });
        modelBuilder.Entity<MenuItemAddOnGroup>().HasOne(mapping => mapping.AddOnGroup).WithMany()
            .HasForeignKey(mapping => new { mapping.AddOnGroupId, mapping.RestaurantId })
            .HasPrincipalKey(group => new { group.AddOnGroupId, group.RestaurantId });
        modelBuilder.Entity<MenuItemAvailability>().HasOne(availability => availability.MenuItem).WithMany()
            .HasForeignKey(availability => new { availability.MenuItemId, availability.RestaurantId })
            .HasPrincipalKey(item => new { item.MenuItemId, item.RestaurantId });
        modelBuilder.Entity<MenuItemAvailability>().HasOne(availability => availability.Restaurant).WithMany().HasForeignKey(availability => availability.RestaurantId);
    }

    private static void ConfigureCartRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cart>().HasAlternateKey(cart => new { cart.CartId, cart.RestaurantId });
        modelBuilder.Entity<CartItem>().HasAlternateKey(item => new { item.CartItemId, item.RestaurantId });
        modelBuilder.Entity<Cart>().HasOne(cart => cart.User).WithMany().HasForeignKey(cart => cart.UserId);
        modelBuilder.Entity<Cart>().HasOne(cart => cart.Restaurant).WithMany().HasForeignKey(cart => cart.RestaurantId);
        modelBuilder.Entity<CartItem>().HasOne(item => item.Cart).WithMany(cart => cart.Items)
            .HasForeignKey(item => new { item.CartId, item.RestaurantId })
            .HasPrincipalKey(cart => new { cart.CartId, cart.RestaurantId });
        modelBuilder.Entity<CartItem>().HasOne(item => item.MenuItem).WithMany()
            .HasForeignKey(item => new { item.MenuItemId, item.RestaurantId })
            .HasPrincipalKey(menuItem => new { menuItem.MenuItemId, menuItem.RestaurantId });
        modelBuilder.Entity<CartItem>().HasOne(item => item.MenuItemVariant).WithMany()
            .HasForeignKey(item => new { item.MenuItemVariantId, item.MenuItemId })
            .HasPrincipalKey(variant => new { variant.MenuItemVariantId, variant.MenuItemId });
        modelBuilder.Entity<CartItemAddOn>().HasOne(addOn => addOn.CartItem).WithMany(item => item.AddOns)
            .HasForeignKey(addOn => new { addOn.CartItemId, addOn.RestaurantId })
            .HasPrincipalKey(item => new { item.CartItemId, item.RestaurantId });
        modelBuilder.Entity<CartItemAddOn>().HasOne(addOn => addOn.AddOn).WithMany()
            .HasForeignKey(addOn => new { addOn.AddOnId, addOn.RestaurantId })
            .HasPrincipalKey(menuAddOn => new { menuAddOn.AddOnId, menuAddOn.RestaurantId });
    }

    private static void ConfigurePaymentRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>().HasOne(payment => payment.PaymentMethod).WithMany().HasForeignKey(payment => payment.PaymentMethodId);
        modelBuilder.Entity<PaymentRefund>().HasOne(refund => refund.Payment).WithMany(payment => payment.Refunds).HasForeignKey(refund => refund.PaymentId);
        modelBuilder.Entity<PaymentTransaction>().HasOne(transaction => transaction.Payment).WithMany(payment => payment.Transactions).HasForeignKey(transaction => transaction.PaymentId);
    }

    private static void ConfigureFinancialRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RestaurantCommissionSetting>().HasOne(setting => setting.Restaurant).WithMany().HasForeignKey(setting => setting.RestaurantId);
        modelBuilder.Entity<CommissionTransaction>().HasOne(transaction => transaction.Restaurant).WithMany().HasForeignKey(transaction => transaction.RestaurantId);
        modelBuilder.Entity<Settlement>().HasOne(settlement => settlement.Restaurant).WithMany().HasForeignKey(settlement => settlement.RestaurantId);
        modelBuilder.Entity<Settlement>().HasOne(settlement => settlement.DeliveryPartner).WithMany().HasForeignKey(settlement => settlement.DeliveryPartnerId);
        modelBuilder.Entity<SettlementTransaction>().HasOne(transaction => transaction.Settlement).WithMany(settlement => settlement.Transactions).HasForeignKey(transaction => transaction.SettlementId);
    }

    private static void ConfigurePromotionRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Coupon>().HasOne(coupon => coupon.Restaurant).WithMany().HasForeignKey(coupon => coupon.RestaurantId);
        modelBuilder.Entity<CouponUsage>().HasOne(usage => usage.Coupon).WithMany().HasForeignKey(usage => usage.CouponId);
        modelBuilder.Entity<CouponUsage>().HasOne(usage => usage.Customer).WithMany().HasForeignKey(usage => usage.CustomerUserId);
        modelBuilder.Entity<PromotionItem>().HasOne(mapping => mapping.Promotion).WithMany(promotion => promotion.PromotionItems).HasForeignKey(mapping => mapping.PromotionId);
        modelBuilder.Entity<PromotionItem>().HasOne(mapping => mapping.Restaurant).WithMany().HasForeignKey(mapping => mapping.RestaurantId);
        modelBuilder.Entity<PromotionItem>().HasOne(mapping => mapping.MenuItem).WithMany().HasForeignKey(mapping => mapping.MenuItemId);
    }

    private static void ConfigureInventoryRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supplier>().HasAlternateKey(supplier => new { supplier.SupplierId, supplier.RestaurantId });
        modelBuilder.Entity<PurchaseOrder>().HasAlternateKey(order => new { order.PurchaseOrderId, order.RestaurantId });
        modelBuilder.Entity<Inventory>().HasOne(inventory => inventory.Restaurant).WithMany().HasForeignKey(inventory => inventory.RestaurantId);
        modelBuilder.Entity<Inventory>().HasOne(inventory => inventory.Ingredient).WithMany().HasForeignKey(inventory => inventory.IngredientId);
        modelBuilder.Entity<StockTransaction>().HasOne(transaction => transaction.Inventory).WithMany().HasForeignKey(transaction => transaction.InventoryId);
        modelBuilder.Entity<Supplier>().HasOne(supplier => supplier.Restaurant).WithMany().HasForeignKey(supplier => supplier.RestaurantId);
        modelBuilder.Entity<PurchaseOrder>().HasOne(order => order.Restaurant).WithMany().HasForeignKey(order => order.RestaurantId);
        modelBuilder.Entity<PurchaseOrder>().HasOne(order => order.Supplier).WithMany()
            .HasForeignKey(order => new { order.SupplierId, order.RestaurantId })
            .HasPrincipalKey(supplier => new { supplier.SupplierId, supplier.RestaurantId });
        modelBuilder.Entity<PurchaseOrderItem>().HasOne(item => item.PurchaseOrder).WithMany(order => order.Items).HasForeignKey(item => item.PurchaseOrderId);
        modelBuilder.Entity<PurchaseOrderItem>().HasOne(item => item.Ingredient).WithMany().HasForeignKey(item => item.IngredientId);
        modelBuilder.Entity<RecipeItem>().HasOne(recipe => recipe.MenuItem).WithMany().HasForeignKey(recipe => recipe.MenuItemId);
        modelBuilder.Entity<RecipeItem>().HasOne(recipe => recipe.Ingredient).WithMany().HasForeignKey(recipe => recipe.IngredientId);
    }

    private static void ConfigureReviewRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Review>().HasOne(review => review.Restaurant).WithMany().HasForeignKey(review => review.RestaurantId);
        modelBuilder.Entity<Review>().HasOne(review => review.Customer).WithMany().HasForeignKey(review => review.CustomerUserId);
        modelBuilder.Entity<ReviewImage>().HasOne(image => image.Review).WithMany(review => review.Images).HasForeignKey(image => image.ReviewId);
        modelBuilder.Entity<ReviewImage>().HasOne(image => image.FileAttachment).WithMany().HasForeignKey(image => image.FileAttachmentId);
        modelBuilder.Entity<ReviewResponse>().HasOne(response => response.Review).WithMany(review => review.Responses).HasForeignKey(response => response.ReviewId);
    }

    private static void ConfigureNotificationRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>().HasOne(notification => notification.User).WithMany().HasForeignKey(notification => notification.UserId);
        modelBuilder.Entity<Notification>().HasOne(notification => notification.NotificationTemplate).WithMany().HasForeignKey(notification => notification.NotificationTemplateId);
    }

    private static void ConfigureSupportRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SupportTicket>().HasOne(ticket => ticket.User).WithMany().HasForeignKey(ticket => ticket.UserId);
        modelBuilder.Entity<SupportMessage>().HasOne(message => message.SupportTicket).WithMany(ticket => ticket.Messages).HasForeignKey(message => message.SupportTicketId);
        modelBuilder.Entity<SupportMessage>().HasOne(message => message.Sender).WithMany().HasForeignKey(message => message.SenderUserId);
    }

    private static void ConfigureSystemRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>().HasOne(log => log.ActorUser).WithMany().HasForeignKey(log => log.ActorUserId);
        modelBuilder.Entity<FileAttachment>().HasOne(attachment => attachment.UploadedByUser).WithMany().HasForeignKey(attachment => attachment.UploadedByUserId);
    }

    private static void ConfigureAuditRelationships(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(entityType => typeof(IAuditableEntity).IsAssignableFrom(entityType.ClrType)))
        {
            modelBuilder.Entity(entityType.ClrType)
                .HasOne(typeof(User), null)
                .WithMany()
                .HasForeignKey(nameof(IAuditableEntity.CreatedBy))
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity(entityType.ClrType)
                .HasOne(typeof(User), null)
                .WithMany()
                .HasForeignKey(nameof(IAuditableEntity.UpdatedBy))
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    private static void ConfigureDefaultsAndPrecision(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var entityBuilder = modelBuilder.Entity(entityType.ClrType);
            foreach (var property in entityType.GetProperties())
            {
                var propertyBuilder = entityBuilder.Property(property.Name);
                var underlyingType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (underlyingType == typeof(decimal))
                {
                    propertyBuilder.HasPrecision(18, 2);
                    if (property.Name.EndsWith("Latitude", StringComparison.Ordinal)
                        || property.Name.EndsWith("Longitude", StringComparison.Ordinal))
                    {
                        propertyBuilder.HasPrecision(10, 7);
                    }
                    else if (property.Name == "AccuracyMeters")
                    {
                        propertyBuilder.HasPrecision(10, 2);
                    }
                    else if (property.Name == "QuantityOnHand"
                             || property.Name == "ReorderLevel"
                             || property.Name == "QuantityChange"
                             || property.Name == "QuantityOrdered"
                             || property.Name == "QuantityReceived"
                             || property.Name == "QuantityRequired"
                             || property.Name == "RadiusKilometers")
                    {
                        propertyBuilder.HasPrecision(18, 4);
                    }
                }
                if (underlyingType == typeof(Guid)
                    && property.Name.EndsWith("Guid", StringComparison.Ordinal)
                    && property.Name != "ReplacedByTokenGuid")
                {
                    propertyBuilder.HasDefaultValueSql("gen_random_uuid()");
                }
            }

            if (typeof(IAuditableEntity).IsAssignableFrom(entityType.ClrType))
            {
                entityBuilder.Property(nameof(IAuditableEntity.CreatedAt)).HasDefaultValueSql("CURRENT_TIMESTAMP");
            }
            if (entityType.FindProperty("IsActive") is not null)
            {
                entityBuilder.Property("IsActive").HasDefaultValue(true);
            }
            if (entityType.FindProperty("IsAvailable") is not null)
            {
                entityBuilder.Property("IsAvailable").HasDefaultValue(true);
            }
            if (entityType.FindProperty("IsRead") is not null)
            {
                entityBuilder.Property("IsRead").HasDefaultValue(false);
            }
            if (entityType.FindProperty("IsDeleted") is not null)
            {
                entityBuilder.Property("IsDeleted").HasDefaultValue(false);
            }
        }
    }

    private static void ConfigureIndexes(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties().Where(property =>
                         property.ClrType == typeof(Guid)
                         && property.Name.EndsWith("Guid", StringComparison.Ordinal)
                         && property.Name != "ReplacedByTokenGuid"))
            {
                modelBuilder.Entity(entityType.ClrType).HasIndex(property.Name).IsUnique();
            }
        }

        modelBuilder.Entity<User>().HasIndex(user => user.EmailId).IsUnique();
        modelBuilder.Entity<Role>().HasIndex(role => role.RoleName).IsUnique();
        modelBuilder.Entity<Permission>().HasIndex(permission => permission.Code).IsUnique();
        modelBuilder.Entity<UserRole>().HasIndex(userRole => new { userRole.UserId, userRole.RoleId }).IsUnique();
        modelBuilder.Entity<RolePermission>().HasIndex(mapping => new { mapping.RoleId, mapping.PermissionId }).IsUnique();
        modelBuilder.Entity<UserAddress>().HasIndex(address => address.UserId);
        modelBuilder.Entity<UserAddress>().HasIndex(address => address.UserId).IsUnique().HasFilter("\"IsDefault\" = TRUE");
        modelBuilder.Entity<UserSession>().HasIndex(session => new { session.UserId, session.ExpiresAt });

        modelBuilder.Entity<Restaurant>().HasIndex(restaurant => restaurant.Slug).IsUnique();
        modelBuilder.Entity<Restaurant>().HasIndex(restaurant => restaurant.UserId);
        modelBuilder.Entity<Restaurant>().HasIndex(restaurant => new { restaurant.UserId, restaurant.RegistrationStatus });
        modelBuilder.Entity<RestaurantStaff>().HasIndex(staff => new { staff.RestaurantId, staff.UserId }).IsUnique();
        modelBuilder.Entity<RestaurantOperatingHour>().HasIndex(hours => new { hours.RestaurantId, hours.DayOfWeek, hours.SegmentIndex }).IsUnique();
        modelBuilder.Entity<RestaurantHoliday>().HasIndex(holiday => new { holiday.RestaurantId, holiday.HolidayDate }).IsUnique();
        modelBuilder.Entity<RestaurantSetting>().HasIndex(setting => new { setting.RestaurantId, setting.SettingKey }).IsUnique();
        modelBuilder.Entity<RestaurantDocument>().HasIndex(document => new { document.RestaurantId, document.DocumentType, document.CreatedAt });
        modelBuilder.Entity<RestaurantApproval>().HasIndex(approval => new { approval.RestaurantId, approval.ReviewedAt });
        modelBuilder.Entity<RestaurantBankAccount>().HasIndex(account => new { account.RestaurantId, account.AccountNumber }).IsUnique();
        modelBuilder.Entity<RestaurantBankAccount>().HasIndex(account => account.RestaurantId).IsUnique().HasFilter("\"IsPrimary\" = TRUE");

        modelBuilder.Entity<MenuCategory>().HasIndex(category => new { category.RestaurantId, category.Name }).IsUnique();
        modelBuilder.Entity<MenuItem>().HasIndex(item => new { item.RestaurantId, item.MenuCategoryId, item.IsActive });
        modelBuilder.Entity<MenuItemImage>().HasIndex(image => new { image.MenuItemId, image.DisplayOrder });
        modelBuilder.Entity<MenuItemVariant>().HasIndex(variant => new { variant.MenuItemId, variant.Name }).IsUnique();
        modelBuilder.Entity<AddOnGroup>().HasIndex(group => new { group.RestaurantId, group.Name }).IsUnique();
        modelBuilder.Entity<AddOn>().HasIndex(addOn => new { addOn.RestaurantId, addOn.AddOnGroupId, addOn.Name }).IsUnique();
        modelBuilder.Entity<MenuItemAddOnGroup>().HasIndex(mapping => new { mapping.MenuItemId, mapping.AddOnGroupId }).IsUnique();
        modelBuilder.Entity<MenuItemAvailability>().HasIndex(availability => new { availability.MenuItemId, availability.RestaurantId, availability.DayOfWeek }).IsUnique();

        modelBuilder.Entity<Cart>().HasIndex(cart => new { cart.UserId, cart.Status });
        modelBuilder.Entity<Cart>().HasIndex(cart => new { cart.UserId, cart.RestaurantId }).IsUnique().HasFilter("\"Status\" = 'open'");
        modelBuilder.Entity<CartItem>().HasIndex(item => new { item.CartId, item.RestaurantId });
        modelBuilder.Entity<Payment>().HasIndex(payment => new { payment.OrderId, payment.AttemptNumber }).IsUnique();
        modelBuilder.Entity<PaymentRefund>().HasIndex(refund => new { refund.PaymentId, refund.CreatedAt });
        modelBuilder.Entity<PaymentTransaction>().HasIndex(transaction => new { transaction.PaymentId, transaction.ProcessedAt });
        modelBuilder.Entity<RestaurantCommissionSetting>().HasIndex(setting => new { setting.RestaurantId, setting.EffectiveFrom }).IsUnique();
        modelBuilder.Entity<CommissionConfiguration>().HasIndex(configuration => new { configuration.IsActive, configuration.EffectiveFrom });
        modelBuilder.Entity<CommissionTransaction>().HasIndex(transaction => transaction.OrderId).IsUnique();
        modelBuilder.Entity<Settlement>().HasIndex(settlement => new { settlement.RestaurantId, settlement.PeriodStart, settlement.PeriodEnd });
        modelBuilder.Entity<Settlement>().HasIndex(settlement => new { settlement.DeliveryPartnerId, settlement.PeriodStart, settlement.PeriodEnd });
        modelBuilder.Entity<SettlementTransaction>().HasIndex(transaction => new { transaction.SettlementId, transaction.ProcessedAt });

        modelBuilder.Entity<Coupon>().HasIndex(coupon => coupon.Code).IsUnique();
        modelBuilder.Entity<CouponUsage>().HasIndex(usage => new { usage.CouponId, usage.OrderId }).IsUnique();
        modelBuilder.Entity<CouponUsage>().HasIndex(usage => new { usage.CustomerUserId, usage.UsedAt });
        modelBuilder.Entity<PromotionItem>().HasIndex(mapping => new { mapping.PromotionId, mapping.RestaurantId }).IsUnique().HasFilter("\"RestaurantId\" IS NOT NULL");
        modelBuilder.Entity<PromotionItem>().HasIndex(mapping => new { mapping.PromotionId, mapping.MenuItemId }).IsUnique().HasFilter("\"MenuItemId\" IS NOT NULL");

        modelBuilder.Entity<Ingredient>().HasIndex(ingredient => ingredient.SKU).IsUnique().HasFilter("\"SKU\" IS NOT NULL");
        modelBuilder.Entity<Inventory>().HasIndex(inventory => new { inventory.RestaurantId, inventory.IngredientId }).IsUnique();
        modelBuilder.Entity<StockTransaction>().HasIndex(transaction => new { transaction.InventoryId, transaction.OccurredAt });
        modelBuilder.Entity<Supplier>().HasIndex(supplier => new { supplier.RestaurantId, supplier.Name }).IsUnique();
        modelBuilder.Entity<PurchaseOrder>().HasIndex(order => order.OrderNumber).IsUnique();
        modelBuilder.Entity<PurchaseOrder>().HasIndex(order => new { order.SupplierId, order.Status });
        modelBuilder.Entity<PurchaseOrderItem>().HasIndex(item => new { item.PurchaseOrderId, item.IngredientId }).IsUnique();
        modelBuilder.Entity<RecipeItem>().HasIndex(item => new { item.MenuItemId, item.IngredientId }).IsUnique();

        modelBuilder.Entity<Review>().HasIndex(review => review.OrderId).IsUnique();
        modelBuilder.Entity<Review>().HasIndex(review => new { review.RestaurantId, review.CreatedAt });
        modelBuilder.Entity<Review>().HasIndex(review => new { review.CustomerUserId, review.CreatedAt });
        modelBuilder.Entity<ReviewImage>().HasIndex(image => new { image.ReviewId, image.FileAttachmentId }).IsUnique();
        modelBuilder.Entity<ReviewResponse>().HasIndex(response => new { response.ReviewId, response.CreatedAt });

        modelBuilder.Entity<NotificationTemplate>().HasIndex(template => template.Code).IsUnique();
        modelBuilder.Entity<Notification>().HasIndex(notification => new { notification.UserId, notification.IsRead, notification.CreatedAt });
        modelBuilder.Entity<SupportTicket>().HasIndex(ticket => ticket.TicketNumber).IsUnique();
        modelBuilder.Entity<SupportTicket>().HasIndex(ticket => new { ticket.UserId, ticket.Status, ticket.CreatedAt });
        modelBuilder.Entity<SupportMessage>().HasIndex(message => new { message.SupportTicketId, message.CreatedAt });
        modelBuilder.Entity<AuditLog>().HasIndex(log => new { log.EntityName, log.EntityKey, log.OccurredAt });
        modelBuilder.Entity<AuditLog>().HasIndex(log => new { log.ActorUserId, log.OccurredAt });
        modelBuilder.Entity<ApplicationSetting>().HasIndex(setting => setting.SettingKey).IsUnique();
        modelBuilder.Entity<FileAttachment>().HasIndex(attachment => new { attachment.UploadedByUserId, attachment.CreatedAt });
    }

    private static void ConfigureChecks(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurant>().ToTable("Restaurants", table =>
        {
            table.HasCheckConstraint("CK_Restaurants_Latitude", "\"Latitude\" IS NULL OR (\"Latitude\" >= -90 AND \"Latitude\" <= 90)");
            table.HasCheckConstraint("CK_Restaurants_Longitude", "\"Longitude\" IS NULL OR (\"Longitude\" >= -180 AND \"Longitude\" <= 180)");
        });
        modelBuilder.Entity<RestaurantOperatingHour>().ToTable("RestaurantOperatingHours", table =>
        {
            table.HasCheckConstraint("CK_RestaurantOperatingHours_DayOfWeek", "\"DayOfWeek\" BETWEEN 0 AND 6");
            table.HasCheckConstraint("CK_RestaurantOperatingHours_SegmentIndex", "\"SegmentIndex\" >= 0");
            table.HasCheckConstraint("CK_RestaurantOperatingHours_Times", "\"IsClosed\" OR (\"OpensAt\" IS NOT NULL AND \"ClosesAt\" IS NOT NULL AND \"ClosesAt\" > \"OpensAt\")");
        });
        modelBuilder.Entity<MenuItem>().ToTable("MenuItems", table => table.HasCheckConstraint("CK_MenuItems_BasePrice", "\"BasePrice\" >= 0"));
        modelBuilder.Entity<MenuItemAvailability>().ToTable("MenuItemAvailability", table =>
        {
            table.HasCheckConstraint("CK_MenuItemAvailability_DayOfWeek", "\"DayOfWeek\" BETWEEN 0 AND 6");
            table.HasCheckConstraint("CK_MenuItemAvailability_Times", "\"AvailableFrom\" IS NULL OR \"AvailableUntil\" IS NULL OR \"AvailableUntil\" > \"AvailableFrom\"");
        });
        modelBuilder.Entity<AddOnGroup>().ToTable("AddOnGroups", table => table.HasCheckConstraint("CK_AddOnGroups_SelectionLimits", "\"MinimumSelections\" >= 0 AND \"MaximumSelections\" >= \"MinimumSelections\" AND (NOT \"IsRequired\" OR \"MinimumSelections\" > 0)"));
        modelBuilder.Entity<AddOn>().ToTable("AddOns", table => table.HasCheckConstraint("CK_AddOns_Price", "\"Price\" >= 0"));
        modelBuilder.Entity<CartItem>().ToTable("CartItems", table =>
        {
            table.HasCheckConstraint("CK_CartItems_Quantity", "\"Quantity\" > 0");
            table.HasCheckConstraint("CK_CartItems_UnitPrice", "\"UnitPriceAtAdd\" >= 0");
        });
        modelBuilder.Entity<CartItemAddOn>().ToTable("CartItemAddOns", table =>
        {
            table.HasCheckConstraint("CK_CartItemAddOns_Quantity", "\"Quantity\" > 0");
            table.HasCheckConstraint("CK_CartItemAddOns_UnitPrice", "\"UnitPriceAtAdd\" >= 0");
        });
        modelBuilder.Entity<Payment>().ToTable("Payments", table =>
        {
            table.HasCheckConstraint("CK_Payments_Amount", "\"Amount\" >= 0");
            table.HasCheckConstraint("CK_Payments_AttemptNumber", "\"AttemptNumber\" > 0");
        });
        modelBuilder.Entity<PaymentRefund>().ToTable("PaymentRefunds", table => table.HasCheckConstraint("CK_PaymentRefunds_Amount", "\"Amount\" > 0"));
        modelBuilder.Entity<PaymentTransaction>().ToTable("PaymentTransactions", table => table.HasCheckConstraint("CK_PaymentTransactions_Amount", "\"Amount\" >= 0"));
        modelBuilder.Entity<Coupon>().ToTable("Coupons", table =>
        {
            table.HasCheckConstraint("CK_Coupons_FundedBy", "\"FundedBy\" IN ('platform', 'restaurant')");
            table.HasCheckConstraint("CK_Coupons_FundingScope", "(\"FundedBy\" = 'platform' AND \"RestaurantId\" IS NULL) OR (\"FundedBy\" = 'restaurant' AND \"RestaurantId\" IS NOT NULL)");
            table.HasCheckConstraint("CK_Coupons_DiscountType", "\"DiscountType\" IN ('fixed', 'percentage')");
            table.HasCheckConstraint("CK_Coupons_DiscountValue", "\"DiscountValue\" > 0 AND (\"DiscountType\" <> 'percentage' OR \"DiscountValue\" <= 100)");
            table.HasCheckConstraint("CK_Coupons_Amounts", "\"MinimumOrderAmount\" >= 0 AND (\"MaximumDiscountAmount\" IS NULL OR \"MaximumDiscountAmount\" >= 0)");
            table.HasCheckConstraint("CK_Coupons_UsageLimits", "(\"MaximumUses\" IS NULL OR \"MaximumUses\" > 0) AND (\"MaximumUsesPerCustomer\" IS NULL OR \"MaximumUsesPerCustomer\" > 0)");
            table.HasCheckConstraint("CK_Coupons_Validity", "\"EndsAt\" IS NULL OR \"EndsAt\" > \"StartsAt\"");
        });
        modelBuilder.Entity<CouponUsage>().ToTable("CouponUsage", table => table.HasCheckConstraint("CK_CouponUsage_DiscountAmount", "\"DiscountAmount\" >= 0"));
        modelBuilder.Entity<Promotion>().ToTable("Promotions", table =>
        {
            table.HasCheckConstraint("CK_Promotions_FundedBy", "\"FundedBy\" IN ('platform', 'restaurant')");
            table.HasCheckConstraint("CK_Promotions_DiscountType", "\"DiscountType\" IN ('fixed', 'percentage')");
            table.HasCheckConstraint("CK_Promotions_DiscountValue", "\"DiscountValue\" > 0 AND (\"DiscountType\" <> 'percentage' OR \"DiscountValue\" <= 100)");
            table.HasCheckConstraint("CK_Promotions_Validity", "\"EndsAt\" IS NULL OR \"EndsAt\" > \"StartsAt\"");
        });
        modelBuilder.Entity<PromotionItem>().ToTable("PromotionItems", table => table.HasCheckConstraint("CK_PromotionItems_Target", "(\"RestaurantId\" IS NOT NULL AND \"MenuItemId\" IS NULL) OR (\"RestaurantId\" IS NULL AND \"MenuItemId\" IS NOT NULL)"));
        modelBuilder.Entity<Inventory>().ToTable("Inventory", table =>
        {
            table.HasCheckConstraint("CK_Inventory_QuantityOnHand", "\"QuantityOnHand\" >= 0");
            table.HasCheckConstraint("CK_Inventory_ReorderLevel", "\"ReorderLevel\" >= 0");
        });
        modelBuilder.Entity<StockTransaction>().ToTable("StockTransactions", table => table.HasCheckConstraint("CK_StockTransactions_QuantityChange", "\"QuantityChange\" <> 0"));
        modelBuilder.Entity<PurchaseOrder>().ToTable("PurchaseOrders", table => table.HasCheckConstraint("CK_PurchaseOrders_TotalAmount", "\"TotalAmount\" >= 0"));
        modelBuilder.Entity<PurchaseOrderItem>().ToTable("PurchaseOrderItems", table =>
        {
            table.HasCheckConstraint("CK_PurchaseOrderItems_Quantities", "\"QuantityOrdered\" > 0 AND \"QuantityReceived\" >= 0 AND \"QuantityReceived\" <= \"QuantityOrdered\"");
            table.HasCheckConstraint("CK_PurchaseOrderItems_UnitCost", "\"UnitCost\" >= 0");
        });
        modelBuilder.Entity<RecipeItem>().ToTable("RecipeItems", table => table.HasCheckConstraint("CK_RecipeItems_QuantityRequired", "\"QuantityRequired\" > 0"));
        modelBuilder.Entity<Review>().ToTable("Reviews", table =>
        {
            table.HasCheckConstraint("CK_Reviews_Rating", "\"Rating\" BETWEEN 1 AND 5");
            table.HasCheckConstraint("CK_Reviews_DeliveryRating", "\"DeliveryRating\" IS NULL OR \"DeliveryRating\" BETWEEN 1 AND 5");
        });
        modelBuilder.Entity<DeliveryPartnerAvailability>().ToTable("DeliveryPartnerAvailability", table =>
            table.HasCheckConstraint("CK_DeliveryPartnerAvailability_Period", "\"AvailableUntil\" IS NULL OR \"AvailableUntil\" > \"AvailableFrom\""));
        modelBuilder.Entity<CommissionConfiguration>().ToTable("CommissionConfigurations", table =>
        {
            table.HasCheckConstraint("CK_CommissionConfigurations_Period", "\"EffectiveUntil\" IS NULL OR \"EffectiveUntil\" > \"EffectiveFrom\"");
            table.HasCheckConstraint("CK_CommissionConfigurations_Percentage", "\"CommissionPercentage\" >= 0 AND \"CommissionPercentage\" <= 100");
        });
        modelBuilder.Entity<RestaurantCommissionSetting>().ToTable("RestaurantCommissionSettings", table =>
        {
            table.HasCheckConstraint("CK_RestaurantCommissionSettings_Period", "\"EffectiveUntil\" IS NULL OR \"EffectiveUntil\" > \"EffectiveFrom\"");
            table.HasCheckConstraint("CK_RestaurantCommissionSettings_Percentage", "\"CommissionPercentage\" >= 0 AND \"CommissionPercentage\" <= 100");
        });
        modelBuilder.Entity<CommissionTransaction>().ToTable("CommissionTransactions", table =>
        {
            table.HasCheckConstraint("CK_CommissionTransactions_Percentage", "\"CommissionPercentageSnapshot\" >= 0 AND \"CommissionPercentageSnapshot\" <= 100");
            table.HasCheckConstraint("CK_CommissionTransactions_Amounts", "\"CommissionableAmount\" >= 0 AND \"CommissionAmount\" >= 0 AND \"RestaurantPayableAmount\" >= 0");
        });
        modelBuilder.Entity<Settlement>().ToTable("Settlements", table =>
        {
            table.HasCheckConstraint("CK_Settlements_OneBeneficiary", "(\"RestaurantId\" IS NOT NULL AND \"DeliveryPartnerId\" IS NULL) OR (\"RestaurantId\" IS NULL AND \"DeliveryPartnerId\" IS NOT NULL)");
            table.HasCheckConstraint("CK_Settlements_Period", "\"PeriodEnd\" >= \"PeriodStart\"");
            table.HasCheckConstraint("CK_Settlements_Amount", "\"Amount\" >= 0");
        });
        modelBuilder.Entity<SettlementTransaction>().ToTable("SettlementTransactions", table =>
            table.HasCheckConstraint("CK_SettlementTransactions_Amount", "\"Amount\" >= 0"));
        modelBuilder.Entity<FileAttachment>().ToTable("FileAttachments", table => table.HasCheckConstraint("CK_FileAttachments_SizeBytes", "\"SizeBytes\" >= 0"));
    }

    private static void ConfigureTableDescriptions(ModelBuilder modelBuilder)
    {
        var descriptions = new Dictionary<Type, string>
        {
            [typeof(Role)] = "System role available to users.",
            [typeof(UserRole)] = "User-to-role assignment.",
            [typeof(Permission)] = "Permission definition available to roles.",
            [typeof(RolePermission)] = "Role-to-permission mapping.",
            [typeof(UserAddress)] = "Saved delivery address owned by a user.",
            [typeof(UserSession)] = "Authenticated user session and device state.",
            [typeof(Restaurant)] = "Restaurant tenant profile and account-level operating defaults.",
            [typeof(RestaurantStaff)] = "User membership and role assignment for a restaurant.",
            [typeof(RestaurantOperatingHour)] = "Weekly opening schedule segments for a restaurant.",
            [typeof(RestaurantHoliday)] = "Restaurant-level holiday closures or special opening hours.",
            [typeof(RestaurantSetting)] = "Restaurant-specific configuration values.",
            [typeof(RestaurantDocument)] = "Restaurant registration and verification documents.",
            [typeof(RestaurantApproval)] = "Restaurant approval and review history.",
            [typeof(RestaurantBankAccount)] = "Restaurant settlement bank account details and verification state.",
            [typeof(MenuCategory)] = "Restaurant menu category and its display order.",
            [typeof(MenuItem)] = "Sellable menu item, food type, base price, and availability state.",
            [typeof(MenuItemImage)] = "Menu item image metadata linked to a stored file attachment.",
            [typeof(MenuItemVariant)] = "Selectable menu item variant and its price adjustment.",
            [typeof(AddOnGroup)] = "Restaurant add-on selection group and selection limits.",
            [typeof(AddOn)] = "Selectable add-on, belonging to an add-on group, and its price.",
            [typeof(MenuItemAddOnGroup)] = "Junction mapping between menu items and selectable add-on groups.",
            [typeof(MenuItemAvailability)] = "Weekly availability window for a restaurant menu item.",
            [typeof(Cart)] = "Customer cart history scoped to a restaurant.",
            [typeof(CartItem)] = "Menu item and optional variant selected in a cart, including its current price.",
            [typeof(CartItemAddOn)] = "Add-on selection and current price attached to a cart item.",
            [typeof(Order)] = "Customer order for one restaurant, delivery-address snapshot, and totals.",
            [typeof(OrderItem)] = "Order line with immutable item, variant, food-type, and price snapshots.",
            [typeof(OrderItemAddOn)] = "Order add-on line with immutable add-on name and price snapshots.",
            [typeof(OrderStatusHistory)] = "Append-only record of order status transitions.",
            [typeof(OrderNote)] = "Customer-service or internal note attached to an order.",
            [typeof(OrderCancellation)] = "Cancellation request and outcome for an order.",
            [typeof(Payment)] = "Payment attempt against an order using a payment method.",
            [typeof(PaymentMethod)] = "Supported payment provider and method configuration.",
            [typeof(PaymentRefund)] = "Full or partial refund issued against a payment.",
            [typeof(PaymentTransaction)] = "Provider transaction and response history for a payment.",
            [typeof(CommissionConfiguration)] = "Platform-wide commission rate and effective period.",
            [typeof(RestaurantCommissionSetting)] = "Restaurant-specific commission override and effective period.",
            [typeof(CommissionTransaction)] = "Order-level commission and restaurant payable snapshot.",
            [typeof(Settlement)] = "Restaurant or delivery-partner settlement record.",
            [typeof(SettlementTransaction)] = "Payout transaction history for a settlement.",
            [typeof(DeliveryPartner)] = "Delivery-partner profile associated one-to-one with a user.",
            [typeof(DeliveryAssignment)] = "Assignment attempt linking an order to a delivery partner.",
            [typeof(DeliveryTracking)] = "Timestamped GPS and status updates for a delivery assignment.",
            [typeof(DeliveryPartnerDocument)] = "Delivery-partner verification documents.",
            [typeof(DeliveryPartnerAvailability)] = "Delivery-partner availability windows.",
            [typeof(DeliveryPartnerStatusHistory)] = "Delivery-partner registration and availability status history.",
            [typeof(DeliveryPartnerBankAccount)] = "Delivery-partner payout bank account details and verification state.",
            [typeof(DeliveryZone)] = "Restaurant delivery coverage area.",
            [typeof(DeliveryCharge)] = "Time-bounded delivery pricing rules for a delivery zone.",
            [typeof(Coupon)] = "Coupon code, eligibility period, usage limits, and discount terms.",
            [typeof(CouponUsage)] = "Customer and order record of a coupon redemption.",
            [typeof(Promotion)] = "Time-bounded restaurant or menu-item promotion and discount terms.",
            [typeof(PromotionItem)] = "Junction mapping a promotion to a restaurant or menu item.",
            [typeof(Ingredient)] = "Ingredient definition and its unit of measure.",
            [typeof(Inventory)] = "On-hand ingredient quantity and reorder threshold for a restaurant.",
            [typeof(StockTransaction)] = "Signed inventory adjustment or movement history.",
            [typeof(Supplier)] = "Restaurant supplier contact and active status.",
            [typeof(PurchaseOrder)] = "Supplier purchase order for a restaurant.",
            [typeof(PurchaseOrderItem)] = "Ingredient, ordered and received quantities, and cost for a purchase order.",
            [typeof(RecipeItem)] = "Ingredient quantity and unit required by a menu item.",
            [typeof(Review)] = "Customer rating and comment for a uniquely reviewed order.",
            [typeof(ReviewImage)] = "Image attachment associated with a customer review.",
            [typeof(ReviewResponse)] = "Restaurant or support response to a customer review.",
            [typeof(Notification)] = "User notification content and read state.",
            [typeof(NotificationTemplate)] = "Reusable notification subject and body template.",
            [typeof(SupportTicket)] = "Customer support request, owner, priority, and status.",
            [typeof(SupportMessage)] = "Support conversation message and its sender.",
            [typeof(AuditLog)] = "Actor, action, entity, and before/after values for an audited change.",
            [typeof(ApplicationSetting)] = "Application-wide configuration values.",
            [typeof(FileAttachment)] = "Uploaded file metadata and storage location."
        };

        foreach (var (entityType, description) in descriptions)
        {
            modelBuilder.Entity(entityType).ToTable(table => table.HasComment(description));
        }
    }

    private static void ConfigureDeleteBehavior(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(entityType => entityType.ClrType.Namespace?.StartsWith("Eato.Api.DataContexts.DataModels.", StringComparison.Ordinal) == true
                                          && !entityType.ClrType.Namespace.EndsWith(".User", StringComparison.Ordinal)))
        {
            foreach (var foreignKey in entityType.GetForeignKeys())
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
