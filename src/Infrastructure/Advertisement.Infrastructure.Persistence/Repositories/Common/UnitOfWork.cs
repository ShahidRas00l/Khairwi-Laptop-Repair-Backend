using Advertisement.Application.Contracts.Persistence;
using AutoMapper;

namespace Advertisement.Infrastructure.Persistence.Repositories.Common;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _db;

    public IUserRefreshTokenRepository UserRefreshTokenRepository { get; }
    public IUserRepository UserRepository { get; }
    public ISupplierRepository SupplierRepository { get; }
    public IBrandRepository BrandRepository { get; }
    public IRoleRepository RoleRepository { get; }
    public IProductRepository ProductRepository { get; }
    public IDefaultProductSettingRepository DefaultProductSettingRepository { get; }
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
    public IProductStockRepository ProductStockRepository { get; }
    public IOrderPaymentMethodLogRepository OrderPaymentMethodLogRepository { get; }
    public IDeviceLogRepository DeviceLogRepository { get; }
    public IProductVariantRepository ProductVariantRepository { get; }
    public IModelRepository ModelRepository { get; }
    public IColorRepository ColorRepository { get; }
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

    public UnitOfWork(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        UserRefreshTokenRepository = new UserRefreshTokenRepository(_db);
        UserRepository = new UserRepository(_db, mapper);
        SupplierRepository = new SupplierRepository(_db, mapper);
        BrandRepository = new BrandRepository(_db);
        RoleRepository = new RoleRepository(_db);
        ProductRepository = new ProductRepository(_db, mapper);
        DefaultProductSettingRepository = new DefaultProductSettingRepository(_db);
        TransactionCategoryRepository = new TransactionCategoryRepository(_db);
        TransactionRepository = new TransactionRepository(_db, mapper);
        CategoryRepository = new CategoryRepository(_db);
        OrderRepository = new OrderRepository(_db, mapper);
        ActivityRepository = new ActivityRepository(_db, mapper);
        WalkInPurchaseRepository = new WalkInPurchaseRepository(_db, mapper);
        ReturnRepository = new ReturnRepository(_db, mapper);
        ReturnItemRepository = new ReturnItemRepository(_db);
        StoreRepository = new StoreRepository(_db, mapper);
        PaidOutRepository = new PaidOutRepository(_db, mapper);
        CaseSeriesRepository = new CaseSeriesRepository(_db,mapper);
        CaseTypeRepository = new CaseTypeRepository(_db,mapper);
        StockAdjustmentRepository = new StockAdjustmentRepository(_db, mapper);
        UserPermissionRepository = new UserPermissionRepository(_db);
        PermissionRepository = new PermissionRepository(_db);
        ProductStockRepository = new ProductStockRepository(_db);
        OrderPaymentMethodLogRepository = new OrderPaymentMethodLogRepository(_db);
        DeviceLogRepository = new DeviceLogRepository(_db);
        ProductVariantRepository = new ProductVariantRepository(_db);
        ModelRepository = new ModelRepository(_db);
        ColorRepository = new ColorRepository(_db);
        ApplicationApkRepository = new ApplicationApkRepository(_db);
        CustomerRepository = new CustomerRepository(_db, mapper);
        CustomerDeviceRepository = new CustomerDeviceRepository(_db, mapper);
        StoreDeviceRepository = new StoreDeviceRepository(_db, mapper);
        StoreTerminalRepository = new StoreTerminalRepository(_db);
        CustomerDeviceStatusLogRepository = new CustomerDeviceStatusLogRepository(_db, mapper);
        WalkInPurchaseTransferLogRepository = new WalkInPurchaseTransferLogRepository(_db);
        BookRepairRepository = new BookRepairRepository(_db, mapper);
        CurrencyRepository = new CurrencyRepository(_db);
        QuickFixRepository = new QuickFixRepository(_db);
        CustomerQueryRepository = new CustomerQueryRepository(_db);
        PortalRepository = new PortalRepository(_db, mapper);
        EndUserRepository = new EndUserRepository(_db);
        PortalContentRepository = new PortalContentRepository(_db);
    }

    public Task CommitAsync()
    {
        return _db.SaveChangesAsync();
    }

    public ValueTask RollBackAsync()
    {
        return _db.DisposeAsync();
    }
}