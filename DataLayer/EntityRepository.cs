using Model;
using System.Collections.Generic;

namespace DataLayer
{
    /// <summary>
    /// реализует операции с помощью Entity Framework
    /// </summary>
    /// <typeparam name="T">тип сущности, с которой работает репозиторий</typeparam>
    public class EntityRepository<T> :
        IRepository<T>, System.IDisposable where T : class, IDomainObject
    {
        /// <summary>
        /// контекст для взаимодействия с бд
        /// </summary>
        private readonly StepDbContext _stepDbContext;

        /// <summary>
        /// создаёт репозиторий и инициализирует контекст бд
        /// </summary>
        public EntityRepository()
        {
            _stepDbContext = new StepDbContext();
        }

        /// <summary>
        /// находит запись по ID
        /// </summary>
        /// <param name="id">ID записи</param>
        /// <returns>найденный объект или null (если запись отсутствует)</returns>
        public T Get(int id)
        {
            T entity = _stepDbContext.Set<T>().Find(id);
            return entity;
        }

        /// <summary>
        /// получает все записи 
        /// </summary>
        /// <returns>коллекция объектов типа T</returns>
        public IEnumerable<T> GetList()
        {
            return _stepDbContext.Set<T>();
        }

        /// <summary>
        /// добавляет новую сущность в бд
        /// </summary>
        /// <param name="obj"></param>
        public void Create(T obj)
        {
            _stepDbContext.Set<T>().Add(obj);
            _stepDbContext.SaveChanges();
        }

        /// <summary>
        /// удаляет сущность по 
        /// </summary>
        /// <param name="id">ID удаляемой записи</param>
        public void Delete(int id)
        {
            T entity = _stepDbContext.Set<T>().Find(id);
            if (entity != null)
            {
                _stepDbContext.Set<T>().Remove(entity);
                _stepDbContext.SaveChanges();
            }
        }

        /// <summary>
        /// обновляет данные 
        /// </summary>
        /// <param name="obj">объект с обновлёнными данными</param>
        public void Update(T obj)
        {
            var Updating = _stepDbContext.Set<T>().Find(obj.Id);
            if (Updating != null)
            {
                _stepDbContext.Entry(Updating).CurrentValues.SetValues(obj);
                _stepDbContext.SaveChanges();
            }
        }

        /// <summary>
        /// сохраняет изменения выполненные через контекст бд
        /// </summary>
        public void Save()
        {
            _stepDbContext.SaveChanges();
        }

        /// <summary>
        /// освобождает ресурсы контекста бд
        /// </summary>
        public void Dispose()
        {
            _stepDbContext?.Dispose();
        }
    }
}
