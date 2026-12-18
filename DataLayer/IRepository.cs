using Model;
using System.Collections.Generic;

namespace DataLayer
{
    public interface IRepository<T>
        where T : class, IDomainObject
    {
        /// <summary>
        /// возвращает список объектов
        /// </summary>
        /// <returns>список объектов (IEnumerable<T>).</returns>
        IEnumerable<T> GetList();
        /// <summary>
        /// возвращает объект
        /// </summary>
        /// <param name="id">ID записи</param>
        /// <returns>Объект типа T или null</returns>
        T Get(int id);
        /// <summary>
        /// создает объект
        /// </summary>
        /// <param name="item">объект для создания</param>
        void Create(T item);
        /// <summary>
        /// обновляет данные объекта
        /// </summary>
        /// <param name="item">объект для обновления</param>
        void Update(T item);
        /// <summary>
        /// удаляет объект
        /// </summary>
        /// <param name="id">ID объекта для удаления</param>
        void Delete(int id);
    }
}
