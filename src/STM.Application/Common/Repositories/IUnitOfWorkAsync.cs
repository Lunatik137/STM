

namespace STM.Application.Common.Repositories
{
    public interface IUnitOfWorkAsync : IDisposable
    {
        IFileRepository Files { get; }
        IProductRepository Products { get; }
        IProductAttributeRepository ProductAttributes { get; }
        void Begin();
        void Commit();
        void Rollback();
    }
}
