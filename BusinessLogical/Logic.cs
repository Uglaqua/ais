using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    public class Logic
    {
        private List<StepRecord> records = new List<StepRecord>();

        /// <summary>
        /// добавляет новую запись
        /// </summary>

        public void AddRecord(
            int id,
            string date,
            int steps,
            double distance,
            double calories)
        {
            StepRecord record = new StepRecord()
            {
                Id = id,
                Date = date,
                Steps = steps,
                Distance = distance,
                Calories = calories
            };

            records.Add(record);
        }

        /// <summary>
        /// возвращает все записи
        /// </summary>
        public List<StepRecord> GetAll()
        {
            return new List<StepRecord>(records);
        }

        /// <summary>
        /// проверка существования записи
        /// </summary>

        public bool SearchRecord(int id)
        {
            foreach (StepRecord record in records)
            {
                if (record.Id == id)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// удаление записи
        /// </summary>
        public void RemoveRecord(int id)
        {
            for (int i = 0; i < records.Count; i++)
            {
                if (records[i].Id == id)
                {
                    records.RemoveAt(i);
                    return;
                }
            }
        }

        /// <summary>
        /// изменение записи
        /// </summary>
        public void UpdateRecord(
            int id,
            string date,
            int steps,
            double distance,
            double calories)
        {
            foreach (StepRecord record in records)
            {
                if (record.Id == id)
                {
                    record.Date = date;
                    record.Steps = steps;
                    record.Distance = distance;
                    record.Calories = calories;

                    return;
                }
            }
        }
        /// <summary>
        /// возвращает записи, от большего кол-ва шагов к меньшему.
        /// </summary>
        public List<StepRecord> TopSteps()
        {
            return records.OrderByDescending(record => record.Steps).ToList();
        }

        /// <summary>
        /// вычисляет среднее кол-во шагов за все дни
        /// </summary>
        public double AverageSteps()
        {
            if (records.Count == 0)
            {
                return 0;
            }

            double totalSteps = 0;

            foreach (StepRecord record in records)
            {
                totalSteps += record.Steps;
            }

            return totalSteps / records.Count;
        }
        /// <summary>
        /// Подсчитывает общую пройденную дистанцию за все записи.
        /// </summary>
        public double TotalDistance()
        {
            double total = 0;

            foreach (StepRecord record in records)
            {
                total += record.Distance;
            }

            return total;
        }

    }

}