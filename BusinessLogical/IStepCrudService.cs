
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    public interface IStepCrudService
    {
        /// <summary>
        /// Добавляет новую запись о шагах
        /// </summary>
        /// <param name="id">Номер записи</param>
        /// <param name="date">Дата записи</param>
        /// <param name="steps">Количество шагов</param>
        /// <param name="distance">Пройденное расстояние в км</param>
        /// <param name="calories">Количество потраченных калорий</param>
        void AddRecord(int id, string date, int steps, double distance, double calories);

        /// <summary>
        /// Изменяет существующую запись о шага
        /// </summary>
        /// <param name="id">Номер изменяемой записи</param>
        /// <param name="date">Новая дата записи</param>
        /// <param name="steps">Новое количество шагов</param>
        /// <param name="distance">Новое расстояние в км</param>
        /// <param name="calories">Новое количество потраченных калорий</param>
        void UpdateRecord(int id, string date, int steps, double distance, double calories);

        /// <summary>
        /// Удаляет запись по её номеру
        /// </summary>
        /// <param name="id">Номер удаляемой записи</param>
        void RemoveRecord(int id);

        /// <summary>
        /// Проверяет существование записи по её номеру
        /// </summary>
        /// <param name="id">Номер записи для поиска</param>
        /// <returns>true, если запись найдена, иначе false</returns>
        bool SearchRecord(int id);
    }
}
