using Model;
using DataLayer;
using System.Collections.Generic;

namespace BusinessLogical
{
    public class StepCrudService : IStepCrudService
    {
        private readonly IRepository<StepRecord> _repository;

        public StepCrudService(IRepository<StepRecord> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// добавляет новую запись
        /// </summary>
        /// <param name="id">ID записи</param>
        /// <param name="date">дата записи</param>
        /// <param name="steps">количество пройденных шагов</param>
        /// <param name="distance">пройденное расстояние в км</param>
        /// <param name="calories">количество потраченных калорий</param>
        public void AddRecord(int id, string date, int steps, double distance, double calories)
        {
            StepRecord record = new StepRecord()
            {
                Id = id,
                Date = date,
                Steps = steps,
                Distance = distance,
                Calories = calories
            };

            _repository.Create(record);
        }

        /// <summary>
        /// проверяет существование записи по ID
        /// </summary>
        /// <param name="id">ID проверяемой записи</param>
        /// <returns>true - если запись существует, иначе false</returns>

        public bool SearchRecord(int id)
        {
            return _repository.Get(id) != null;
        }

        /// <summary>
        /// удаляет запись по ID
        /// </summary>
        /// <param name="id">ID удаляемой записи</param>
        public void RemoveRecord(int id)
        {
            _repository.Delete(id);
        }

        /// <summary>
        /// изменяет данные существующей записи
        /// </summary>
        /// <param name="id">ID изменяемой записи</param>
        /// <param name="date">новая дата записи</param>
        /// <param name="steps">новое количество шагов</param>
        /// <param name="distance">новое пройденное расстояние в км</param>
        /// <param name="calories">новое количество потраченных калорий</param>
        public void UpdateRecord(int id, string date, int steps, double distance, double calories)
        {
            StepRecord record = new StepRecord
            {
                Id = id,
                Date = date,
                Steps = steps,
                Distance = distance,
                Calories = calories
            };
            _repository.Update(record);
        }
    }
}
