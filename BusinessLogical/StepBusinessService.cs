using DataLayer;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    public class StepBusinessService : IStepBusinessService
    {
        private readonly IRepository<StepRecord> _repository;

        public StepBusinessService(IRepository<StepRecord> repository)
        {  _repository = repository; }

        public List<StepRecord> GetAll()
        {
            return _repository.GetList().ToList();
        }

        public List<StepRecord> TopSteps()
        {
            return _repository.GetList().OrderByDescending(record => record.Steps).ToList();
        }

        public double AverageSteps()
        {
            List<StepRecord> records = _repository.GetList().ToList();

            if (records.Count == 0)
            {
                return 0;
            }

            double sum = 0;

            foreach (StepRecord record in records)
            {
                sum += record.Steps;
            }

            double average = sum / records.Count;
            return average;
        }

        public double TotalDistance()
        {
            return _repository.GetList().Sum(record => record.Distance);
        }
    }
}
