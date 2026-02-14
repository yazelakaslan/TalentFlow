using Business.Abstract;
using DataAccess.Abstract;
using Entity.Concrete;
using System.Collections.Generic;

namespace Business.Concrete
{
    public class JobPostingManager : IJobPostingService
    {
        private readonly IJobPostingDal _jobPostingDal;

        public JobPostingManager(IJobPostingDal jobPostingDal)
        {
            _jobPostingDal = jobPostingDal;
        }

        public void TDelete(JobPosting t)
        {
            _jobPostingDal.Delete(t);
        }

        public JobPosting TGetById(int id)
        {
            return _jobPostingDal.GetById(id);
        }

        public List<JobPosting> TGetList()
        {
            return _jobPostingDal.GetList();
        }

        public void TInsert(JobPosting t)
        {
            _jobPostingDal.Insert(t);
        }

        public void TUpdate(JobPosting t)
        {
            _jobPostingDal.Update(t);
        }
    }
}