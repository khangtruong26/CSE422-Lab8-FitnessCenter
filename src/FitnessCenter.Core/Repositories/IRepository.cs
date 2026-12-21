using FitnessCenter.Core.Domain;

namespace FitnessCenter.Core.Repositories;

public interface IRepository<T> where T : EntityBase
{
    IReadOnlyList<T> GetAll();
    T? GetById(Guid id);
    void Add(T entity);
    void Update(T entity);
    bool Delete(Guid id);
}
