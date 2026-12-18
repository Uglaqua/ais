using Model;
using System.Collections.Generic;

namespace DataLayer
{
    public interface IRepository<T>
        where T : class, IDomainObject
    {   /// <summary>
        /// возращает список обектов
        /// </summary>
        /// <returns>список обектов (IEnumerable<T>).</returns>
        IEnumerable<T> GetList();
        /// <summary>
        /// возращает объект
        /// </summary>
        /// <param name="id">ID запис</param>
        /// <returns>true — объект типа T</returns>
        T Get(int id);
        /// <summary>
        /// создает объект
        /// </summary>
        /// <param name="item">объект для создания</param>
        void Create(T item);
        /// <summary>
        /// обновяет данные объекта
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