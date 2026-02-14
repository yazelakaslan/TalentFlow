using Business.Abstract;
using DataAccess.Abstract;
using Entity.Concrete;
using System.Collections.Generic;

namespace Business.Concrete
{
    public class ApplicantManager : IApplicantService
    {
        private readonly IApplicantDal _applicantDal;

        public ApplicantManager(IApplicantDal applicantDal)
        {
            _applicantDal = applicantDal;
        }

        public void TDelete(Applicant t)
        {
            _applicantDal.Delete(t);
        }

        public Applicant TGetById(int id)
        {
            return _applicantDal.GetById(id);
        }

        public List<Applicant> TGetList()
        {
            return _applicantDal.GetList();
        }

        public void TInsert(Applicant t)
        {
            _applicantDal.Insert(t);
        }

        public void TUpdate(Applicant t)
        {
            _applicantDal.Update(t);
        }
    }
}