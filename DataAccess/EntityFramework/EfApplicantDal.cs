using DataAccess.Abstract;
using DataAccess.Repositories;
using Entity.Concrete;

namespace DataAccess.EntityFramework
{
    public class EfApplicantDal : GenericRepository<Applicant>, IApplicantDal
    {
        // İleride Applicant tablosuna özel SQL sorguları (Örn: Ada göre getir)
        // gerekirse buraya yazılacak.
    }
}