using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    public interface IStepBusinessService
    {
        /// <summary>
        /// возвращает все записи
        /// </summary>
        List<StepRecord> GetAll();

        /// <summary>
        /// возвращает записи по убыванию количества шагов
        /// </summary>
        List<StepRecord> TopSteps();

        /// <summary>
        /// вычисляет среднее количество шагов
        /// </summary>
        /// <returns>среднее количество шагов или 0, если записей нет</returns>
        double AverageSteps();

        /// <summary>
        /// вычисляет общую дистанцию
        /// </summary>
        /// <returns>суммарное расстояние в километрах</returns>
        double TotalDistance();
    }
}
