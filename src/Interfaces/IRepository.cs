using System.Collections.Generic;

namespace Nove.Interfaces
{
    /// <summary>Abstraction every entity repository implements (abstraction + polymorphism).</summary>
    public interface IRepository<T> where T : class
    {
        IList<T> GetAll();
        T GetById(int id);
        int Add(T entity);
        bool Update(T entity);
        bool Delete(int id);
    }
}
