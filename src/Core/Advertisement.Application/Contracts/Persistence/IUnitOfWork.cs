namespace Advertisement.Application.Contracts.Persistence;

public interface IUnitOfWork
{
    public IUserRefreshTokenRepository UserRefreshTokenRepository { get; }
    public IUserRepository UserRepository { get; }
    public ISupplierRepository SupplierRepository { get; }
    public IBrandRepository BrandRepository { get; }
    public IRoleRepository RoleRepository { get; }
    public IProductRepository ProductRepository { get; }
    public IDefaultProductSettingRepository DefaultProductSettingRepository { get; }
    public IProductStockRepository ProductStockRepository { get; }
    public ITransactionCategoryRepository TransactionCategoryRepository { get; }
    public ITransactionRepository TransactionRepository { get; }
    public IOrderRepository OrderRepository { get; }
    public IActivityRepository ActivityRepository { get; }
    public ICategoryRepository CategoryRepository { get; }
    public IWalkInPurchaseRepository WalkInPurchaseRepository { get; }
    public IReturnRepository ReturnRepository { get; }
    public IReturnItemRepository ReturnItemRepository { get; }
    public IPaidOutRepository PaidOutRepository { get; }
    public IStoreRepository StoreRepository { get; }
    public ICaseSeriesRepository CaseSeriesRepository { get; }
    public ICaseTypeRepository CaseTypeRepository { get; }
    public IStockAdjustmentRepository StockAdjustmentRepository { get; }
    public IUserPermissionRepository UserPermissionRepository { get; }
    public IPermissionRepository PermissionRepository { get; }
    public IOrderPaymentMethodLogRepository OrderPaymentMethodLogRepository { get; }
    public IDeviceLogRepository DeviceLogRepository { get; }
    public IColorRepository ColorRepository { get; }
    public IModelRepository ModelRepository { get; }
    public IProductVariantRepository ProductVariantRepository { get; }
    public IApplicationApkRepository ApplicationApkRepository { get; }
    public ICustomerRepository CustomerRepository { get; }
    public ICustomerDeviceRepository CustomerDeviceRepository { get; }
    public IStoreDeviceRepository StoreDeviceRepository { get; }
    public IStoreTerminalRepository StoreTerminalRepository { get; }
    public ICustomerDeviceStatusLogRepository CustomerDeviceStatusLogRepository { get; }
    public IWalkInPurchaseTransferLogRepository WalkInPurchaseTransferLogRepository { get; }
    public IBookRepairRepository BookRepairRepository { get; }
    public ICurrencyRepository CurrencyRepository { get; }
    public IQuickFixRepository QuickFixRepository { get; }
    public ICustomerQueryRepository CustomerQueryRepository { get; }
    public IPortalRepository PortalRepository { get; }
    public IEndUserRepository EndUserRepository { get; }
    public IPortalContentRepository PortalContentRepository { get; }
    Task CommitAsync();
    ValueTask RollBackAsync();
}