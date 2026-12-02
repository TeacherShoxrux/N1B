using System.Reflection;
using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    // Core & Settings
    public DbSet<AddonSetting> AddonSettings => Set<AddonSetting>();
    public DbSet<AiSetting> AiSettings => Set<AiSetting>();
    public DbSet<BusinessSetting> BusinessSettings => Set<BusinessSetting>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<LoginSetup> LoginSetups => Set<LoginSetup>();
    public DbSet<SocialMedia> SocialMedias => Set<SocialMedia>();
    public DbSet<SoftCredential> SoftCredentials => Set<SoftCredential>();
    public DbSet<Translation> Translations => Set<Translation>();
    public DbSet<WeightSetting> WeightSettings => Set<WeightSetting>();

    // Users, Admins & Auth
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<AdminRole> AdminRoles => Set<AdminRole>();
    public DbSet<User> Users => Set<User>();
    public DbSet<GuestUser> GuestUsers => Set<GuestUser>();
    public DbSet<CustomerAddress> CustomerAddresses => Set<CustomerAddress>();
    public DbSet<RegisterDevice> RegisterDevices => Set<RegisterDevice>();
    public DbSet<EmailVerification> EmailVerifications => Set<EmailVerification>();
    public DbSet<PhoneVerification> PhoneVerifications => Set<PhoneVerification>();
    public DbSet<PasswordReset> PasswordResets => Set<PasswordReset>();

    // OAuth
    public DbSet<OauthAccessToken> OauthAccessTokens => Set<OauthAccessToken>();
    public DbSet<OauthAuthCode> OauthAuthCodes => Set<OauthAuthCode>();
    public DbSet<OauthClient> OauthClients => Set<OauthClient>();
    public DbSet<OauthPersonalAccessClient> OauthPersonalAccessClients => Set<OauthPersonalAccessClient>();
    public DbSet<OauthRefreshToken> OauthRefreshTokens => Set<OauthRefreshToken>();

    // Catalog, Products & Marketing
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<CategoryDiscount> CategoryDiscounts => Set<CategoryDiscount>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductAttribute> ProductAttributes => Set<ProductAttribute>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<ProductTag> ProductTags => Set<ProductTag>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<FlashDeal> FlashDeals => Set<FlashDeal>();
    public DbSet<FlashDealProduct> FlashDealProducts => Set<FlashDealProduct>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Wishlist> Wishlists => Set<Wishlist>();
    public DbSet<FavoriteProduct> FavoriteProducts => Set<FavoriteProduct>();
    public DbSet<VisitedProduct> VisitedProducts => Set<VisitedProduct>();
    public DbSet<Newsletter> Newsletters => Set<Newsletter>();
    public DbSet<Notification> Notifications => Set<Notification>();

    // Orders & Delivery
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<OrderArea> OrderAreas => Set<OrderArea>();
    public DbSet<OrderChangeAmount> OrderChangeAmounts => Set<OrderChangeAmount>();
    public DbSet<OrderDeliveryHistory> OrderDeliveryHistories => Set<OrderDeliveryHistory>();
    public DbSet<OrderImage> OrderImages => Set<OrderImage>();
    public DbSet<OrderPartialPayment> OrderPartialPayments => Set<OrderPartialPayment>();
    public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();
    public DbSet<DeliveryChargeSetup> DeliveryChargeSetups => Set<DeliveryChargeSetup>();
    public DbSet<DeliveryChargeByArea> DeliveryChargeByAreas => Set<DeliveryChargeByArea>();
    public DbSet<DeliveryMan> DeliveryMen => Set<DeliveryMan>();
    public DbSet<DeliveryHistory> DeliveryHistories => Set<DeliveryHistory>();
    public DbSet<TrackDeliveryman> TrackDeliverymen => Set<TrackDeliveryman>();
    public DbSet<DmReview> DmReviews => Set<DmReview>();

    // Payments, Wallet & Loyalty
    public DbSet<PaymentRequest> PaymentRequests => Set<PaymentRequest>();
    public DbSet<OfflinePayment> OfflinePayments => Set<OfflinePayment>();
    public DbSet<OfflinePaymentMethod> OfflinePaymentMethods => Set<OfflinePaymentMethod>();
    public DbSet<WalletBonus> WalletBonuses => Set<WalletBonus>();
    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();
    public DbSet<LoyaltyTransaction> LoyaltyTransactions => Set<LoyaltyTransaction>();

    // Chat & Search Analytics
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<DcConversation> DcConversations => Set<DcConversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<RecentSearch> RecentSearches => Set<RecentSearch>();
    public DbSet<SearchedCategory> SearchedCategories => Set<SearchedCategory>();
    public DbSet<SearchedData> SearchedData => Set<SearchedData>();
    public DbSet<SearchedKeywordCount> SearchedKeywordCounts => Set<SearchedKeywordCount>();
    public DbSet<SearchedKeywordUser> SearchedKeywordUsers => Set<SearchedKeywordUser>();
    public DbSet<SearchedProduct> SearchedProducts => Set<SearchedProduct>();
    public DbSet<CategorySearchedByUser> CategorySearchedByUsers => Set<CategorySearchedByUser>();
    public DbSet<ProductSearchedByUser> ProductSearchedByUsers => Set<ProductSearchedByUser>();
    public DbSet<FailedJob> FailedJobs => Set<FailedJob>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}